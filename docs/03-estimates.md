# Estimates

Back-of-envelope numbers. None of this is measured. I just want to know
which parts of the system I should worry about before I write any code.

## Starting guesses

- 200 agencies
- 50,000 members at a typical agency. The biggest one I can imagine is
  around 500,000.
- one comparison per agency per working day
- a comparison reads two files (agency list + carrier 834)
- about 300 bytes per member row. I got this by adding up the fields:
  name, date of birth, IDs, plan, dates. Could easily be 200 or 500.
- roughly 10 users per agency

## How many rows?

One comparison is 2 × 50,000 = 100,000 rows.
Across all agencies: 200 × 100,000 = 20 million rows a day.

Spread over 24 hours that is only ~230 rows a second, which sounds like
nothing. But nobody uploads at 3am. If most files arrive between 8 and
12 in the morning (say 80% of them):

    16,000,000 rows ÷ 14,400 seconds ≈ 1,100 rows a second

So the real load is about 5x the average, and it all comes at once.
This is the reason for the queue. The API just accepts the file and
returns. Workers process it in the background, at their own speed.

## Can I hit the 5 minute target?

100,000 members means 200,000 rows to read (both files).
200,000 ÷ 300 seconds ≈ 670 rows a second for one worker.

That is not possible with one INSERT per row. It has to be batches.

Something I noticed while doing this: the biggest agency is 10x the
size, so its comparison takes about 50 minutes at the same speed. The
requirement only promises 5 minutes for 100,000 members, so I am not
breaking it. But if that one agency takes the only worker for 50
minutes, everybody else waits. I need more than one worker and some
kind of per-agency limit. Adding this to the open questions.

## Memory

Biggest file: 500,000 × 300 bytes = 150 MB. Two of those is 300 MB, and
in .NET the objects will take more than the raw bytes.

I will not load whole files. Read as a stream, one batch at a time.

## Storage

Raw files:

    15 MB per file (50,000 × 300 bytes)
    400 files a day  → 6 GB a day
    keep for 90 days → about 540 GB

That is too much to put in a database, and there is no reason to. Blob
storage, with a rule that deletes files after 90 days.

Mismatches are a different story. If 1% of members have a problem, that
is 500 per agency. But most of them are the same 500 as yesterday.
Maybe 50 are actually new each day. (The 1% and the 50 are my weakest
guesses. I have no real data for either.)

    200 × 50 = 10,000 new mismatches a day
             ≈ 3.65 million a year
    with ~5 history events each ≈ 18 million history rows a year

PostgreSQL handles that without any effort. One database. No sharding,
no partitioning for now. I can revisit it if the numbers turn out to be
10x higher.

## The API

2,000 users in total. Maybe 200 online at the same time on a busy
morning, each clicking something every 10 seconds or so. That is 20
requests a second.

20 requests a second is tiny. So the API is the easy part of this
project, and the file processing is the hard part. That is where the
design effort goes.

## Short version

- Peak is ~1,100 rows a second → queue + background workers
- Biggest file is 150 MB → stream it, in batches
- Raw files ~540 GB per 90 days → blob storage with a delete rule
- Database grows ~20 million rows a year → one PostgreSQL is fine
- API gets ~20 requests a second → keep it simple

## Things I am least sure about

- The 1% mismatch rate
- How many mismatches are really new each day
- Whether all agencies upload in the same morning window (time zones
  would spread this out)