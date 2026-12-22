# Domain

The picture first, then the words.

![Domain diagram](domain.png)

## Words I use

I want the same word to mean the same thing in the code, the database
and when I talk about it.

- **Agency**: a customer of this system. Everything belongs to exactly
  one agency.
- **User**: a person who works at an agency.
- **Member**: a person covered by a health plan. Members are data inside
  files. They are not users and never log in.
- **File**: one upload. Either an agency member list or a carrier 834.
- **Comparison**: one run that checks one agency list against one
  carrier file.
- **Mismatch**: one difference found by a comparison, about one member.

## What happens

1. File uploaded
2. File parsed (or File rejected, if the file is bad)
3. Comparison started
4. Comparison finished (or Comparison failed)
5. Mismatch found, once for each difference
6. Mismatch assigned
7. Mismatch resolved
8. Mismatch reopened, if the same problem comes back. It then goes back
   to being assigned.

## Rules

These are the rules the code must never break. They belong in the domain
layer, not in controllers.

**File**
- A file is either fully accepted or fully rejected. Never half.
- A file cannot be changed after upload. A correction is a new file.

**Comparison**
- A comparison needs exactly two files: one agency list and one carrier
  file, both from the same agency.
- Both files must be parsed before a comparison can start.
- A finished comparison cannot be changed. Run a new one.

**Mismatch**
- A mismatch is about one member and has one type (missing, status,
  plan, dates, details).
- A mismatch is always in one state: Open, Assigned or Resolved.
- Only these moves are allowed:
  - Open → Assigned
  - Assigned → Resolved (a note is required)
  - Resolved → Assigned (this is "reopened")
- A mismatch can only be assigned to a user from the same agency.
- Every move is written to history with who and when. History is never
  edited or deleted.

**Agency**
- Nothing is ever shared between agencies. Not files, not users, not
  mismatches.

## Not decided yet

- If today's comparison finds the same mismatch as yesterday's, is that
  one mismatch or two? I think it should be one, found again. But then
  I need a way to recognise "the same mismatch", which leads back to the
  member matching question in the requirements.