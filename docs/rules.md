# The rules of Rummy 51

The rules as a player would state them. They are written down because they
exist nowhere else: they came out of conversation.

This is where a rule is stated and `Rummy51.Domain` is where it is enforced,
and neither stands without the other. When a rule is decided or changed, it
is changed here in the same breath. Where something below says it is
unsettled, ask rather than decide.

## How to point at a rule

Every rule has a number that belongs to it alone, and code that enforces one
names the number rather than repeating the rule:

```csharp
// rules 5.7, 5.9
public bool AddTo(int seat, int meldAt, int cardId, MeldEnd end)
```

That is the whole of the documentation such a method needs. A rule written
twice is a rule that will be changed once, and the copy that goes stale is
always the one nobody was reading.

**The numbers never move.** A number is given out once and means that rule
for good: a new rule goes at the end of its chapter even where it reads
better in the middle, and a rule that is deleted leaves its number empty
rather than passing it on. Renumbering would quietly repoint every line of
code that names a number, which is the failure this is here to prevent.

## 1. The deck

**1.1** Two packs always, a hundred and four cards, plus the jokers the table
was opened with: none, two or four.

**1.2** The ace is worth eleven wherever it appears, A-2-3 included, which is
why `Rank` starts at two and nothing is worth one. Every picture is worth
ten. Every other card is worth its number.

**1.3** A joker lying on the table is worth whatever the card it stands in
for is worth. A joker in somebody's hand is worth twenty, which is a
different question: on the table it is a card, and in a hand it is a card
nobody got to use.

## 2. Dealing

**2.1** The first dealer is drawn at random and the deal moves on by one
every hand.

**2.2** The player before the dealer cuts, and the card they stop on is the
finishing card.

**2.3** A joker there is the cutter's instead — face up, where the whole
table can see it — and it costs them one of the cards they would have been
dealt, so everyone still ends the deal holding the same number. If the next
card is a joker too, the same again.

**2.4** Then three cards to each player four times round, and a last pass of
three to the first player and two to everyone else: fifteen for the player
after the dealer, fourteen for the rest.

## 3. A turn

**3.1** The player after the dealer opens by discarding. They take no card —
the fifteenth they were dealt is their draw — but like anybody else in their
turn they may put cards on the table before they throw.

**3.2** After that each player in turn takes either the card the player
before them discarded or the top of the stock, and ends by discarding.

**3.3** Only the top of the discard pile is visible.

**3.4** Whatever is taken from the board is back on the board before the turn
ends. A card taken from the discard pile has to go down that same turn, and
so does anything else a player picks up from the table.

**3.5** If the stock runs out, the discard pile is shuffled and becomes the
stock. The card last thrown stays where it lies, so there is always one to
take from the pile. It happens at the end of the turn that emptied the
stock and not in the middle of one, and the table is told and every player
says they have seen it before the hand goes on. Nobody may refuse, there
being no hand without a stock; what the saying-so is for is that a deck
which changed while somebody was looking elsewhere is a deck they never
saw.

**3.6** A turn nobody takes is taken back. Everything that turn did is
undone, last thing first — the runs and sets it laid, and the card it took
off the discard pile, which goes back where it came from — and then a card
off the stock goes straight onto the pile. The player comes back to the hand
they walked away from, one card of the stock the poorer for it, and the table
is as they found it. How long a table waits before deciding a turn is
nobody's is the table's own business and not a rule of the game.

## 4. Runs and sets

**4.1** A run is three or more of the same suit in ascending order; a set is
three or four of the same rank. Neither may hold two cards in one place: a
run has a place for each rank it covers and a set one for each suit, and
the two packs of 1.1 change neither.

**4.2** Q-K-A is a run and A-2-3 is a run. K-A-2 is not, because the ace does
not turn the corner.

