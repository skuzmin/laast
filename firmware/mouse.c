#include "mouse.h"
#include "tusb.h"
#include "pico/stdlib.h"
#include "usb_descriptors.h"
#include "time_utils.h"

#define CLICK_MS 50

static uint8_t held_buttons = 0;

static void send_report(int8_t wheel)
{
  while (tud_ready() && !tud_hid_ready())
  {
    tud_task();
  }
  if (tud_hid_ready())
  {
    tud_hid_mouse_report(REPORT_ID_MOUSE, held_buttons, 0, 0, wheel, 0);
  }
}

void mouse_hold(uint8_t button)
{
  held_buttons |= button;
  send_report(0);
}

void mouse_release(uint8_t button)
{
  held_buttons &= ~button;
  send_report(0);
}

void mouse_scroll(int8_t delta)
{
  send_report(delta);
}

void mouse_click(uint8_t button)
{
  mouse_hold(button);
  wait_ms(CLICK_MS);
  mouse_release(button);
}

void mouse_release_all()
{
  held_buttons = 0;
  send_report(0);
}