"""
Pydantic sxemalari — API orqali qanday ma'lumot kelishi/ketishi shakli.
Unity C# tomonida shu maydonlarga mos JSON yuborasiz/qabul qilasiz.
"""
from pydantic import BaseModel
from datetime import datetime
from typing import List, Optional


class PlayerCreate(BaseModel):
    device_id: str
    username: Optional[str] = None


class ProgressUpdate(BaseModel):
    """Unity'dan progress saqlashda yuboriladigan ma'lumot."""
    coins: Optional[int] = None
    gems: Optional[int] = None
    restaurant_level: Optional[int] = None
    xp: Optional[int] = None
    rooms_unlocked: Optional[int] = None
    chefs_hired: Optional[int] = None


class UnlockItemRequest(BaseModel):
    item_key: str
    item_type: str  # "food" | "furniture" | "decor"


class ProgressResponse(BaseModel):
    coins: int
    gems: int
    restaurant_level: int
    xp: int
    rooms_unlocked: int
    chefs_hired: int
    last_saved: datetime

    class Config:
        from_attributes = True


class UnlockedItemResponse(BaseModel):
    item_key: str
    item_type: str
    unlocked_at: datetime

    class Config:
        from_attributes = True


class PlayerFullState(BaseModel):
    """O'yin ochilganda Unity'ga bir martada qaytariladigan to'liq holat."""
    device_id: str
    username: Optional[str]
    progress: ProgressResponse
    unlocked_items: List[UnlockedItemResponse]

    class Config:
        from_attributes = True