**4.3** One run may hold both of 4.2 at once. A-2-3-...-K-A is fourteen
cards in fourteen places, an ace standing at each end, and it turns no
corner: the places run from one to fourteen and there is nothing outside
them to turn into. It is two of the deck's aces and not one card laid
twice, which is why 4.1 does not reach it.

## 5. Going down

**5.1** A player needs at least fifty-one points on the table in one move,
and among what they lay there must be a clean ascending run of at least three
cards with no joker in it.

**5.2** The clean three may be part of a longer run that does use a joker:
6-7-8-joker-10 holds one, 5-6-joker-8-9 does not.

**5.3** Everything laid counts for what it is worth, a joker counting as the
card it is standing in for — with one exception, and the exception is the run
that is providing the clean three. Only the clean part of that one counts.

So 6-7-8-joker-10 laid with three tens comes to exactly fifty-one: three tens
are a set and a set can never be anybody's clean run, so the run has to
provide it and is worth twenty-one there rather than thirty-nine. But
5-6-7-joker-9 laid beside a clean run of its own is worth all of thirty-five,
because it is not the one doing the providing. Laid alone it is worth
eighteen, which is the clean three of it.

**5.4** A run that holds a joker and no clean three can never be the one
providing, and so is always worth all of itself: 9-10-joker-Q is thirty-nine
wherever it is laid, and the clean run it is counted beside has to come from
somewhere else.

**5.5** Nothing is ever taken off a set, because a set is not a run and 5.3
is a rule about runs: 7-7-joker is worth twenty-one, the joker counting as
the seven it stands in for.

**5.6** The fifty-one is counted over everything laid in one turn and not
over each run on its own. The turn is the move: cards go down one run at a
time, and what they come to is asked when the turn ends. A player who has
laid something they cannot stand behind cannot throw a card and end the turn
on it — they take it back, or they lay enough to make it good.

**5.7** Only once a player has gone down may they add cards to runs and sets
already on the table, and doing both in the same turn is fine.

**5.8** A player has gone down the moment what they have laid this turn is a
showing, and not when the throw makes it final. That is what lets the two
happen in one turn. It can be lost again in the same turn as well: take back
part of a showing and it stops being one, and until it is good again they may
neither add to the table nor end the turn.

**5.9** A card joins a run at either end of it, where it carries the suit on:
the rank below the lowest card or the rank above the highest. The ace does
not turn the corner here either, so nothing goes above the ace of Q-K-A and
nothing below the ace of A-2-3. A joker joins wherever a card could, and
stands for whatever that place asks for.

**5.10** A card joins a set when it is of that rank and of a suit the set has
not got, and only while the set is three. A set has no ends: four of a rank
are the same four whichever way round they lie.

**5.11** A joker lying in a meld can be bought out of it with the card it is
standing in for, and that card alone: in a run its place names one card
exactly, and in a set it names the rank and leaves the suit to whichever the
set has not got. A set gives its joker up only once it is four, because a
joker in a set is paid for by completing it: two sevens and a joker are
bought with both of the sevens that are missing, the first joining the set
beside the joker and the second taking its place. The joker comes into the
hand that paid for it.

**5.12** Buying a joker is only for a player who has gone down, as 5.7 is,
and a joker bought this way cannot be part of the going down that paid for
it. It goes back onto the table before the turn ends under 3.4, like anything
else taken off it.

## 6. Finishing

**6.1** A player goes out by throwing their last card. Everything else they
held is on the table by then, in runs and sets of their own or added to what
was already lying there: fifteen cards in the hand, fourteen laid down, one
thrown. Whoever does it has won, and the hand ends on that throw.

**6.2** So a hand is never emptied onto the table. Three cards left that
happen to be a run are not a win — laying them would leave nothing to throw,
and a turn ends on a throw and on nothing else. Two of the three are no meld,
so the run waits a turn.

**6.3** Buying a joker is the one way onto the table that cannot empty a
hand: a card goes out and the joker comes in.

