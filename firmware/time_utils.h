#pragma once
#include "pico/stdlib.h"
#include "tusb.h"

static inline uint32_t now_ms(void)
{
  return to_ms_since_boot(get_absolute_time());
}

static inline void wait_ms(uint32_t ms)
{
  uint32_t start = now_ms();
  while (now_ms() - start < ms)
  {
    tud_task();
  }
}