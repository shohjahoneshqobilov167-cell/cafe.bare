"""
Database jadvallari (SQLAlchemy modellari).

Strukturasi:
- Player: o'yinchining o'zi (login ma'lumotlari)
- RestaurantProgress: o'yinchining restoran holati (pul, daraja, xonalar soni)
- UnlockedItem: o'yinchi ochgan taom/jihoz/dekor ro'yxati
"""
from sqlalchemy import Column, Integer, String, Float, ForeignKey, DateTime, Boolean
from sqlalchemy.orm import relationship
from sqlalchemy.sql import func
from .database import Base


class Player(Base):
    __tablename__ = "players"

    id = Column(Integer, primary_key=True, index=True)
    device_id = Column(String, unique=True, index=True, nullable=False)  # telefon/qurilma ID
    username = Column(String, nullable=True)  # ixtiyoriy, keyinchalik profil uchun
    created_at = Column(DateTime(timezone=True), server_default=func.now())

    progress = relationship("RestaurantProgress", back_populates="player", uselist=False)
    unlocked_items = relationship("UnlockedItem", back_populates="player")


class RestaurantProgress(Base):
    __tablename__ = "restaurant_progress"

    id = Column(Integer, primary_key=True, index=True)
    player_id = Column(Integer, ForeignKey("players.id"), unique=True, nullable=False)

    coins = Column(Integer, default=100)          # o'yin ichidagi pul
    gems = Column(Integer, default=5)               # premium valyuta (ixtiyoriy)
    restaurant_level = Column(Integer, default=1)    # kafe -> restoran -> tarmoq bosqichi
    xp = Column(Integer, default=0)                  # tajriba ochkosi
    rooms_unlocked = Column(Integer, default=1)      # nechta xona ochilgan
    chefs_hired = Column(Integer, default=1)         # nechta oshpaz yollangan

    last_saved = Column(DateTime(timezone=True), onupdate=func.now(), server_default=func.now())

    player = relationship("Player", back_populates="progress")


class UnlockedItem(Base):
    """Ochilgan taom turlari, jihozlar, dekor buyumlari."""
    __tablename__ = "unlocked_items"

    id = Column(Integer, primary_key=True, index=True)
    player_id = Column(Integer, ForeignKey("players.id"), nullable=False)
    item_key = Column(String, nullable=False)   # masalan: "burger", "grill_table", "red_carpet"
    item_type = Column(String, nullable=False)  # "food" | "furniture" | "decor"
    unlocked_at = Column(DateTime(timezone=True), server_default=func.now())

    player = relationship("Player", back_populates="unlocked_items")
