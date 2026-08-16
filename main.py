"""
Restoran o'yini — backend API.

Unity o'yin shu API bilan gaplashadi:
- O'yin ochilganda: GET /player/{device_id}  -> to'liq progressni oladi
- Yangi o'yinchi bo'lsa: POST /player -> hisob yaratadi (boshlang'ich pul/daraja bilan)
- Progress o'zgarganda (pul ishlangan, daraja oshgan): PUT /player/{device_id}/progress
- Yangi taom/jihoz ochilganda: POST /player/{device_id}/unlock

Ishga tushirish: uvicorn app.main:app --reload
Interaktiv hujjat (Swagger): http://127.0.0.1:8000/docs
"""
from fastapi import FastAPI, Depends, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from sqlalchemy.orm import Session
from sqlalchemy import exc as sa_exc

from . import models, schemas
from .database import engine, get_db

# Jadvallarni yaratish (agar mavjud bo'lmasa)
models.Base.metadata.create_all(bind=engine)

app = FastAPI(title="Restaurant Game API", version="1.0")

# Unity WebGL yoki boshqa manbalardan so'rov kelishi mumkin bo'lgani uchun CORS ochiq qoldiramiz.
# Productionda allow_origins ni aniq domenlarga cheklash tavsiya etiladi.
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/")
def root():
    return {"status": "ok", "message": "Restaurant Game API ishlayapti"}


@app.post("/player", response_model=schemas.PlayerFullState)
def create_player(payload: schemas.PlayerCreate, db: Session = Depends(get_db)):
    """
    Yangi o'yinchi ro'yxatdan o'tkazadi va boshlang'ich progress yaratadi.
    Agar shu device_id bilan o'yinchi allaqachon mavjud bo'lsa, mavjudini qaytaradi
    (shu bilan o'yin qayta o'rnatilganda ham progress yo'qolmaydi, agar device_id saqlansa).
    """
    existing = db.query(models.Player).filter(models.Player.device_id == payload.device_id).first()
    if existing:
        return existing

    player = models.Player(device_id=payload.device_id, username=payload.username)
    db.add(player)
    db.commit()
    db.refresh(player)

    # Boshlang'ich progress: kichik kafe, 100 tanga, 1-daraja
    progress = models.RestaurantProgress(player_id=player.id)
    db.add(progress)
    db.commit()
    db.refresh(player)

    return player


@app.get("/player/{device_id}", response_model=schemas.PlayerFullState)
def get_player(device_id: str, db: Session = Depends(get_db)):
    """O'yin ochilganda chaqiriladi — o'yinchining to'liq holatini qaytaradi."""
    player = db.query(models.Player).filter(models.Player.device_id == device_id).first()
    if not player:
        raise HTTPException(status_code=404, detail="O'yinchi topilmadi. Avval /player orqali yarating.")
    return player


@app.put("/player/{device_id}/progress", response_model=schemas.ProgressResponse)
def update_progress(device_id: str, payload: schemas.ProgressUpdate, db: Session = Depends(get_db)):
    """
    Progress saqlash. Unity'dan faqat o'zgargan maydonlarni yuborish kifoya
    (masalan faqat coins), qolganlari o'zgarishsiz qoladi.
    """
    player = db.query(models.Player).filter(models.Player.device_id == device_id).first()
    if not player:
        raise HTTPException(status_code=404, detail="O'yinchi topilmadi")

    progress = player.progress
    if not progress:
        raise HTTPException(status_code=404, detail="Progress topilmadi")

    update_data = payload.dict(exclude_unset=True)
    for field, value in update_data.items():
        setattr(progress, field, value)

    db.commit()
    db.refresh(progress)
    return progress


@app.post("/player/{device_id}/unlock", response_model=schemas.UnlockedItemResponse)
def unlock_item(device_id: str, payload: schemas.UnlockItemRequest, db: Session = Depends(get_db)):
    """Yangi taom turi, jihoz yoki dekor ochilganda chaqiriladi."""
    player = db.query(models.Player).filter(models.Player.device_id == device_id).first()
    if not player:
        raise HTTPException(status_code=404, detail="O'yinchi topilmadi")

    # Takroriy ochilishning oldini olish
    already = db.query(models.UnlockedItem).filter(
        models.UnlockedItem.player_id == player.id,
        models.UnlockedItem.item_key == payload.item_key,
    ).first()
    if already:
        return already

    item = models.UnlockedItem(
        player_id=player.id,
        item_key=payload.item_key,
        item_type=payload.item_type,
    )
    db.add(item)
    db.commit()
    db.refresh(item)
    return item


@app.get("/player/{device_id}/unlocked", response_model=list[schemas.UnlockedItemResponse])
def get_unlocked_items(device_id: str, db: Session = Depends(get_db)):
    """O'yinchi ochgan barcha taom/jihoz/dekor ro'yxati."""
    player = db.query(models.Player).filter(models.Player.device_id == device_id).first()
    if not player:
        raise HTTPException(status_code=404, detail="O'yinchi topilmadi")
    return player.unlocked_items
