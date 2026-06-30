import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../services/api_service.dart';

class DashboardScreen extends StatefulWidget {
  const DashboardScreen({super.key});
  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  late Future<Map<String, dynamic>> dashboardFuture;

  @override
  void initState() {
    super.initState();
    dashboardFuture = ApiService().getDashboardData();
  }

  Future<void> logout() async {
    await Provider.of<AuthProvider>(context, listen: false).logout();
    if (!mounted) return;
    Navigator.pushReplacementNamed(context, '/login');
  }

  @override
  Widget build(BuildContext context) {
    final auth = Provider.of<AuthProvider>(context);
    final menuItems = [
      _MenuItem('Members', Icons.people, '/members'),
      _MenuItem('Trainers', Icons.sports_gymnastics, '/trainers'),
      _MenuItem('Sessions', Icons.calendar_month, '/sessions'),
      _MenuItem('Plans', Icons.list_alt, '/plans'),
      _MenuItem('Memberships', Icons.card_membership, '/memberships'),
    ];

    return Scaffold(
      appBar: AppBar(title: const Text('Admin Dashboard'), actions: [IconButton(onPressed: logout, icon: const Icon(Icons.logout))]),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Text('Welcome, ${auth.name ?? 'Admin'}', style: const TextStyle(fontSize: 22, fontWeight: FontWeight.bold)),
          Text(auth.email ?? '', style: const TextStyle(color: Colors.black54)),
          const SizedBox(height: 20),
          FutureBuilder<Map<String, dynamic>>(
            future: dashboardFuture,
            builder: (context, snapshot) {
              if (snapshot.connectionState != ConnectionState.done) return const Center(child: Padding(padding: EdgeInsets.all(24), child: CircularProgressIndicator()));
              if (snapshot.hasError) return Card(child: Padding(padding: const EdgeInsets.all(16), child: Text('Dashboard error: ${snapshot.error}')));
              final data = snapshot.data ?? {};
              return Card(child: Padding(padding: const EdgeInsets.all(16), child: Text(data.isEmpty ? 'API connected. No dashboard data returned.' : data.entries.map((e) => '${e.key}: ${e.value}').join('\n'))));
            },
          ),
          const SizedBox(height: 20),
          GridView.count(
            crossAxisCount: MediaQuery.sizeOf(context).width > 700 ? 4 : 2,
            shrinkWrap: true,
            physics: const NeverScrollableScrollPhysics(),
            crossAxisSpacing: 12,
            mainAxisSpacing: 12,
            children: menuItems.map((item) => Card(
              child: InkWell(
                borderRadius: BorderRadius.circular(16),
                onTap: () => Navigator.pushNamed(context, item.route),
                child: Column(mainAxisAlignment: MainAxisAlignment.center, children: [
                  Icon(item.icon, size: 40, color: Theme.of(context).primaryColor),
                  const SizedBox(height: 12),
                  Text(item.title, style: const TextStyle(fontWeight: FontWeight.bold), textAlign: TextAlign.center),
                ]),
              ),
            )).toList(),
          ),
        ],
      ),
    );
  }
}

class _MenuItem {
  final String title;
  final IconData icon;
  final String route;
  _MenuItem(this.title, this.icon, this.route);
}
