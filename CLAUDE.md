# Rummy51

An Israeli-popular variant of Rummy (not an Israeli game — Rummikub is the
Israeli one, and it is different): ASP.NET Core API + Angular client,
multiplayer only.

## Working agreements

- **Never commit without being asked.** Finish, report, stop.
- One step at a time. Explain a design before writing it.
- Code, comments and commits in English. Conversation in Hebrew.
- Hold the code to the rules below, and say so when a change would break one.

## How the code should read

Guides, not gates — a rule may be broken when following it would hurt, and that
is worth a word in the commit message.

Nothing enforces any of this, which is how a seat component came to hold a drag
engine and a page component a whole animation director: no commit added them,
each one grew a reasonable piece at a time and nobody saw the total. So one
alarm counts what the reading cannot. `.claude/hooks/file-shape.js` measures
two ways a file can be carrying too much, and asks about either.

**Too long** — past 250 lines of TypeScript or C#, or 180 of a template, which
is the size at which everything healthy here sits. Is it still one job?

**Too much prose** — past the share of its lines a file that length is allowed
to spend on comment:

| lines | prose |
|---|---|
| up to 50 | 40% |
| up to 100 | 35% |
| up to 150 | 30% |
| up to 200 | 25% |
| above that | 20% |

That one watches the writing rather than the code, because prose is cheap to
produce and expensive to keep true: a comment that restates a rule is a second
copy of it, and the copy in the code is always the one that goes stale, since
it is not the one anybody opens when the rule changes. A fifth is the line for
anything of real size, and it slides for the short ones because a percentage
of a thirty-line file is a percentage of almost nothing — one honest trap in a
type that small is over a fifth and is right to be.

Neither blocks anything and neither number is a budget to write up to; they
only make somebody look. Their silence is not a clean bill of health, and the
answer is sometimes no.

These sit above the prose line on purpose, and should go on doing so:

```
core/dom/flight.ts              pages/table/dealing.ts
pages/table/crossings.ts        pages/table/card-journey.ts
pages/table/meld-journey.ts     pages/table/player-hand/hand-drag.ts
                                pages/table/player-hand/player-hand.ts
```

They are the layer that measures the DOM and moves things in it, and almost
every comment in them is a trap: why a measurement is read before the render
that follows it, why an effect is `untracked`, why the hand must not slide
while a card is being dragged. Each of those describes a bug this project
actually had. Delete them to reach a number and the bugs come back — which is
not a guess, because two of them came back once already.

`dealing.ts` sits above the length line on purpose as well.

Everything else the sweep names is unfinished rather than exempt.

```bash
node .claude/hooks/file-shape.js --all     # every file, not just the one just written
node .claude/hooks/rule-links.js           # the rules and the code, checked against each other
node .claude/hooks/line-report.js          # where the lines are, and what share of them is code
```

`rule-links.js` asks both ways round, because code that names a rule by its
number is only safe while the number still means what it meant. A number in
the code that names no rule is a rule deleted under it. A rule nothing points
at is a rule nobody is holding anybody to — which makes that second list the
list of what is still open in the game, worked out rather than remembered. It
cannot tell a rule that is unenforced from one that needs no enforcing: 7.5
says nobody has to take the finishing card, and there is nothing to enforce
about a permission.

It reads a number and only a number. A comment naming a whole chapter used to
stand for every rule in it, which reads well at the top of a file and hid an
open rule three times in one day. And a pointer from under `Tests/` is counted
apart, since a rule held to by a test and by nothing that ships is not a rule
the game enforces.

`line-report.js` is the one that is not about anything being wrong. It says
where the lines are and what share of them is code, by layer and by file, so
that two readings a month apart can be put beside each other and say which
way this is moving. All three read the same walk, which is `files.js`.

That second half matters more than it sounds. As a hook it only ever sees what
is being touched, so a file that grew and was then left alone is never asked
about again — and if the hook misses a run, which has happened, nothing says
so. The sweep is what makes a deliberate look cheap: run it when a feature
lands, read the two or three files it names, and decide. It says where; only a
reader says whether.

