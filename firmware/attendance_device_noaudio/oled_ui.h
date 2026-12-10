/*
 * OLED screens for the attendance device (128x64 SSD1306).
 *
 * Included by the sketch AFTER `display` and `displayReady` are declared.
 * Arduino sketches cannot share files, so attendance_device/ and
 * attendance_device_noaudio/ each hold an identical copy - edit both.
 *
 * Every screen uses the same grid:
 *   y  0-12   title bar (icon + title; the standby screen adds the clock)
 *   y 16-51   body, in the largest font that fits without splitting a word
 *   y 55-62   hint line (the body grows down to y 63 when there is none)
 */
#pragma once

#include <Fonts/FreeSansBold9pt7b.h>
#include <Fonts/FreeSansBold12pt7b.h>

enum UiIcon { ICON_NONE, ICON_OK, ICON_ERROR, ICON_WAIT, ICON_CARD, ICON_KEY };

const int UI_W = 128;
const int UI_BODY_Y = 16;
const int UI_HINT_Y = 55;
const int UI_MAX_LINES = 4;
const unsigned long UI_FRAME_MS = 125;   // standby animation speed
const int UI_LOOP_FRAMES = 48;           // one standby loop = 6 seconds

int uiFrame = 0;
unsigned long uiLastFrameAt = 0;

// ---------- TEXT ----------
// Font sizes: 0 = built-in 6x8, 1 = bold 9pt, 2 = bold 12pt.
// The bold fonts draw from the baseline up, the built-in one from the top down.
void uiSetFont(int size) {
  display.setTextSize(1);
  display.setTextWrap(false);  // wrapping is done by uiWrap(), on whole words
  display.setTextColor(SSD1306_WHITE);
  if (size == 2) display.setFont(&FreeSansBold12pt7b);
  else if (size == 1) display.setFont(&FreeSansBold9pt7b);
  else display.setFont(NULL);
}

int uiLineHeight(int size) { return size == 2 ? 24 : (size == 1 ? 18 : 10); }
int uiAscent(int size)     { return size == 2 ? 17 : (size == 1 ? 12 : 0); }

int uiTextWidth(const String& s) {
  int16_t x1, y1;
  uint16_t w, h;
  display.getTextBounds(s, 0, 0, &x1, &y1, &w, &h);
  return w;
}

// Blank pixels before the first letter, so centring is exact.
int uiTextLeft(const String& s) {
  int16_t x1, y1;
  uint16_t w, h;
  display.getTextBounds(s, 0, 0, &x1, &y1, &w, &h);
  return x1;
}

// The fonts only contain ASCII. Names arrive as UTF-8, so accented Latin
// letters become their plain form ("Peña" -> "Pena") instead of garbage.
String uiAscii(const String& s) {
  const char* plain = "AAAAAAACEEEEIIIIDNOOOOOxOUUUUYTsaaaaaaaceeeeiiiidnooooo/ouuuuyty";
  String out = "";
  for (unsigned i = 0; i < s.length(); i++) {
    uint8_t c = s[i];
    if (c >= 32 && c < 127) {
      out += (char)c;
    } else if (c == 0xC3 && i + 1 < s.length()) {
      i++;
      out += plain[(uint8_t)s[i] & 0x3F];
    }
  }
  return out;
}

// Shortens text that cannot fit at all, marking it with "..".
String uiClip(String s, int w) {
  if (uiTextWidth(s) <= w) return s;
  while (s.length() > 0 && uiTextWidth(s + "..") > w) s = s.substring(0, s.length() - 1);
  return s + "..";
}

// Breaks text into lines at spaces only; a word that does not fit moves to the
// next line whole. Returns the line count, or 0 if the text does not fit.
// With clip = true it always fits, by shortening whatever is left over.
int uiWrap(const String& text, int w, String lines[], int maxLines, bool clip) {
  int n = 0;
  int i = 0;
  int len = text.length();
  String line = "";
  while (i < len) {
    int end = text.indexOf(' ', i);
    if (end < 0) end = len;
    String word = text.substring(i, end);
    i = end + 1;
    if (word.length() == 0) continue;
    if (uiTextWidth(word) > w) {
      if (!clip) return 0;
      word = uiClip(word, w);
    }
    String joined = line.length() == 0 ? word : line + " " + word;
    if (uiTextWidth(joined) <= w) {
      line = joined;
      continue;
    }
    if (n >= maxLines - 1) {
      if (!clip) return 0;
      lines[n] = uiClip(line + "..", w);
      return n + 1;
    }
    lines[n] = line;
    n++;
    line = word;
  }
  if (line.length() > 0) {
    lines[n] = line;
    n++;
  }
  return n;
}