**6.4** Going down is allowed in the first round. Finishing is not, until
every other seat has had a turn: a hand that ended sooner would be lost by
players who were never given the chance to go down at all. Whoever completes
the round is not one of them — by their turn everybody else has had theirs —
so the last turn of the first round can take the hand.

**6.5** Nobody is left holding a card they are forbidden to throw. While
going out is closed a hand keeps two cards back from the table instead of
one, so it never reaches the last card it would have to throw.

**6.6** Going out **rummy** is going out having laid every card from one's
own hand and taken nothing from the table on the way: no card of theirs
added to a run or set already lying there, and no joker bought out of one.
It is the shape 7.2 demands of whoever takes the finishing card, reached
without it - the last card came off the stock or off the pile like anybody
else's. Players call it that in every language the game is played in.

## 7. The finishing card

**7.1** The card the cut stopped on under 2.2 is what its name says it is. A
player may take it on their turn, in place of the stock and in place of the
pile, and taking it is a promise to end the hand that turn.

**7.2** The promise is a strict one. Everything they put down has to be a run
or a set made out of their own hand: no card of theirs joining what is
already lying on the table, and no joker bought off it. It is the whole hand
at once or it is nothing.

**7.3** So a player who has already gone down may not take the card at all —
they have had their turn on the table.

**7.4** Taking it is a draw like any other in shape, so the hand it joins
goes down to its last card and that card is thrown, and the hand is won under
6.1. A turn that took it and cannot finish ends no other way: it is taken
back, and the card goes back to lying beside the deck. Nothing is lost by
having held it, because the whole table could see it the moment the cut
turned it over.

**7.5** Nobody has to take it, and a hand can be won without it.

## 8. Scoring

**8.1** The winner of a hand takes minus thirty. Everyone else takes the
value of the cards still in their hand — unless they never went down at all,
and then they take a hundred whatever they are holding. A hand nobody ever
showed is not worth counting.

**8.2** Doubling is blanket — it applies to the winner's minus as much as to
everybody else's penalty — and there are two conditions. Each is worth one
doubling however many times it was met, and together they make x4, which is
the ceiling. A series counts both differently, under 8.5 and 8.6.

The first is a redeal every player agreed to under 12.1. A forced one does
not double, however it was answered: 12.9 takes the table's consent rather
than being given it, and a doubling is a reward for something the table
chose.

The second is the hand being taken by somebody who owed the table nothing
for it — going out rummy under 6.6, or taking the finishing card under 7.1,
which asks the same of a player and is no easier for arriving by another
road. Both double, and neither doubles twice.

**8.3** The hands are placed by what they came to, lowest first, so the
winner is always first. Two worth the same take the same place, and the
place after them is the one that would have followed had they differed.
Nothing in a hand breaks a tie: there is no second thing to weigh, and
inventing one would score the game on something it never asked about.

**8.4** In a series some hands count double or four times over before a card
of them is dealt, by where they fall in it:

| hands | x2 | x4 |
|---|---|---|
| 3 | the 3rd | — |
| 4 | the 2nd | the 4th |
| 6 | the 3rd | the 6th |
| 8 | the 2nd and 6th | the 4th and 8th |
| 12 | the 3rd and 9th | the 6th and 12th |

It is blanket as 8.2's doublings are, and it is known from the first deal,
so everybody knows from the start which hands the series will be won and
lost in.

**8.5** In a series 8.2's first condition works differently. Every redeal
the table agreed to under 12.1 is a doubling of its own, however many one
hand had. It falls on the hand it was made in when that hand counts single,
and otherwise on the next hand of the series that still does: a hand already
counting double or four times over, under 8.4 or under this rule, passes it
on. One that finds no single hand left is lost. A forced redeal doubles
nothing here either, for 8.2's reason.

So a series of twelve whose first hand is redealt twelve times counts every
hand at least double: the first redeal doubles the first hand, the next seven
the seven single hands after it, and the last four find none left.

