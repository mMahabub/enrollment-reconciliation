# 3. Process files in a background worker, not in the API

## Problem
Parsing and comparing a file takes minutes. The largest takes close to
an hour. A web request cannot wait that long.

## Options
1. Do the work inside the upload request.
2. Start a background task inside the API process.
3. Put a message on a queue and let a separate worker do it.

## Decision
Option 3. The API saves the file, publishes a message and answers the
user straight away. A worker picks the message up.

## Why
- The estimates show a morning peak about five times the average. A
  queue turns that peak into a longer wait, not a slow application.
- If a worker crashes halfway, the message is still on the queue and
  another worker takes it. Option 2 loses the work when the API
  restarts.
- I can add workers without touching the API.

## Cost
- The user does not get the result immediately. The screen has to show
  progress and update when the work is done.
- A message can be delivered twice, so the worker must give the same
  result if it processes the same file again.
- One more thing to run and watch: the queue.