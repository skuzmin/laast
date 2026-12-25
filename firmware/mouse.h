#pragma once
#include <stdint.h>

void mouse_click(uint8_t button);
void mouse_scroll(int8_t delta);
void mouse_release(uint8_t button);
void mouse_hold(uint8_t button);
void mouse_release_all(void);