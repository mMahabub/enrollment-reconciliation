# The problem

## Who has this problem?

Health insurance agencies and brokers. An agency enrolls members into
health plans and keeps its own list of who is covered. The insurance
carrier keeps a separate list and sends updates as 834 enrollment files.

The person who feels the problem is the operations or enrollment
specialist at the agency. Part of their job is making sure the agency's
list and the carrier's list say the same thing.

## What goes wrong today?

The two lists drift apart. Common cases:

- The agency shows a member as active, but the carrier has terminated them.
- The carrier has a member the agency has no record of.
- Both have the member, but the plan, the coverage dates or the
  dependents are different.

Most agencies check this by hand, comparing spreadsheets or reading the
834 file line by line. It is slow and easy to get wrong, so it is done
rarely, and many mismatches are never found. Often the first person to
notice is the member, when a claim is denied at a pharmacy or a clinic.

## What does it cost them?

- Staff time. Comparing a large file by hand can take hours, every time.
- Money. An agency can lose commission on members the carrier dropped,
  or keep paying for members who left.
- Trust. A member who finds out at the pharmacy that they have no
  coverage blames the agency.
- Risk. Without a record of what was checked and when, the agency
  cannot show an auditor that it handled the problem correctly.

## What does "solved" look like?

A specialist uploads the agency's member list and the carrier's 834 file.
Within minutes the system shows every mismatch, grouped by type, with a
plain explanation of what is different.

Each mismatch can be assigned to a person, marked as resolved, and
reopened if it comes back. Every action is recorded with who did it and
when.

Success means:

- A file of 100,000 members is compared in under 5 minutes.
- No mismatch is missed, and none is reported twice.
- One agency can never see another agency's data.
- Six months later, the agency can show the full history of any mismatch.

## What this project is not

- It does not change data at the carrier. It finds and tracks problems;
  people fix them.
- It uses only generated test data. No real member information is used.