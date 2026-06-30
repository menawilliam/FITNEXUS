import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';

class ApiService {
  // Android Emulator + API on same laptop:
static const String baseUrl = 'http://10.0.2.2:57378/api';

  // If you run on Windows desktop, use:
  // static const String baseUrl = 'http://localhost:5076/api';

  Future<String?> getToken() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString('token');
  }

  Future<Map<String, String>> getHeaders() async {
    final token = await getToken();
    return {
      'Content-Type': 'application/json',
      if (token != null && token.isNotEmpty) 'Authorization': 'Bearer $token',
    };
  }

  Future<Map<String, dynamic>> loginAdmin(String email, String password) async {
    final url = Uri.parse('$baseUrl/Auth/admin-login');

    final response = await http.post(
      url,
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'email': email,
        'password': password,
        'role': 'Admin',
      }),
    );

    print('LOGIN STATUS: ${response.statusCode}');
    print('LOGIN BODY: ${response.body}');

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body) as Map<String, dynamic>;
      final prefs = await SharedPreferences.getInstance();
      await prefs.setString('token', data['token']?.toString() ?? '');
      await prefs.setString('role', data['role']?.toString() ?? 'Admin');
      await prefs.setString('email', data['email']?.toString() ?? email);
      await prefs.setString('name', data['name']?.toString() ?? 'Admin');
      return data;
    }
    throw Exception('Failed to login: ${response.statusCode} - ${response.body}');
  }

  Future<void> logout() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.clear();
  }

  Future<Map<String, dynamic>> getDashboardData() async {
    final response = await http.get(Uri.parse('$baseUrl/Dashboard'), headers: await getHeaders());
    if (response.statusCode == 200) return jsonDecode(response.body) as Map<String, dynamic>;
    throw Exception('Failed to load dashboard data: ${response.statusCode} - ${response.body}');
  }

  Future<List<dynamic>> getMembers() async => _getList('/Members');
  Future<List<dynamic>> getTrainers() async => _getList('/Trainers');
  Future<List<dynamic>> getSessions() async => _getList('/Sessions');
  Future<List<dynamic>> getPlans() async => _getList('/Plans');
  Future<List<dynamic>> getMemberships() async => _getList('/Memberships');

  Future<List<dynamic>> _getList(String path) async {
    final response = await http.get(Uri.parse('$baseUrl$path'), headers: await getHeaders());
    if (response.statusCode == 200) return jsonDecode(response.body) as List<dynamic>;
    throw Exception('Failed to load $path: ${response.statusCode} - ${response.body}');
  }
}
