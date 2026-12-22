# Architecture

Two pictures. The first shows the system from the outside, the second
shows what is inside it.

## From the outside

![Context diagram](context.png)

Three kinds of people use it: specialists, managers and an admin.

One thing here is easy to miss. The carrier has no connection to this
system at all. It sends the 834 file to someone at the agency, the way
it does today, and that person uploads it. I did this on purpose.
Connecting to carriers directly is a project of its own, and version
one does not need it.

## On the inside

![Container diagram](containers.png)

| Part | Built with | What it is for |
|---|---|---|
| Web app | React, TypeScript | The screens. No business rules live here. |
| API | ASP.NET Core | Takes requests and answers quickly. |
| Worker | .NET worker service | Parses files and runs comparisons. |
| Queue | RabbitMQ | Holds work until a worker is free. |
| Database | PostgreSQL | Mismatches and their history. |
| File storage | Azure Blob Storage | The uploaded files, as they arrived. |
| Cache | Redis | Summary numbers for the dashboard. |

## Why it looks like this

The whole design comes from one rule: the API never does slow work.

When a file comes in, the API saves it, drops a message on the queue
and replies. That takes a moment. The parsing and comparing happens
later, in a worker, and can take minutes.

I did not start with this idea. It came out of the estimates. Most
agencies will upload in the same few morning hours, so the load at peak
is about five times the average. If the API did the work itself, a busy
morning would slow the application down for everyone. With a queue in
between, a busy morning only means results take longer to appear.

## Left out of the picture

The login provider is in the first diagram but not the second. Inside
the system only the API talks to it, and one more box did not seem
worth it.

Monitoring and tracing are missing too. They connect to every box, and
drawing them would turn the picture into a mess. They get their own
page once they exist.