#include <string.h>
#include "keyboard.h"
#include "tusb.h"
#include "usb_descriptors.h"
#include "time_utils.h"

#define PRESS_MS 50
#define MAX_SLOTS 6

static uint8_t held_modifiers = 0;
static uint8_t held_keys[MAX_SLOTS] = {0};

static int find_slot(uint8_t value)
{
  for (int i = 0; i < MAX_SLOTS; i++)
  {
    if (held_keys[i] == value)
    {
      return i;
    }
  }
  return -1;
}

static void send_report(void)
{
  while (tud_ready() && !tud_hid_ready())
  {
    tud_task();
  }
  if (tud_hid_ready())
  {
    tud_hid_keyboard_report(REPORT_ID_KEYBOARD, held_modifiers, held_keys);
  }
}

bool keyboard_hold(uint8_t key)
{
  if (key >= HID_KEY_CONTROL_LEFT)
  {
    held_modifiers |= 1 << (key - HID_KEY_CONTROL_LEFT);
  }
  else if (find_slot(key) < 0)
  {
    int i = find_slot(0);
    if (i < 0)
    {
      return false;
    }
    held_keys[i] = key;
  }
  send_report();
  return true;
}

bool keyboard_release(uint8_t key)
{
  if (key >= HID_KEY_CONTROL_LEFT)
  {
    held_modifiers &= ~(1 << (key - HID_KEY_CONTROL_LEFT));
  }
  else
  {
    int i = find_slot(key);
    if (i >= 0)
    {
      held_keys[i] = 0;
    }
  }
  send_report();
  return true;
}

bool keyboard_press(uint8_t key)
{
  if (!keyboard_hold(key))
  {
    return false;
  }
  wait_ms(PRESS_MS);
  return keyboard_release(key);
}

void keyboard_release_all()
{
  held_modifiers = 0;
  memset(held_keys, 0 , MAX_SLOTS);
  send_report();
}