**Functions**

- One thing, and the name says what, not how. If the name needs "and", it is
  two functions.
- Readable without scrolling. If it does not fit, the shape is wrong, not the
  screen. No line count: a budget only buys functions cut mid-thought.
- One level of abstraction. Orchestrating three calls and then parsing a string
  is two jobs.
- Guard clauses over nesting. A condition that ends the work returns at once.

**Components**

- A component either arranges other components or renders one thing.
- Logic that is not presentation belongs in a service. The component asks and
  shows; it does not decide.
- A template that needs a comment to follow is two components.

**Reuse**

- Extract on the third occurrence, not the second. Resemblance between two
  places is usually coincidence, and merging them too early is what grows the
  flag parameters nobody dares touch. Duplication is cheap; the wrong
  abstraction is not.
- Share behaviour, not shape.
- A parameter added only to make something reusable means there was no reuse.

**Everywhere**

- Names instead of comments. Comment *why*, never *what*.
- A game rule is stated in `docs/rules.md` and named from the code by its
  number — `// rules 5.7, 5.9` — never restated. A rule written twice is a rule
  that will be changed once, and the copy that rots is the one in the code.
- What a comment is for is the rest: a trap that makes correct code look wrong.
  If deleting it would not cost anybody an hour, the name should have carried
  it.
- Delete rather than comment out. Git remembers.
- Read the whole file before giving something a second job. A targeted edit
  shows a diff, never a size, and a file is only ever read by whoever opens it.

## Layout

```
Rummy51.Domain          entities, game rules       no project references
Rummy51.Application     use cases, contracts       -> Domain
Rummy51.Infrastructure  EF Core, Identity, impls   -> Application
Rummy51.Server          controllers, DI, pipeline  -> Application, Infrastructure
rummy51.client          Angular 22
Tests/                  a suite per project        -> the project it holds
```

References point inward. `Application` declares an interface; `Infrastructure`
implements it and registers it in `AddInfrastructure`. Anything web-specific
(the auth cookie, the HTTP pipeline) belongs to the server, not Infrastructure.

## Running it

The halves start separately — do not re-add `ASPNETCORE_HOSTINGSTARTUPASSEMBLIES`
to `launchSettings.json`.

- Server: F5 in Visual Studio (`https` profile), opens `/swagger`
- Client: `cd rummy51.client && npm start` → `https://localhost:57541`

`npm test` runs the client's suites on vitest, in about two seconds. The
karma config the CLI scaffolded is gone: its packages were never installed
and `ng test` had never run once.

`npm run lint` is the client's other guard: six rules of our own in
`eslint.config.js`, each answering to a line written above, plus what Angular
and TypeScript recommend. The list is short on purpose — a hundred rules
switched on and half switched off again is a file nobody understands. The
server has no equivalent; `Nullable` is on, which is the large one, and no
analyzer settings beyond that.

The dev server proxies `/api` to `https://localhost:7115` (`src/proxy.conf.js`,
override with `API_TARGET`), so no CORS in development. `SpaRoot` and the
`.esproj` reference stay in the csproj: publish bundles Angular into `wwwroot`.

To look at it on a phone on the same network, `npm run lan` serves on every
interface rather than on loopback alone. Allow TCP 57541 through the firewall
on the private profile once, then open `https://<this machine's address>:57541`
there. Only that one port is exposed: the dev server reaches the API over
loopback as it always does. The ASP.NET development certificate names
`localhost` and not an address, so the phone warns and the warning has to be
accepted; everything behind it works, the hub included. Signing in through
Google does not, because that address is not a registered redirect - use an
email and a password.

A build failing with MSB3027 means the server is running and holding its output.
Stop it, or build with `-p:BaseOutputPath=<temp>/` to check compilation only.
`dotnet test` builds before it runs and so meets the same wall; the same
flag, or `BaseOutputPath` in the environment, gets past it.

