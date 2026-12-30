#pragma once
// v3. Extracted from WindowDrawSpriteText, after the game's measurements and
// clipping. The compatibility headers route these ANSI calls through win.cpp.
// Keep the byte count in CP932. Do not count Unicode code points here.
static inline void DrawSakuraSpriteGlyph(HDC dc, char* text, int x, int y,
                                        unsigned ink, unsigned shadow) {
    // The opaque background becomes transparent when the sprite is composed.
    // Keep this pass even for hidden shadows to clear the previous character.
    const unsigned cyanKey = 0x00ffff00;
    const int bytes = lstrlen(text);
    SetTextColor(dc, shadow);
    SetBkColor(dc, cyanKey);
    TabbedTextOut(dc, x + 1, y + 1, text, bytes, 0, 0, 0);

    // Draw the foreground without overwriting the shadow's edge.
    SetTextColor(dc, ink);
    SetBkMode(dc, TRANSPARENT);
    TabbedTextOut(dc, x, y, text, bytes, 0, 0, 0);
}
