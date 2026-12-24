<<<<<<< HEAD
# TrafficSim — إشارة مرور + طريق + عربيات (C# / OpenTK 4.8.2)

## التشغيل
```
dotnet restore
dotnet run
```
محتاج .NET SDK 8 وكارت شاشة يدعم OpenGL 3.3.

## التحكم
| الزرار | الوظيفة |
|---|---|
| Space | إيقاف / تشغيل |
| ↑ / + | زيادة سرعة العربيات |
| ↓ / - | تقليل سرعة العربيات |
| Mouse Wheel | تغيير السرعة |
| N | نهار / ليل |
| R | إعادة المشهد |
| Esc | خروج |

## الخوارزميات المستخدمة
DDA (الخط الأوسط + أشعة الشمس) • Composite Bresenham (حواف الطريق، خطوط الوقوف، أسياخ العجلات، تعبئة الأشكال) • Midpoint Circle (العجلات، لمبات الإشارة) • Midpoint Ellipse (السحاب، ضل العربية)
=======
# CG-project
This computer graphics project simulates vehicles moving along a street and how they interact with traffic signals.
>>>>>>> bfc542128ba60ca47782c0e7258214b67ff64a71