`Testing` in `appsettings.Development.json` holds aids for testing a game by
hand. The section is bound only when the host is running in development, so
writing it into a deployed configuration switches nothing on. `MarkJokers`
tells every client where the jokers are lying in the deck, which is the only
practical way to work on a cut that finds one twice in a hundred hands — and
plainly a cheat once that deck becomes the stock. `FourPairs` shuffles the
first deal over until somebody can force a redeal under 12.9, which is one
deal in about a hundred and twenty and so is the same problem; it costs a
few milliseconds and the deal it settles on is a shuffle like any other.

It also runs at https://playrummy51.com, since 28 November 2026.
[`docs/hosting.md`](docs/hosting.md) says on what and how it is updated,
what the in-memory tables decide about where it can live, and which of the
five things that had to come first still have not. What runs there is
`Dockerfile` and `deploy/`; the secrets are in a `.env` on the server and
nowhere in this repository.

## Database

PostgreSQL. Connection string in `appsettings.Development.json` (local machine,
by the owner's decision).

`EFCore.NamingConventions` maps identifiers to `snake_case`. Identity's tables
are renamed in `Rummy51DbContext.OnModelCreating`:

```
players  roles  player_claims  player_logins  player_tokens  player_roles  role_claims
```

`__EFMigrationsHistory` keeps its default name — renaming it after a migration
is recorded leaves EF unable to find its own bookkeeping.

```bash
dotnet ef migrations add <Name> --project Rummy51.Infrastructure --startup-project Rummy51.Server --output-dir Persistence/Migrations
dotnet ef database update --project Rummy51.Infrastructure --startup-project Rummy51.Server
```

## Identity and authentication

`Player : IdentityUser<Guid>` lives in `Domain`; the email is also the
`UserName`, unique in the database as well as in `RequireUniqueEmail`.
`DisplayName` is separate: free text, may be Hebrew, need not be unique.

**Cookies, not JWT** — Angular is served from the server's own `wwwroot`, so the
browser can carry an `httpOnly`, encrypted, sliding credential. `SameSite=Lax`.
Cookie auth's redirect-to-login default is replaced with 401/403 in
`CookieAuthenticationSetup`, since this is an API.

The cookie is opaque to the client, so `GET /api/auth/me` is how Angular learns
who is signed in.

- Timings from the `Authentication` config section, never from code.
- Never handle a password outside `UserManager`.
- `EmailConfirmed` is set on registration **because nothing sends mail yet**.
  So is the absence of password reset — a typo in the password strands an
  account. Both change once there is a mail sender.
- Role tables exist, unused. `PhoneNumber` inherited, unused.
- `InvalidCredentials` covers both an unknown address and a wrong password:
  distinguishing them reveals which addresses are registered. For the same
  reason an account locked out answers `TooManyRequests`, the code the rate
  limit uses, and an unknown address is locked out after as many failures
  (`UnknownAddressLockout`). Registration still reveals it, as
  `DuplicateEmail`, until a mail sender can answer by mail instead; and an
  unknown address answers faster, since no password is hashed for it.

## Error contract

**The server never sends display text.** Every failure is a stable code plus an
ordered parameter array; the client owns the wording.

```json
{ "status": 400, "title": "ValidationFailed", "traceId": "...",
  "errors": [{ "code": "PasswordTooShort", "parameters": ["8"] }] }
```

`parameters` is always present, possibly empty. `title` and `type` are for
whoever reads the response by hand.

Three paths produce that shape and all three must keep producing it:
`Result<T>` → `ApiProblem` in a controller, `ModelStateErrors` for model
binding, and `GlobalExceptionHandler` for anything uncaught.

- **Expected failures are returned, not thrown.** `Result<T>` carries
  `FailureKind` so the controller picks 400, 401 or 409.
- Codes name field and rule together (`EmailRequired`) so most need no
  parameters.
- A code is letters and digits only; framework prose becomes
  `MalformedRequest` rather than reaching the client as a lookup key.
- Request DTOs avoid the `required` modifier: `System.Text.Json` would reject a
  missing property in English prose before validation runs.
- An exception never reaches the client. `traceId` links it to the log.

## Client

Angular 22, standalone, **zoneless** — `zone.js` is not installed. Template
state must be a `signal`, or an async assignment will never render. Use `@if` /
`@for`.

**Three files per component, always**: `.ts`, `.html`, `.scss`. No inline
template, no inline styles, even where the stylesheet is nearly empty.

**One component to a folder**, and folder, files, class and selector all say
the same name: `field-error/field-error.ts` holds `FieldError`, selected as
`app-field-error`. A wrapper small enough to feel like it belongs beside its
sibling still gets its own folder. The one exception is the root, `app.ts`
sitting directly in `src/app` as `app-root`, which is Angular's own layout.

SCSS, no utility framework. Tokens are custom properties in
`styles/_tokens.scss`, so a stylesheet uses `var(--felt-500)` without importing
anything. `styles.scss` holds the reset and the few element styles that several
pages share — `.btn-primary`, `.btn-ghost`, `.field-input`. Breakpoints come
from the `from()` mixin: `@use 'breakpoints' as *;`.

**Logical properties only** — `margin-inline-start`, `inset-inline-end`,
`padding-block`; never `left`, `right`, `margin-left`. That is what makes the
layout mirror when the language changes, and a stray `margin-left` is only
noticed by whoever reads English. Exception: a wrapper around an email or
password input is `dir="ltr"`, since both read left to right in any language.

**An icon is a component**, not markup in a template and not an `<img>`. An
image file cannot be recoloured — `currentColor` does not reach inside it — and
these icons take their colour from whatever contains them. A picture whose
colours are fixed, such as a logo, is a file and an `<img>`.

A card is one of those: an `<img>` of an SVG in `public/cards`. There are two
decks. The second, `cards/corners`, is the first with both indices drawn
twice the size and with a heavier pen, and the pips and pictures between them
shrunk to stay out of their way — which is what makes a card legible when all
that shows of it is its corner. Weight carries at that size where height does
not: a rank is a stroked path, so it is one number, and eighty is the widest
pen that fits the box the glyph is drawn in, which is why the box is also told
to stop clipping. Everything on screen reads from it, through
`pictureOf` in `core/cards/deck.ts`, which is the one place the path is
written. It was meant for the hand alone and the whole-card deck for
everywhere a card is seen whole - but cards lie over one another nearly
everywhere they are shown here, and where they do not, the larger index
costs nothing. Nothing reads `public/cards` any more; it is the deck this
one is generated from. It is generated and never drawn by hand — `npm run cards` builds it from the source deck, so a change there can
be carried over.

ngx-translate loads `public/i18n/<code>.json` at runtime. Hebrew is the default
and carries `dir="rtl"`. Adding a language: an entry in `LANGUAGES`, a widening
of `LanguageCode`, and the JSON file.

Server error codes are translation keys under `errors.`; the ordered parameters
become `{{0}}`, `{{1}}`. Forms validate the same rules as the server and express
failures as the same codes, so one table and one component serve both.

A session is restored before the first render (`provideAppInitializer`), and
guards run both ways — signed out away from `/lobby`, signed in away from the
forms.

Nothing of the app opens in a tab of its own once somebody is signed in.
Every tab is a connection to the hub and an account is allowed one, so the
new tab takes it over and the old one is told it was signed in elsewhere -
at a table, that hands the hand to 3.6. Whatever has to be read without
leaving a page opens over it, as the rules do.

## The game

The rules live in [`docs/rules.md`](docs/rules.md) — the deck, the deal, a
turn, runs and sets, going down, finishing, scoring, and what is still
unsettled. Read it before touching anything under `Rummy51.Domain/Game`, and
settle a rule there in the same change that enforces it, or the two drift
apart and the written one is the one everybody trusts.

Every rule has a number of its own, and the numbers never move: a new rule
goes at the end of its chapter even where it reads better in the middle, and
a deleted one leaves its number empty rather than passing it on. Code that
enforces a rule names the number and says nothing else about it, so `grep`
on a number finds every place it is held to — in the client as well as the
server. The deliberate twins (`Melding.cs` beside `melds.ts`, `Worth.cs`
beside `worth.ts`) are checkable rather than promised because both suites
assert rule 5.3's own worked examples, card for card: the first run of them
found `isMeld` on the client missing its minimum length.

There is one more copy, and nothing checks it. `shared/rules-dialog` tells
a player the same rules short, in both languages, under `rules.` in the
translation files - a second telling on purpose, since `rules.md` is
English and written to be enforced rather than learned. A rule changed in
`rules.md` is a rule to look for there.

## State of play

Done: project layout, player table, error contract, Swagger at `/swagger`,
`/api/auth` (`register`, `login`, `logout`, `me`), signing in through Google
and linking it to an account that already holds the address, the lobby roster
over SignalR, and `/api/account` behind a profile menu in the header — display
name, and a password that can be added as well as changed.

A picture can be uploaded, cropped in the browser and re-encoded on the
server, which keeps nothing of the original file — its EXIF, and the GPS a
phone writes into it, included. That sentence was written long before it
was true: the encoder carried the EXIF profile across, and the first test
ever written against `SquarePicture` found it. The pixels are now all that
is read and all that is drawn, and five tests say so - with
`dotnet run scripts/avatars.cs` to ask the same of what is really in the
database, since a row stored before the fix still carries what it carried. The drawing is
SkiaSharp: ImageSharp's licence is Apache 2.0 for a project like this one
but its build task fails a Release build until a key is declared, which is
a thing to meet while deploying and not before. It lives in `player_avatars` rather than on
the player row, which Identity reads on every authenticated request, and is
served from a URL carrying a tag of its contents so the answer can be cached
for good. A provider's picture and the player's own are both kept; the player
says which to show.

A table is opened for a number of seats, a mode and a number of jokers, and
starts the moment the last seat is taken. One rule runs through all of it: a
player occupies at most one seat, so opening a table and joining one are the
same move and neither is possible while already seated. Tables live in memory
(`InMemoryTables`) and nothing about them is in the database. A hand reaches
the players at that table over a SignalR group rather than the lobby, which
was arranged before any cards existed because of what it carries next.

The deck is two packs and the jokers the table was opened with. A card is one
of the fifty-two or a joker and nothing else; the ace is fourteen, because it
is worth eleven wherever it is used, A-2-3 included. Shuffling is Fisher-Yates
from a seed that is kept, so an odd hand can be dealt again exactly as it was.
The cutter clicks a card in the fan laid out on the felt: that card is the
finishing card, and a joker there is theirs instead — it travels to their seat
and lies face up for the table to read — and costs them one of the cards they
would have been dealt, so everyone still ends the deal holding the same
number. The deal runs from there, and it is where secrecy starts: a hand
reaches the player holding it and nobody else, while every other seat is told
a count and shows a pile of backs.

A hand is held overlapped and reads left to right, lowest on the left. That
line and the melds laid on the table are the only places in the client that
do not mirror with the language, because a row of cards is not writing: the
index a card is known by is printed in its top left corner, so a card has to
be covered on its right and not on its left. All that shows of a card is the
corner that names it, and fifteen cards in one line across a phone leave
seventeen pixels of each — not a card anybody can read — so below the `sm`
breakpoint the hand is laid in two lines and the corner doubles. A line keeps
a place for every card it will hold from the moment the first one lands, so
nothing shifts as the deal goes on, and the felt gives up the room for both
lines before the cut rather than in the middle of it.

The hand is the player's to arrange. One press of the sort button lays it by
rank and the next by suit, because going down needs a run and a set at once
and no single order shows both; jokers go past the highest card and the ace
sorts beside the king, which is the one thing no single line can help. A card
is dragged where it is wanted and the rest part to let it in, and where the
hand wraps is the player's too — only carrying a card between the lines moves
the break, so a run gathered on one line stays there. None of this crosses
the wire: the server sends a hand and is never told an order.

What a run and a set are is written twice, on purpose. `Melding.cs` is the
one that decides - the server refuses anything it disagrees with - and
`core/cards/melds.ts` is there so the screen can answer the player without
asking. The copy exists because the thing the screen reads is the hand as
its owner has arranged it, and an arrangement never crosses the wire: a band
that waited for a round trip would lag the finger that drew it. The same
goes for `Worth.cs` and `core/cards/worth.ts`. Each pair is changed together
or not at all, and where they disagree the server is right.

Runs and sets are banded as they are laid. The scan reads the hand as it is
arranged rather than searching it for the best it could be — a meld is a meld
because the player has put the cards beside each other, which is also why one
broken across two lines is not one. Being a meld and being allowed to go down
are different questions, and both are now asked. The band is deep enough to take hold of, and that is
what it is for: a finger on the band carries the whole run, a finger on the
card above it carries one card out of it.

A turn is a card in and a card out, and between them cards onto the table.
Tapping the band that marks a run lays that run down - the band already says
these cards go together, so dragging it carries them together and tapping it
plays them together. Several may be laid in one turn and one card still has
to be thrown afterwards.

Going down is three questions and they are asked in three places, because
they fall due at three different moments. A meld is refused as it is laid if
it is not a run or a set. What a turn has laid has to come to fifty-one with
a clean run among it, and that is asked when the throw ends the turn, since
until the throw lands anything can still be taken back. And a player has
gone down the moment what they laid stands as a showing rather than when the
throw makes it final - which is what lets going down and adding to the table
happen in one turn, and what takes the right away again if part of the
showing is taken back.

Only a player who is down may add a card to a meld lying there, or buy a
joker out of one with the card it stands for. And whatever is taken off the
table is back on it before the turn ends - the card off the discard pile and
a bought joker are one rule and not two, so there is one account of what a
turn owes and one question asked of the hand. A card off the stock owes
nothing; the stock is not the table. A throw refused says which of the two
caught the player, and the card that has to go back takes the place of the
one they tried to throw, so it is standing clear when the notice is read and
the next place they press lays it.

The screen says where a hand stands before any of that is asked: what the
melds in it come to, whether one of them holds a clean run, whether that is
enough to go down on, and what the hand would cost if it ended now. It reads
the hand as its owner has arranged it, which is why it can answer without
asking.

Anything a turn did can be taken back, last thing first: the melds in the
order they were laid, and after them the card taken off the discard pile. A
card off the stock never goes back. Putting it where it came from would let
a player look at the top of the stock and then decide not to have looked,
and there is no undoing knowing something.

Cards are seen to cross between a hand and the felt, whichever way they are
going. The thing that shows it is not told the direction: it is given cards
to watch and where they are now, and after the table has been drawn again it
finds them wherever they ended up. That is also why taking back a card off
the pile needs no animation of its own - the cards it was watching did not
move, so nothing travels.

The table fits the screen and never scrolls, which is what `fits` on the
page shell asks for: a card below the fold is a card nobody can reach. So
the board does not grow to hold more - what gives way as it fills is the
size of the cards laid on it.

A card laid carries a small green triangle in its bottom left corner -
the one corner a laid card never loses, a run covering each card on its
right. It lights as the card lands and goes out when the next player
draws, so the table can read what the last turn did while the next one is
being thought about. The hand keeps the numbers and the board answers for
them, which is why taking a meld back takes its marks with it and nothing
in `Hand.Undo.cs` knows any of this exists.

A hand that ends is shown before the table is asked anything: the board
as the last turn left it, and then what everybody was still holding -
which is 11.7, and the one place in the game where 11.1 lets go. Five
seconds and fifteen, and either ends early once everybody watching has
pressed through it. The stages are the table's own and not each screen's,
and that is the whole of why they are in `OpenTable.Showing.cs`: a screen
keeping its own clock would have the table's running underneath it, and
10.8 reads a clock run out as a seat given up, so whoever read the hands
would have paid for reading them. The cards reach a client only while the
hands are being shown and at no other moment.

A hand that ends is counted. Chapter 8 scores it, chapter 12's agreed
redeal and 6.6's rummy double it, and 8.3 places everybody - the winner
always first, since only their score is a minus, and equal scores sharing
a place and leaving the next one empty. The window that says so is the
same window that asks the one question a finished game has: another at
this table, or the chair given up. Fifteen seconds, and 10.8 reads
silence as going, which is the other way round from 12.4 and says why.
Everybody staying deals again with the deal moved on under 2.1; anybody
going leaves a chair for the lobby, and the table deals as a new one once
somebody takes it. That is also the first thing here that reads
`GameMode` rather than only checking it.

What a hand produced outlives the table it was played at: six tables hold
the games, who sat where, the deals, what each player came to, and every
redeal put to the table with what each of them said to it. A game also
keeps what it came to for each player - how many hands they lasted, what
they came to, which hand put them out under 9.4 and where 9.5 placed them
- which could be added up again out of the hands and is written down all
the same, because a game already played must keep the standing it was
played to.

All three modes of 9.2 are played. A survival game goes on until one
player is left in it; a series is the number of hands it was opened for,
and some of those count for more before a card of them is dealt - 8.4
fixes which, and 8.5 sends a redeal's doubling on from a hand already
doubled to the next one that is not. A hand is told what it counts for as
it is dealt and scores itself by it, so it still knows nothing of the game
it belongs to: the series is `Series.cs`, and the table asks it. The pad
lays every hand of a series from the first deal, so where the heavy hands
lie is read before anybody plays one. A tie at the top of a series is a
shared win under 9.8, which is why who won is a list and the games table
records no single winner for it.

Still open in the game: tables still live in memory, so a restart loses
every table in play, though no longer the results of what was played in
them.

3.5 fills a stock that has run out from the pile of what everybody threw.
It went unenforced for a long time on the grounds that this stock does not
run out, which was true of a hand somebody plays and not of one the server
plays by itself: four windows left idle take a turn every five seconds
under 3.6, each one drawing, and fifty cards are gone in four minutes. So
it is enforced now. The card last thrown stays where it lies, the table is
told before anything moves, and what the shuffle came out as is written
down - no seed reaches a restock, since what goes into one is whatever the
table happened to throw.

That leaves one rule held to by nobody, and on purpose. 7.5 says nobody
has to take the finishing card, which is a permission and has nothing to
enforce. It is the whole of what `rule-links.js` names.

Registration and signing in with a password are rate limited by address,
from `RateLimits` in configuration, and a refusal is a 429 in the error
contract's shape.

Still open around it: the Google link on the account page; a CAPTCHA on
registration — it cannot require a credential, so that and the rate limit
are its only protection — and a mail sender, which unblocks password reset,
email confirmation and changing an address.

All four suites are written, a sitting at a time. `dotnet test` runs 344
of them - 184 over the rules, 118 over the tables and the lockout, and 42
over the pipeline
- and `npm test` 142 more over the client's `core/`. Every test is named
after the rule it holds the code to. The server's suites live under
`Tests/`, one folder per project held; the client's live beside what they
test, as Angular looks for them, and `rule-links.js` knows a test by its
name rather than by where it sits.

The tables are reached through `InMemoryTables` and never behind it, since
who is asking is half of what that project decides. Two things it needs are
cheats: `FakeTimeProvider`, because rule 3.6 is the whole of what moves a
table nobody is pressing anything at, and `ArrangedHand`, because a hand
that can be gone out with is one deal in some enormous number and nothing
across chapter 9 is reachable until one is.

The server's is the only one that starts anything. It boots the real
pipeline with nothing in it replaced - not the cookie, not the exception
handler, not the model binding - because what crosses the wire is all it
asks about, and it runs as Testing rather than Development so that the
framework's own exception page is not what answers. Only the account
service is a double, being the one thing behind the wire that wants a
database, and that is also what it cannot reach: no test there is signed
in, because the cookie is real. Its log goes to a recorder rather than
the console, so that the exception one test throws on purpose is told
apart from one nobody asked for - the second being a failing test there
rather than a line somebody has to notice.
[`docs/testing.md`](docs/testing.md) holds the decision, which project is
taken in which order and why, where it has got to, and what none of it will
catch.
