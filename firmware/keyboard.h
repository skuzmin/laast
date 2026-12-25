#pragma once
#include <stdint.h>
#include <stdbool.h>

bool keyboard_press(uint8_t key);
bool keyboard_hold(uint8_t key);
bool keyboard_release(uint8_t key);
void keyboard_release_all(void);