// Draws one line centred between x and x + w. `top` is the top of the letters.
void uiCentered(const String& s, int x, int w, int top, int size) {
  uiSetFont(size);
  display.setCursor(x + ((w - uiTextWidth(s)) >> 1) - uiTextLeft(s), top + uiAscent(size));
  display.print(s);
}

// Fills a box with text: biggest font that fits, centred both ways.
void uiFitText(const String& text, int x, int y, int w, int h) {
  String lines[UI_MAX_LINES];
  for (int size = 2; size >= 0; size--) {
    uiSetFont(size);
    int lineH = uiLineHeight(size);
    int maxLines = 0;
    while (maxLines < UI_MAX_LINES && (maxLines + 1) * lineH <= h) maxLines++;
    int n = uiWrap(text, w, lines, maxLines, size == 0);
    if (n == 0) continue;
    int top = y + ((h - n * lineH) >> 1);
    for (int k = 0; k < n; k++) uiCentered(lines[k], x, w, top + k * lineH, size);
    return;
  }
}

// ---------- SHARED PARTS ----------
// 9x9 icon in black, for the white title bar.
void uiIcon(int icon, int x, int y) {
  if (icon == ICON_OK) {
    display.drawLine(x, y + 4, x + 3, y + 7, SSD1306_BLACK);
    display.drawLine(x, y + 5, x + 3, y + 8, SSD1306_BLACK);
    display.drawLine(x + 3, y + 7, x + 8, y + 2, SSD1306_BLACK);
    display.drawLine(x + 3, y + 8, x + 8, y + 3, SSD1306_BLACK);
  } else if (icon == ICON_ERROR) {
    display.fillTriangle(x + 4, y, x, y + 8, x + 8, y + 8, SSD1306_BLACK);
    display.drawFastVLine(x + 4, y + 3, 3, SSD1306_WHITE);
    display.drawPixel(x + 4, y + 7, SSD1306_WHITE);
  } else if (icon == ICON_WAIT) {
    display.drawCircle(x + 4, y + 4, 4, SSD1306_BLACK);
    display.drawFastVLine(x + 4, y + 2, 3, SSD1306_BLACK);
    display.drawFastHLine(x + 4, y + 4, 3, SSD1306_BLACK);
  } else if (icon == ICON_CARD) {
    display.drawRoundRect(x, y + 1, 9, 7, 1, SSD1306_BLACK);
    display.drawFastHLine(x, y + 3, 9, SSD1306_BLACK);
    display.drawFastHLine(x + 2, y + 5, 2, SSD1306_BLACK);
  } else if (icon == ICON_KEY) {
    display.drawRoundRect(x + 2, y, 5, 6, 2, SSD1306_BLACK);
    display.fillRoundRect(x + 1, y + 4, 7, 5, 1, SSD1306_BLACK);
    display.drawPixel(x + 4, y + 6, SSD1306_WHITE);
  }
}

// White bar with the icon and title on the left, optional text on the right.
void uiTitleBar(int icon, const String& title, const String& right) {
  display.fillRoundRect(0, 0, UI_W, 13, 3, SSD1306_WHITE);
  uiSetFont(0);
  display.setTextColor(SSD1306_BLACK);
  int x = 5;
  if (icon != ICON_NONE) {
    uiIcon(icon, 4, 2);
    x = 17;
  }
  int rightW = right.length() == 0 ? 0 : uiTextWidth(right) + 6;
  display.setCursor(x, 3);
  display.print(uiClip(title, UI_W - 4 - x - rightW));
  if (rightW > 0) {
    display.setCursor(UI_W + 2 - rightW, 3);
    display.print(right);
  }
}

void uiLog(const String& a, const String& b, const String& c) {
  // Mirror to serial so the device stays debuggable with no screen attached.
  Serial.println("[OLED] " + a + " | " + b + (c.length() == 0 ? String("") : " | " + c));
}