**8.6** 8.2's second condition doubles on top of whatever 8.4 and 8.5 made of
the hand. A hand counting four times over that is gone out rummy counts eight
times over, which is the ceiling a series has in place of 8.2's x4.

## 9. Hands, games and tables

**9.1** A hand is one deal and a game is a sequence of hands.

**9.2** A table is opened for one of three modes and never changes between
them: a single hand, hands until somebody crosses a number of points, and a
fixed number of hands with running results. All three are one game; they
differ only in what ends it.

**9.3** A game that ends does not close the table. Everyone who was in it
is asked whether they want another, and another begins the moment they
have all said yes. The deal moves on under 2.1 as it would between hands,
because the same people are sitting in the same places and whoever dealt
last has dealt. A table that has to fill a chair first deals as a new
table does, since the question 2.1 answers is no longer the same one.

**9.4** A game of the second kind is played until one player is left in it.
Whoever's total reaches the number the table was opened for is out at the
end of the hand that put them there, and the hands go on among the rest
under 2.1, which steps over them as it steps over an empty chair. The last
one in has won. A total falls as well as rises - the winner of a hand takes
a minus under 8.1 - so nobody is out until the scoring of a hand says so,
and reaching the number is enough: it does not have to be reached exactly.

**9.5** They are placed by the order they went out in, last out first and
the winner above all of them. Two who go out in the same hand are placed
between them by what they have, the lower first, and two alike in both
share a place as they do under 8.3. Nothing else is weighed, because
lasting is the whole of what this kind of game asks: somebody who went out
early with less has still gone out earlier.

**9.6** A player who is out may stay and watch the rest of it or give the
chair up, and the chair stays empty until the game ends either way. Nobody
joins a game in progress, and 9.3 is what offers the chair again once there
is no game to join. It is the one chair 10.4 does not hold to the end,
there being nothing left in it to play out.

**9.7** A game of the third kind is played for the number of hands the table
was opened with, and ends at the end of the last of them. Every seat is in
every one, under 10.4. A hand dealt again under chapter 12 is the same hand
under 12.8, and not one more of the series.

**9.8** It is won by the lowest total and placed by totals, as a hand is
under 8.3. Two or more alike at the top have all won it: nothing in a series
breaks a tie, for 8.3's reason, so a shared first place is a shared win.

## 10. Leaving

**10.1** A player who walks away from a game in progress has their hand
played out for them to the end, and the loss is recorded against them.

**10.2** Walking away is not watching the table, and nothing distinguishes
the ways of doing it: closing the page, going to the lobby and losing the
connection are one thing. The seat is still theirs and they may walk back
into it at any time, but 3.6 has been playing their turns while they were
gone and will not have played them well.

**10.3** A seat at a hand that has not been dealt is given up the moment
its player stops watching, because nothing has been played out yet and the
chair is one three other people are waiting on. For the same reason a
player may hold only one such seat.

**10.4** A seat is held until the game ends, and the players a game began
with are the players it ends with. Nobody is let go between hands and
nobody takes an empty chair, because a score carried across hands is a
score that cannot be handed to somebody else. So a player who walks out of
a series after its first hand has 3.6 play the rest of it for them, and
every one of those hands is scored against them under 8.1. They may come
back to it at any point and go on playing.

**10.5** So a player may hold seats at any number of tables, so long as a
game is running at each: they are the games they walked out of. Only one of
them is being watched, and 3.6 is playing the rest.

**10.6** A seat that lets a wait run out is not being watched, whether or
not a page is still open on it. The table decides that for itself, and
whoever is sitting there comes back the way anybody does - by being there
and saying so.

**10.7** A table nobody is watching closes at once. Whatever hand was
running in it was nobody's to finish, and the seats held in it were held
for people who had all gone. A table that 10.6 has doubted all of is not
one of these: everybody there is being asked a question, and closing it
would be answering for them.

