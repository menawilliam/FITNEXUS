import 'package:flutter/material.dart';
import 'package:webview_flutter/webview_flutter.dart';

void main() {
  runApp(const GymMobileApp());
}

class GymMobileApp extends StatelessWidget {
  const GymMobileApp({super.key});

  @override
  Widget build(BuildContext context) {
    return const MaterialApp(
      debugShowCheckedModeBanner: false,
      home: GymWebView(),
    );
  }
}

class GymWebView extends StatefulWidget {
  const GymWebView({super.key});

  @override
  State<GymWebView> createState() => _GymWebViewState();
}

class _GymWebViewState extends State<GymWebView> {
  late final WebViewController controller;

  @override
  void initState() {
    super.initState();

    controller = WebViewController()
      ..setJavaScriptMode(JavaScriptMode.unrestricted)
      ..loadRequest(
Uri.parse('http://menagym-001-site1.jtempurl.com'),
      );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: SafeArea(
        child: WebViewWidget(controller: controller),
      ),
    );
  }
}