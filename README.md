# Restoran O'yini — Backend (FastAPI)

## Nima uchun kerak
Bu server o'yinchining progressini (pul, daraja, ochilgan taomlar) saqlaydi.
Unity o'yin ichida bu serverga internet orqali so'rov yuboradi.

## O'rnatish (o'z kompyuteringizda)

1. Python 3.10+ o'rnatilgan bo'lishi kerak
2. Terminalda shu papkaga kiring:
   ```
   cd restaurant_backend
   ```
3. Kerakli kutubxonalarni o'rnating:
   ```
   pip install fastapi uvicorn sqlalchemy pydantic python-multipart
   ```
4. Serverni ishga tushiring:
   ```
   uvicorn app.main:app --reload
   ```
5. Brauzerda oching: http://127.0.0.1:8000/docs
   — bu yerda barcha API manzillarni sichqoncha bilan sinab ko'rishingiz mumkin.

## API manzillari (Unity qanday chaqiradi)

| Metod | Manzil | Vazifasi |
|-------|--------|----------|
| POST | `/player` | Yangi o'yinchi yaratish (birinchi ochilishda) |
| GET | `/player/{device_id}` | O'yin ochilganda to'liq progressni olish |
| PUT | `/player/{device_id}/progress` | Pul/daraja o'zgarganda saqlash |
| POST | `/player/{device_id}/unlock` | Yangi taom/jihoz ochilganda |
| GET | `/player/{device_id}/unlocked` | Ochilgan narsalar ro'yxati |

## Unity'dan qanday chaqiriladi

Unity C# tomonida `UnityWebRequest` orqali bu manzillarga JSON yuborasiz.
Masalan, o'yin ochilganda:

```csharp
UnityWebRequest request = UnityWebRequest.Get("http://127.0.0.1:8000/player/" + deviceId);
```

Bu qismning to'liq C# kodini keyingi bosqichda (Unity qismida) beraman.

## Keyingi qadamlar

1. `device_id` — Unity'da `SystemInfo.deviceUniqueIdentifier` orqali olinadi
   (har bir telefon uchun noyob ID, avtomatik).
2. Hozircha SQLite (`restaurant_game.db` fayli) ishlatilyapti — bu development uchun yetarli.
   O'yin chiqishga tayyor bo'lganda, buni haqiqiy serverga (masalan Railway, Render, yoki
   VPS + PostgreSQL) ko'chirish kerak bo'ladi. Bu bosqichda yordam beraman.
3. Hozirgi versiyada autentifikatsiya (parol/login) yo'q — faqat device_id orqali
   aniqlanadi. Bu boshlang'ich versiya uchun yetarli, lekin foydalanuvchi bir nechta
   qurilmada bitta hisobni ishlatmoqchi bo'lsa, keyinroq login tizimi qo'shish kerak bo'ladi.

## Fayllar tuzilishi

```
restaurant_backend/
├── app/
│   ├── __init__.py
│   ├── main.py        <- API manzillari shu yerda
│   ├── models.py       <- Database jadvallari
│   ├── schemas.py       <- JSON shakllari
│   └── database.py      <- Database ulanishi
├── restaurant_game.db     <- Ma'lumotlar shu faylda saqlanadi (avtomatik yaratiladi)
└── README.md
```