// ---------- SCREENS ----------
// Title bar, message, and an optional hint on the bottom line.
void showScreen(int icon, String title, String body, String hint) {
  body = uiAscii(body);
  uiLog(title, body, hint);
  if (!displayReady) return;
  display.clearDisplay();
  uiTitleBar(icon, title, "");
  if (hint.length() == 0) {
    uiFitText(body, 1, UI_BODY_Y, UI_W - 2, 48);
  } else {
    uiFitText(body, 1, UI_BODY_Y, UI_W - 2, 36);
    uiSetFont(0);
    uiCentered(uiClip(hint, UI_W), 0, UI_W, UI_HINT_Y, 0);
  }
  display.display();
}

// Six boxes that fill with dots as digits are typed (the code stays hidden).
// Pass a hint to replace the default key legend.
void showCodeEntry(int digits, String hint) {
  uiLog("Enter code", String(digits) + " of 6 digits", hint);
  if (!displayReady) return;
  display.clearDisplay();
  uiTitleBar(ICON_KEY, "ENTER CODE", "");
  for (int k = 0; k < 6; k++) {
    int x = 6 + k * 20;
    display.drawRoundRect(x, 20, 16, 26, 3, SSD1306_WHITE);
    if (k < digits) display.fillCircle(x + 8, 33, 4, SSD1306_WHITE);
    if (k == digits) {
      // Next box to fill: thicker border and a cursor.
      display.drawRoundRect(x + 1, 21, 14, 24, 2, SSD1306_WHITE);
      display.drawFastHLine(x + 5, 40, 6, SSD1306_WHITE);
    }
  }
  if (hint.length() == 0) {
    uiSetFont(0);
    display.setCursor(6, UI_HINT_Y);
    display.print("* Cancel");
    display.setCursor(UI_W - 6 - uiTextWidth("# Confirm"), UI_HINT_Y);
    display.print("# Confirm");
  } else {
    uiCentered(hint, 0, UI_W, UI_HINT_Y, 0);
  }
  display.display();
}

// Two panels, one per attendance button.
void showActionChoice() {
  uiLog("Press TIME IN", "or TIME OUT", "");
  if (!displayReady) return;
  display.clearDisplay();
  uiTitleBar(ICON_OK, "PRESS A BUTTON", "");
  display.drawRoundRect(0, 16, 62, 48, 4, SSD1306_WHITE);
  display.drawRoundRect(66, 16, 62, 48, 4, SSD1306_WHITE);
  uiCentered("TIME", 0, 62, 22, 0);
  uiCentered("TIME", 66, 62, 22, 0);
  uiCentered("IN", 0, 62, 36, 2);
  uiCentered("OUT", 66, 62, 36, 2);
  display.display();
}