**10.8** A seat is held through 9.3's question by answering it, and
whoever does not answer gives it up. That is the other way round from
12.4, and for a reason: silence carries a hand that is already dealt,
because the cards are in somebody's hands and somebody has to play them,
while here nothing has been dealt and an empty chair costs the table
nothing but the wait for somebody to take it.

## 11. What may be seen

**11.1** A player's hand is theirs alone. Nobody else is ever told what is in
it, and nothing that crosses to the table carries a card of it.

**11.2** How many cards each player is holding is public. At a real table
anybody can count them, and it is the one number that says who is close to
going out.

**11.3** Who has gone down is public, their runs and sets being lying there
to be read, and so is everything on the table once it is down.

**11.4** What the player in turn may do next is public: whether they have
taken their card, whether the finishing card is still theirs to take, and who
took the hand when one is taken. The table watches a turn happen.

**11.5** The deck is face down and nothing about it is known - not its order,
and not where the jokers are lying in it. Which pack each card came from is
no secret, a deck of one colour looking only like a printer's mistake.

**11.6** The deal is shown pass by pass: how many cards went where, and never
which.

**11.7** A hand that is over is shown. Every hand still being held when it
ended is laid out for the table, 11.1 holding while there are cards to play
and not past the moment there are none: a score says what somebody's cards
cost them and never what they were, and the table has just paid for them.
The question 9.3 asks is not asked until the table has been given the time
to read it.

## 12. A redeal

**12.1** A player may offer the table a redeal, on their turn, after taking
their card and before putting anything on the table. That window is also what
keeps the offer simple: nothing of anybody's is in flight when it is made.

**12.2** Once in a hand. An offer that is refused is not made again by that
player in that hand, though anybody else may still make theirs. An offer that
is taken deals the hand again, and the right comes back with it.

**12.3** Everybody has to agree. One refusal and nothing happens at all: the
turn goes on from where it was left.

**12.4** A player who does not answer in time has agreed. The question stops
the table until it is answered, so silence is somebody who has walked away
from the screen, and that is their own doing. Who agreed and who refused is
shown to a player only once they have answered themselves, so that no answer
is given knowing another.

**12.5** Every card on the table goes back to the player who put it there,
and that includes a joker however many times it has been bought and laid
again since. What a card is worth and which run it was lying in are the
table's; whose it is stays its own from the moment it was laid.

**12.6** Each player then keeps exactly three of their cards and the rest are
shuffled - the whole deck less three for each player. The one who offered the
redeal chooses their three out of fifteen, having taken their card already;
everybody else chooses out of fourteen.

**12.7** The same player cuts again under 2.2, and the deal that follows gives
twelve to the player after the dealer and eleven to everyone else, so that
every hand is the size it was: fifteen and fourteen, three of them old.

**12.8** The deal does not move on under 2.1. It is the same hand, dealt
again.

**12.9** A player dealt four pairs - the same card twice, four times over,
the same rank and the same suit each time - may force a redeal on the table
and does not wait for their turn to do it. The right lasts until they have
finished their own first turn, and it is theirs whether or not they have
already offered one under 12.1.

**12.10** They say which of two it is: put to the table, or the deal ended
there and then.

**12.11** Put to the table, everybody else chooses between the redeal and
the deal ended. Everybody has to choose the redeal; one choosing to end it
ends it, and silence is a redeal as it is under 12.4. Either way the hand is
dealt again - what is being chosen is only what anybody keeps of it, which
is what makes it worth forcing.

**12.12** A deal ended is one nobody keeps anything from. Every card goes
back, and 2.4 deals fifteen and fourteen afresh rather than the twelve and
eleven of 12.7.

**12.13** A turn caught in flight is taken back first, under 3.6. Nothing of
anybody's is in anybody else's hand by the time 12.5 goes looking for who
owns what.

## Unsettled

Questions, not rules, so they have no numbers of their own. A rule written
here before it is settled is a rule somebody will enforce by mistake.

Nothing.
