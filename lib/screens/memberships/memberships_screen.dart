import 'package:flutter/material.dart';
import '../../services/api_service.dart';

class MembershipsScreen extends StatelessWidget {
  const MembershipsScreen({super.key});

  Future<List<dynamic>> _loadData() => ApiService().getMemberships();

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Memberships')),
      body: FutureBuilder<List<dynamic>>(
        future: _loadData(),
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
          if (snapshot.hasError) return Center(child: Padding(padding: const EdgeInsets.all(16), child: Text('Error: ${snapshot.error}', textAlign: TextAlign.center)));
          final data = snapshot.data ?? [];
          if (data.isEmpty) return const Center(child: Text('No data found'));
          return ListView.separated(
            padding: const EdgeInsets.all(12),
            itemCount: data.length,
            separatorBuilder: (_, __) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final item = data[index];
              if (item is Map<String, dynamic>) {
                final title = item['name'] ?? item['fullName'] ?? item['title'] ?? item['planName'] ?? item['memberName'] ?? item['email'] ?? 'Item';
                final subtitle = item.entries.take(4).map((e) => '${e.key}: ${e.value}').join('\n');
                return Card(child: ListTile(title: Text('$title'), subtitle: Text(subtitle), isThreeLine: true));
              }
              return Card(child: ListTile(title: Text('$item')));
            },
          );
        },
      ),
    );
  }
}
