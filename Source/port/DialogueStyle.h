#pragma once
// v3. Windows COLORREF is 0x00BBGGRR. The sprite background key is 0x00FFFF00.
// Only dialogue and 24px choices use this palette. Do not change the surface key.
struct DialogueStyle {
    unsigned ink;
    unsigned shadow;
};
extern DialogueStyle sakuraDialogue;
inline DialogueStyle ChooseDialogueStyle(int index) {
    switch (index) {
        case 1: return DialogueStyle{0x000000, 0xffffff}; // black with white shadow
        case 2: return DialogueStyle{0x000000, 0xffff00}; // key-colour shadow
        default: return DialogueStyle{0x0f0f0f, 0xc0c0c0}; // original
    }
}
