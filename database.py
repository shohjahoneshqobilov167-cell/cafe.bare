"""
Database ulanish sozlamalari.
Hozircha SQLite ishlatamiz (fayl asosida, sozlash oson).
Productionga chiqarganda buni PostgreSQL'ga almashtirish kifoya —
faqat SQLALCHEMY_DATABASE_URL qatorini o'zgartirasiz.
"""
from sqlalchemy import create_engine
from sqlalchemy.ext.declarative import declarative_base
from sqlalchemy.orm import sessionmaker

# Rivojlantirish uchun SQLite. Productionda masalan:
# "postgresql://user:password@localhost/restaurant_db"
SQLALCHEMY_DATABASE_URL = "sqlite:///./restaurant_game.db"

engine = create_engine(
    SQLALCHEMY_DATABASE_URL,
    connect_args={"check_same_thread": False},  # faqat SQLite uchun kerak
)

SessionLocal = sessionmaker(autocommit=False, autoflush=False, bind=engine)

Base = declarative_base()


def get_db():
    """Har bir so'rov uchun database sessiyasini beradi va oxirida yopadi."""
    db = SessionLocal()
    try:
        yield db
    finally:
        db.close()
