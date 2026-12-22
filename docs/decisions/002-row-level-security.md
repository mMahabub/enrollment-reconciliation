# 2. Keep agencies apart with row-level security in PostgreSQL

## Problem
Many agencies share the system. One agency must never see another's
data. This is member health information, so a leak is serious.

## Options
1. A separate database for each agency.
2. One database, and every query filters by agency in the code.
3. One database, and PostgreSQL itself filters every row by agency.

## Decision
Option 3. Every table has an agency ID, and a database policy hides
rows that belong to other agencies.

## Why
- With option 2, one forgotten filter in one query is a data leak.
  Sooner or later someone forgets.
- With option 3, a forgotten filter returns nothing wrong. The
  database refuses on its own.
- 200 separate databases would be expensive and slow to migrate.

## Cost
- Every connection has to say which agency it is working for before
  it runs a query. If that step is skipped, queries return no rows,
  which is safe but confusing to debug.
- The Worker handles many agencies, so it must switch agency carefully
  between jobs.
- A very large agency cannot easily be moved to its own hardware.