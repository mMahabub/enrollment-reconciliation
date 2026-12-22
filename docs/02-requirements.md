# Requirements

These are the requirements for the first version. I kept the list short
on purpose. Anything not written here is out of scope for now.

## Who uses it

- **Specialist**: works at an agency, uploads files and fixes mismatches.
- **Manager**: works at the same agency, assigns work and checks progress.
- **Admin**: sets up agencies and users. Cannot see member data.

## What the system does
Items 1 to 5 are the core and are built first. Items 6 to 10 follow.

1. A specialist can upload the agency's member list as a CSV file.
2. A specialist can upload a carrier's 834 file.
3. A specialist can start a comparison between one member list and one
   834 file, and see when it is finished.
4. A user can see every mismatch from a comparison, grouped by type:
   - member is with the agency but missing at the carrier
   - member is with the carrier but missing at the agency
   - status is different (active on one side, terminated on the other)
   - plan is different
   - coverage dates are different
   - personal details are different (name, date of birth)
5. A user can open one mismatch and see both versions side by side.
6. A manager can assign a mismatch to a specialist.
7. A specialist can mark a mismatch as resolved, with a note saying what
   was done.
8. A user can reopen a resolved mismatch if it shows up again.
9. A user can see the full history of a mismatch: who did what, and when.
10. A manager can see a summary: how many mismatches are open, how many
    were resolved this week, and which are the oldest.

## How well it must do it

**Speed**
- A file with 100,000 members is compared in under 5 minutes.
- The mismatch list opens in under 2 seconds.

**Correctness**
- Uploading the same file twice does not create duplicate mismatches.
- If processing stops halfway, it continues from where it stopped. No
  mismatch is lost and none is counted twice.
- A file with errors is rejected with a message that says which line is
  wrong. A bad file never leaves half its data in the system.

**Privacy**
- A user sees only their own agency's data. This is enforced in the
  database, not only in the application code.
- Member details are never written to logs.

**History**
- Every change to a mismatch is recorded and cannot be edited or deleted.

**Availability**
- The upload and the mismatch list are available 99.5% of the time in a
  month. Comparisons may be delayed during an outage, but are not lost.

## Out of scope for the first version

- Sending corrections back to the carrier.
- Email or SMS notifications.
- The full 834 standard. Version one reads a simplified format with the
  fields listed above. The real format comes later.
- Billing and payments.

## Questions I have not answered yet

- How do I match the same person in two files when the member ID is
  missing or different? Name plus date of birth is the obvious answer,
  but it will produce wrong matches.
- How long should uploaded files be kept?
- Should a new comparison close old mismatches that no longer appear,
  or leave them for a person to close?