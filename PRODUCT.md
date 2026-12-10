# Product

<!-- impeccable:product-schema 1 -->

## Platform

windows

Native Windows desktop app (WPF, .NET 9). Design work follows Windows/WPF desktop conventions, not web patterns. A web dashboard is mentioned as "planned" in `supabase/README.md` but is not the current direction.

## Users

- **Staff and faculty** of a school: they tap an RFID card on the wall terminal (ESP32 device), receive a one-time code by email, and enter it on the keypad to record TIME-IN or TIME-OUT. They never use the desktop app.
- **Desktop app operators**, signed in with Supabase Auth accounts, in three roles:
  - `admin`: everything, including users and shift settings
  - `hr`: staff enrollment, attendance logs, DTR reports
  - `viewer`: logs and reports only

Their jobs: enroll staff and link RFID cards, monitor today's attendance, review the event log, configure shifts, and generate Daily Time Records (DTR).

## Screens and Accessibility

- Desktop app screens: 1920×1080 at 100–150% Windows scaling.
- Themes: light, plus Windows High Contrast.

## Product Purpose

Staffly is an attendance system for school staff. It has two equal goals:

1. **An honest record.** RFID card plus email OTP proves the person tapping is the cardholder, which stops buddy punching. The server, not the device, decides whether a tap is TIME-IN or TIME-OUT.
2. **Less HR work.** Late, absent, overtime and undertime are computed automatically against shift rules, and DTR reports are generated and exported instead of tallied by hand.

Success means attendance records nobody needs to second-guess, and DTRs that come straight out of the system.

## Positioning

Card + one-time email code, with the server holding status integrity. A plain RFID or logbook system cannot truthfully claim that the record proves who was physically there. The tagline in the product is "Tap. Verify. Recorded."

## Operating Context

- This is a **capstone/class project**. An instructor or panel evaluates it, and it may be piloted at a school. It is not a commercial product for many schools.
- Hardware terminal: ESP32 with RC522 RFID reader, 4x4 keypad, 128x64 OLED, DS3231 RTC, green/red LEDs, buzzer, Time-In/Time-Out buttons, and an optional DFPlayer for voice prompts. It needs Wi-Fi and calls Supabase Edge Functions (`send-otp`, `verify-otp`) using a device key.
- Backend: Supabase (Postgres + RLS, Auth, Edge Functions). OTPs are sent through Gmail.
- All times are Philippine Standard Time (Asia/Manila).
- School structure: staff have department, program and position.

## Capabilities and Constraints

- Desktop views: Dashboard (present today, late today, taps today, 7-day attendance, recent activity), Staff (enroll/edit, RFID UID), Attendance Logs (search, date range, CSV export), DTR Reports (date range, hours, OT, UT, remarks), Shift Settings, and Users.
- Shift policy: shift start, late cutoff, absent cutoff (default 12:00) and shift end (default 17:00). Admins can set a per-staff custom shift. Monday–Friday are workdays. On Saturday and Sunday, late and absent are never flagged and all hours count as overtime.
- A TIME-IN after the absent cutoff is still recorded, but the day is not credited.
- Each OTP allows three tries; after the third wrong code it is retired. A forgotten TIME-OUT does not carry over: the first tap of a new day is a TIME-IN.
- Security: three failed OTP verifications within 10 minutes flag a possible buddy-punching attempt in `otp_audit_log`. OTP send has a cooldown. If the pressed button disagrees with the server's TIME-IN/TIME-OUT decision, the request is rejected as `wrong_action` and the OTP stays valid.
- Terminology to keep: TIME-IN / TIME-OUT, tap, OTP, DTR (Daily Time Record), OT / UT, Late, Absent, On time, enroll.

## Brand Commitments

- Name: **Staffly**, subtitle "Staff Attendance System".
- Assets: `Assets/staffly_logo.png`, `Assets/staffly_mark.png`, `Assets/staffly.ico`.
- Tagline: "Tap. Verify. Recorded."
- Voice in the current UI is plain and instructional ("Select Enroll staff to register someone and link their RFID card.").

## Evidence on Hand

- A working schema and functions in `supabase/migrations/` and `supabase/functions/`, plus terminal firmware in `firmware/`.
- No pilot data, user feedback, testimonials or adoption numbers exist yet. Future work must not invent them.

## Product Principles

1. **The record must be trustworthy.** Never design a flow that lets the terminal or an operator quietly change TIME-IN/TIME-OUT or bypass verification.
2. **The server decides, and the UI explains.** Statuses like Late, Absent, OT and UT come from the rules in Shift Settings, and the app shows why.
3. **HR's time is the cost being cut.** Common jobs (today's status, a DTR for a date range, enrolling a card) should take as few steps as possible.
4. **Roles limit what each person sees.** Viewers and HR see only what their role allows.
