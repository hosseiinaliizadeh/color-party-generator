# Color Party Generator

<div dir="rtl" align="right">

**مولد رنگ و نمایش تصادفی رنگ‌ها**

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

<a name="english"></a>

## English

[فارسی](#persian) · [Screenshots & Demo](#media)

A WinForms named-color palette and random full-screen color generator with RGB and HEX display.

### Overview

A playful color explorer and full-screen background color changer.

### Features

- Enter .NET named colors
- list colored items with name, RGB and HEX
- random RGB background every second
- nearest .NET named color for arbitrary RGB
- custom palette mode.

### Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

### Getting started

1. Clone or download this repository and extract it if needed.
2. Open `ColorPartyGenerator.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

### How to use

Enter a name such as Red or Goldenrod and add it, or enable Random. Click Start to begin the full-screen display. Close the window to stop.

### Notes and limitations

Random RGB values remain unrestricted; approximate names are labeled as nearest rather than exact. This app displays rapidly changing full-screen colors; avoid using it if you are sensitive to flashing or strong color changes.

### Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

### Project structure

- `ColorPartyGenerator.sln` — Visual Studio solution
- `ColorPartyGenerator/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

### License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.

### Color formats

Example: `Goldenrod | RGB(218, 165, 32) | #DAA520`. A random color has an exact name only when its RGB equals an opaque non-system .NET `KnownColor`; otherwise `Nearest: ...` identifies the closest named color by squared RGB distance. The displayed RGB and HEX always refer to the actual color, not the nearest named color. The original 1-second timer remains unchanged.

[Back to English](#english) · [نسخه فارسی](#persian) · [Screenshots & Demo](#media)

---

<a name="persian"></a>

## فارسی

[English](#english) · [تصاویر و نمونه اجرا](#media)

<div dir="rtl" align="right">

برنامه WinForms برای ساخت پالت رنگ‌های نام‌دار و نمایش تمام‌صفحه رنگ‌های تصادفی با کد RGB و HEX.

### معرفی پروژه

ابزار تعاملی کاوش رنگ‌ها و تغییر رنگ پس‌زمینه به‌صورت تمام‌صفحه.

### امکانات

- ورود نام رنگ‌های استاندارد .NET
- نمایش فهرست رنگ‌ها همراه نام، RGB و HEX
- تولید رنگ RGB تصادفی برای پس‌زمینه در هر ثانیه
- نمایش نزدیک‌ترین نام استاندارد .NET برای رنگ‌های RGB دلخواه
- حالت پالت رنگ سفارشی

### پیش‌نیازها

- ویندوز ۱۰ یا ۱۱
- Visual Studio 2022 به همراه مؤلفه **.NET desktop development**
- بسته توسعه و هدف‌گیری .NET Framework 4.7.2 (Developer Pack)

### راه‌اندازی

1. مخزن را Clone کنید یا فایل ZIP آن را دانلود و استخراج کنید.
2. فایل `ColorPartyGenerator.sln` را در Visual Studio باز کنید.
3. با `Ctrl+Shift+B` پروژه را Build کنید و سپس برای اجرا `F5` را بزنید.

### نحوه استفاده

نام رنگی مانند `Red` یا `Goldenrod` را وارد و اضافه کنید، یا حالت Random را فعال کنید. برای شروع نمایش تمام‌صفحه دکمه Start را بزنید. برای پایان، پنجره را ببندید.

### نکات و محدودیت‌ها

مقادیر RGB تصادفی همچنان بدون محدودیت هستند؛ نام‌های تقریبی با عنوان نزدیک‌ترین رنگ مشخص می‌شوند. برنامه تغییرات سریع رنگ تمام‌صفحه دارد؛ اگر به تغییرات شدید رنگ یا چشمک‌زدن حساس هستید از این حالت استفاده نکنید.

### فناوری‌های استفاده‌شده

C#، Windows Forms، .NET Framework 4.7.2 و Visual Studio.

### ساختار پروژه

- `ColorPartyGenerator.sln` — فایل Solution ویژوال استودیو
- `ColorPartyGenerator/` — کدهای برنامه، فرم‌ها، تنظیمات و منابع موردنیاز
- `.gitignore` — جلوگیری از ورود فایل‌های تولیدشده هنگام Build و فایل‌های محیط توسعه به مخزن

### مجوز و منابع گرافیکی

در این بسته مجوزی تعیین نشده است. کد اصلی و منابع گرافیکی همراه آن حفظ شده‌اند. پیش از بازنشر عمومی، حقوق استفاده از تصاویر متعلق به اشخاص ثالث را بررسی کنید و برای کد متعلق به خودتان مجوز مناسب انتخاب کنید.

### قالب نمایش رنگ

نمونه: `Goldenrod | RGB(218, 165, 32) | #DAA520`.

یک رنگ تصادفی تنها زمانی نام دقیق دارد که RGB آن با یک رنگ مات و غیرسیستمی از مجموعه `KnownColor` در .NET برابر باشد. در غیر این صورت `Nearest: ...` نزدیک‌ترین رنگ نام‌دار را بر اساس مجموع مجذور فاصله کانال‌های RGB مشخص می‌کند. کد RGB و HEX همیشه مربوط به خود رنگ واقعی هستند، نه نزدیک‌ترین نام. زمان‌بندی یک‌ثانیه‌ای اولیه بدون تغییر باقی مانده است.

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

---

<a name="media"></a>

## Screenshots & Demo / تصاویر و نمونه اجرا

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

> Screenshots and demo will be added here. / تصاویر و نمونه اجرا به‌زودی در این بخش قرار می‌گیرند.

<!--
MAINTAINER / راهنمای صاحب پروژه:
Create docs/media/ at the repository root (next to README.md).
Upload the files listed below with the exact names. Uncomment each corresponding block when its file exists.
پوشه docs/media را کنار README.md بسازید؛ فایل‌ها را با همین نام‌ها آپلود کنید و پس از آپلود، علامت‌های کامنت هر بخش را بردارید.
Delete the visible "Screenshots and demo will be added here" notice when media is available.
پس از افزودن تصاویر، پیام «به‌زودی» را حذف کنید.
Use synthetic sample data; do not show personal information. / از اطلاعات ساختگی استفاده کنید.
-->

<!--
### Named palette with RGB and HEX values / پالت رنگ‌ها همراه با نام، RGB و HEX

![Named palette with RGB and HEX values / پالت رنگ‌ها همراه با نام، RGB و HEX](docs/media/named-colors.png)
-->

<!--
### Random color with its codes and nearest name / رنگ تصادفی همراه کدها و نزدیک‌ترین نام

![Random color with its codes and nearest name / رنگ تصادفی همراه کدها و نزدیک‌ترین نام](docs/media/random-color.png)
-->

<!--
### Named-color input and custom palette workflow / ورود نام رنگ و کار با پالت سفارشی (بدون چشمک‌زدن سریع)

![Named-color input and custom palette workflow / ورود نام رنگ و کار با پالت سفارشی (بدون چشمک‌زدن سریع)](docs/media/demo.gif)
-->

> Preview note: use a static screenshot or a slow, non-flashing GIF. / برای پیش‌نمایش، از تصویر ثابت یا GIF آهسته و بدون چشمک‌زدن استفاده کنید.

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)
