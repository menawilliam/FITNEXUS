مشروع Flutter جاهز مربوط بالـ ASP.NET Core API.

طريقة الاستخدام:
1) اعمل Flutter project جديد:
   flutter create gym_admin_api_flutter

2) افتح فولدر المشروع.

3) انسخ الملفات الموجودة هنا فوق المشروع الجديد:
   - pubspec.yaml
   - lib/

4) شغل:
   flutter clean
   flutter pub get

5) شغل الـ API من Visual Studio.
   لازم Swagger يفتح على:
   http://localhost:5076/swagger

6) في Flutter الرابط موجود في:
   lib/services/api_service.dart

   لو Android Emulator:
   baseUrl = http://10.0.2.2:5076/api

   لو Windows Desktop:
   baseUrl = http://localhost:5076/api

7) شغل التطبيق:
   flutter run

بيانات اللوجين الافتراضية:
Email: menawilliam9417@gmail.com
Password: P@ssw0rd!

مهم:
في Program.cs بتاع الـ API خلي:
 // app.UseHttpsRedirection();

عشان Flutter يشتغل على HTTP بدون مشكلة certificate.