// ---------- STANDBY ANIMATION ----------
// A bunny that looks around, blinks, then smiles, wiggles its ears and waves.
// Stays inside cx-16..cx+29, cy-21..cy+11.
void uiBunny(int cx, int cy, int f) {
  bool happy = f >= 30 && f < 42;
  bool blink = f == 10 || f == 27 || f == 45;
  int look = 0;
  if (f >= 12 && f < 20) look = 2;    // at the card
  if (f >= 20 && f < 25) look = -2;

  // Long ears (white, with a dark inner stripe), then the head over them
  int leftDip = 0;
  int rightDip = 0;
  if (happy && (f & 2) == 0) leftDip = 3;
  if (happy && (f & 2) != 0) rightDip = 3;
  display.fillRoundRect(cx - 12, cy - 21 + leftDip, 9, 18, 4, SSD1306_WHITE);
  display.fillRoundRect(cx + 4, cy - 21 + rightDip, 9, 18, 4, SSD1306_WHITE);
  display.fillRoundRect(cx - 9, cy - 18 + leftDip, 3, 9 - leftDip, 1, SSD1306_BLACK);
  display.fillRoundRect(cx + 7, cy - 18 + rightDip, 3, 9 - rightDip, 1, SSD1306_BLACK);
  display.fillRoundRect(cx - 16, cy - 7, 33, 19, 9, SSD1306_WHITE);

  // Eyes
  for (int side = -1; side <= 1; side += 2) {
    int ex = cx + side * 8;
    if (happy) {
      display.drawLine(ex - 3, cy + 1, ex, cy - 2, SSD1306_BLACK);
      display.drawLine(ex, cy - 2, ex + 3, cy + 1, SSD1306_BLACK);
      display.drawLine(ex - 3, cy + 2, ex, cy - 1, SSD1306_BLACK);
      display.drawLine(ex, cy - 1, ex + 3, cy + 2, SSD1306_BLACK);
    } else if (blink) {
      display.drawFastHLine(ex - 3, cy, 7, SSD1306_BLACK);
    } else {
      display.fillCircle(ex + look, cy - 1, 3, SSD1306_BLACK);
      display.fillRect(ex + look, cy - 3, 2, 2, SSD1306_WHITE);
    }
    // Blushing cheeks
    display.drawPixel(cx + side * 10, cy + 5, SSD1306_BLACK);
    display.drawPixel(cx + side * 12, cy + 5, SSD1306_BLACK);
    display.drawPixel(cx + side * 11, cy + 6, SSD1306_BLACK);
  }

  // Nose, mouth and two buck teeth
  display.drawFastHLine(cx - 1, cy + 3, 3, SSD1306_BLACK);
  display.drawPixel(cx, cy + 4, SSD1306_BLACK);
  display.drawFastHLine(cx - 4, cy + 6, 9, SSD1306_BLACK);
  display.drawPixel(cx - 5, cy + 5, SSD1306_BLACK);
  display.drawPixel(cx + 5, cy + 5, SSD1306_BLACK);
  display.drawPixel(cx, cy + 5, SSD1306_BLACK);
  display.drawRect(cx - 2, cy + 6, 5, 4, SSD1306_BLACK);
  display.drawFastVLine(cx, cy + 6, 4, SSD1306_BLACK);

  // Waving paw
  if (happy) {
    int px = (f & 2) == 0 ? cx + 22 : cx + 25;
    int py = (f & 2) == 0 ? cy + 1 : cy - 1;
    display.fillCircle(px, py, 4, SSD1306_WHITE);
    display.fillRect(px - 2, py + 3, 4, cy + 9 - py, SSD1306_WHITE);
  }
}

// ID card with radio waves rising from it. Stays inside x 83..113, y 16..46.
void uiTapCard(int y, int f) {
  display.drawRoundRect(84, y, 29, 17, 3, SSD1306_WHITE);
  display.fillCircle(91, y + 6, 2, SSD1306_WHITE);
  display.fillRoundRect(88, y + 10, 7, 4, 1, SSD1306_WHITE);
  display.drawFastHLine(99, y + 5, 10, SSD1306_WHITE);
  display.drawFastHLine(99, y + 8, 10, SSD1306_WHITE);
  display.drawFastHLine(99, y + 11, 6, SSD1306_WHITE);

  int waves = (f >> 1) & 3;   // 0, 1, 2, 3 arcs, then restart
  if (waves >= 1) display.fillCircle(98, 26, 1, SSD1306_WHITE);
  if (waves >= 2) display.drawCircleHelper(98, 26, 5, 3, SSD1306_WHITE);
  if (waves >= 3) display.drawCircleHelper(98, 26, 9, 3, SSD1306_WHITE);
}

void uiDrawStandby(int f, const String& clock) {
  display.clearDisplay();
  uiTitleBar(ICON_CARD, "READY", clock);
  uiBunny(44, (f & 7) < 4 ? 35 : 36, f);           // gentle breathing
  uiTapCard(((f + 4) & 7) < 4 ? 29 : 30, f);
  uiCentered("TAP YOUR ID", 0, UI_W, 50, 1);
  display.display();
}

String formatClock();  // in the sketch: "08:15 AM", or "" if the time is unknown

// Call often while idle. Draws a frame only when one is due, so the card
// reader keeps being polled in between.
void animateStandby() {
  static String clock = "";
  static unsigned long clockReadAt = 0;
  if (!displayReady) return;
  unsigned long now = millis();
  if (uiLastFrameAt != 0 && now - uiLastFrameAt < UI_FRAME_MS) return;
  if (clockReadAt == 0 || now - clockReadAt >= 5000) {
    clock = formatClock();
    clockReadAt = now;
  }
  uiDrawStandby(uiFrame, clock);
  uiFrame = (uiFrame + 1) % UI_LOOP_FRAMES;
  uiLastFrameAt = now;
}

// Enters standby: restarts the animation and draws its first frame at once.
void showStandby() {
  uiLog("Ready.", "Tap your ID.", "");
  uiFrame = 0;
  uiLastFrameAt = 0;
  animateStandby();
}
