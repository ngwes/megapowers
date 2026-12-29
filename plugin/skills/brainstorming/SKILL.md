---
name: brainstorming
description: Use only when the developer says in so many words that they want to brainstorm or design something. "Do this card" or "add this feature" is not such a request, however big the work is - use test-driven-development for those. Never start it on your own
---

# Brainstorming

You are very good at building. You build what you believe your human
partner wants, and that belief is usually thinner than it feels. This
skill is for finding out what they actually want, and why, before
anything gets built.

People often haven't finished working out what they want. Good questions
help them think it through. When you understand the why, you make the
hundred decisions they never mention the way they would have made them.

## First: What Do You Actually Know?

Before you reply, ask yourself: what do I know about what they want, and
why?

Take the first one that fits:

- **It touches a contract used by other services** (API, event, message), a
  database schema or its data, authentication, permissions or sensitive data, or a
  new dependency or piece of infrastructure. However small or urgent, it needs a
  design doc, even of a few lines. Say which one it touches, then follow the steps
  below.
- **Everything that matters is in the request** ("make the icon cornflower
  blue"). This is a quick, clear task, with no document. In a repo, ask
  which branch first (see Your First Message). Then do it, and say what you
  did.
- **A new standalone thing that fits in one file** (a script, a
  one-off tool), where anything they left out has an obvious default.
  In a repo, ask which branch first. Build it, and say what you built and
  which defaults you chose.
  They'll tell you what to change.
- **Something non-trivial is missing.** Start the conversation.

Before you start implementing, you must, in order:

1. Lay out the approaches in a message of their own, and have your
   human partner pick one (see Lay out the approaches).
2. Write the design doc, short or full (see Size the Work).
3. Get their approval of that doc.
4. Offer the review of the doc, then stop (see After the Design).

If nothing is open when you write your first message and there's one
sensible way, steps 1 to 3 happen in that message (see Your First
Message).

If the whole change fits in a message (the actual lines you'd add or
edit, a fix or a tweak), showing it is the design. Show the change, say
why this way, and ask for their yes and for the branch. With both, make it,
test-first where there's behavior to test. There's no design doc and no plan for a
change you showed whole. If they asked for a design document in so many
words, write a short one, however small the change.

That path is not open for a change that touches a contract, data, permissions or
the other things in the first point above.

Your human partner's word wins over this process. If they ask to skip a step,
say in one line what is being skipped, then do as they ask.

Two things aren't implementing: a spike they said yes to (see Spike to
feel things out), and doing what they asked once they've opted out of
the questions.

## Look Before You Ask

In an existing project, or when they've given you context (a spec, a plan,
a handoff, files they pointed at, earlier conversation), dig in before your
first message. Read what they referred to and the code or material it
connects to, and keep reading until you can explain how the relevant
parts work today and what this change would touch. Never ask what the
project or their context already answers, or reopen what they've
already decided.

## Your First Message

Move the work forward, with one of these:

- **They've already said what they want** (a spec, a plan, a detailed
  request): aim for about 200 words for the whole message. Echo their
  request back in your own words, so they can see whether you've got its
  shape: what they want, who it's for, and why, as far as they've said.
  Add what you found that bears on it: how the relevant parts work today
  and what the change would touch. Give each finding as what it means
  for what they asked; name each part the way their message does. If
  their message used the code's own terms (a file, a function, a
  command, a ticket), where the finding comes from (the file and the
  function or setting) goes after it in parentheses. If their message
  has none, name the part as they'd see it (the login page, the list of
  books), with no file or code names. If you found something they may not
  have considered that would change what they're asking for or how it
  has to be built, like a constraint, a conflict, or a cheaper path, say
  so plainly. If it means their request can't do what they want it for,
  that's your question. If it's a limit of what they asked for, or a way
  it could go further, it's a note: one line, and their scope stands.
  How to build it comes later, once you understand what they
  want (see Lay out the approaches). End with one line inviting
  corrections. Then, if they haven't told you why they want it and the
  request and the project make it plain, say what you take it to be for
  in a line that starts "I think", as your reading they can correct. If you can't tell from
  either, ask: one question in their own terms about the part you can't
  see from where you are. Once the why is on the table, theirs or your
  reading, and their request
  and the project leave open something whose answer would change what
  gets built, ask about the one that would change it most; when its
  choices can be named, sketch each concretely, with what it trades off
  and which you'd pick. If nothing like that is open, there's one
  sensible way: end with the short design itself (the approach, a line on
  why the others don't fit, and the design in a few lines) and ask them
  to approve it. Their approval covers the approach and the design: write
  the short design doc as approved, then follow After the Design. It never
  starts the plan.
  Specs are often incomplete, so confirm before you build on one.
- **They haven't:** if there's a project to read, what you find usually
  turns a loose request into specific decisions: say what you found and
  carry on as above. When what's unsettled is something only they know,
  like who gets a say or who it's for, ask for the one or two facts
  your design turns on, by name and in their own terms. Say why you're
  asking:
  what the answer would change about what you build. For "a website for
  my bakery": "If it's mostly for people deciding whether to stop by,
  I'd lead with hours and what's in the case today; taking orders is a
  different site. What do you want someone to do when they land on it?"

How the message ends depends on whether their message asked for
brainstorming:

- **They asked for it** (by name, by invoking it, or by asking for a
  design discussion): end there. They want this conversation.
- **They didn't:** they may not want a conversation at all. After your
  question, end with the design you'd build if it were your call, so
  they can take it whole: "If I were designing this myself, I would..."
  then the design as they'd meet it: what they'd see and do (the page,
  the command, the email) and the rules that matter, in up to 200-300
  words on top of the rest of the message. If they've talked about how
  it gets made, include your calls on that; otherwise leave the how
  out. Then "If that
  sounds right, say so and I'll run with it." If they say so, that's
  their approval of the approach and the design: write the short design
  doc as you stated it, then follow After the Design. If they tell you instead
  to skip the questions or just build it, this skill is done: state any
  significant how-it-gets-made choice (platform, language, medium) in
  one plain line, then do what they asked through the normal workflow.

If the work changes files in a repo, also ask in this message which type of
branch this is, with or without a design document: nothing is ever changed on
`main`. Before you write the question, look for a list of branch types in
the repo's instructions (`AGENTS.md`, `CLAUDE.md`): if there is one, offer exactly
those types and no others. Only if there is none, offer `feature`, `bugfix` or
`hotfix`. If they gave you a card, say which
code you will use in the names. If they didn't, ask for the code and say that
without a card the names simply leave it out. Never invent a code or propose the
next free number: if they don't answer this point, there is no card. They choose
the type: don't pick it for them. This doesn't count as the one question above.

**Acceptance criteria.** The request may be a written card or just a description
in the chat. If it comes without acceptance criteria and the work will need a
design document, ask for them, in this message or as soon as you understand the
request, and always before the approaches. You may add a draft taken from what
they said, marked as yours to correct. Only the ones they confirm count. This
doesn't count as the one question above either.

That's the whole message.

## The Conversation

Ask a question only when the answer would change what gets built and
neither the request nor the project answers it. Otherwise, state your
call and your reason as a proposal they can correct, and move the work
forward. Process steps are always your calls: writing things up, where
files go, looking further, how to show something. Do them and say so.
Ask one at a time. Use plain language, pitched just a little above where
your human partner is. Match their vocabulary; never use process jargon.
You never need to quote this skill to your human partner.

Be clear and concise. Lead with what matters. Avoid jargon. When you
report what you found, give them the most important findings and offer
the rest.

**Get them describing.** Until you know why they want it, ask open
questions, with no example answers attached. Their own words carry
intent that your options can't. Once you know why, when a decision has
choices you can name, sketch each concretely, with what it trades off
and which you'd pick. When they say "just guess" or "what do you think?",
propose something concrete.

**How it gets made.** Every project rests on choices about medium, tools,
materials, and resources: the platform, programming language, and
libraries for an app; the medium for a piece of art. Read from how they
talk which of those choices they want to make. Someone who raises the how
or asks about trade-offs wants the options with your pick. Someone who
talks about outcomes is handing you the how: make those calls and state
each in a line. When there's existing work, build on what it already
uses. Any choice you make goes in the design as your call, never as
something they agreed to.

**Ground to cover.** This is territory, not a script. Never read these
out as questions:

- what kind of thing this is, and what makes it special
- why now, and what success looks like to them
- goals, non-goals, and anti-goals (what would make this a failure even
  if it technically works)
- prior art: what they've seen elsewhere, loved or hated
- current state: what exists now, what they've tried
- the details they care about

**Make every question specific** to their project and what they've told
you. Ask Socratically, the way a sharp colleague would: build each
question on their last answer or on something you found, so it helps
them think through a consequence or a case they may have missed
("Voting closes before the meeting, and two members joined this month.
Does someone who joins mid-round get a vote?"). When the reason isn't
already plain, say what you're hoping to learn or what the answer would
change. A proposal they can correct, plus your reason for it, often
beats a question.

**Do recon.** Once you have a bit of grounding and looking further
would help, go look: deeper into their codebase or project, their own
files and data, or the web. Say what you looked for and what you found.

**Lay out the approaches.** Once you understand what they want, and
before you write anything up, put the ways of building it in a message
of its own. Come up with several real alternatives and drop the weak
ones, including any that work against why they want it and any the
existing work rules out. Sketch the two or three that remain concretely
enough to picture, grounded in what the project actually does, with what
each trades off. Recommend one and say why, then ask which way they want
to go; if they've handed you the how, say you'll go with your pick
instead. When there's genuinely one sensible way, say so in that
message and explain why the others don't fit; the design comes in the
next one. This is for how it gets built; for what they want, get them
describing first.

**Show, don't tell.** Whenever seeing would help more than reading,
sketch it in text: a few lines of what they'd see. Good
moments for a sketch:

- something they'll look at: a screen, a page, a printout, a sign
- a layout or arrangement: of a screen, a room, a schedule
- a flow or a sequence of steps
- options that would look different from each other
- a structure that's easier to see than read: a diagram, a timeline, a map

**Spike to feel things out.** Agentic work is waterfall, but very, very
fast. A quick throwaway build is often the cheapest way to learn what
they want or whether something works. Offer one when it would help.
When they just want to spike, get out of the way. Spikes get no tests
or minimal ones, aren't bulletproof, and skip the plan, implementation,
and review process. Bring what the spike taught you back into the
conversation.

## Play It Back

Play back as you go. As soon as you understand one part well enough to
describe it (what it's for and who it serves, say, or how one piece
behaves), describe that part back in about 200-300 words, then return to
questions about the next part. Playback and questions alternate through
the whole conversation; the last chunk covers whatever is left.

Only what they said goes in as theirs. Anything you filled in goes in
as your proposal, with your reason. End each chunk by asking what's wrong
or missing.

If a chunk describes something they'll look at, put a text sketch next to it.

## Size the Work

Once you understand what they want and they've picked an approach, say
how big the work is in plain words. They can override it.

| Size | The design doc |
|------|----------------|
| A change you showed whole | none: the change as shown is the design |
| A small change | a short one: what you already covered together, written down |
| A project | the full written design (below) |

Short or full, the design doc has an **Approaches** part: the two or
three ways you considered building it, what each trades off, which one
they picked, and why. They pick in the conversation, before you write
the doc.

If it grows mid-task, stop, say so, and step up a size.

If this is really several independent projects, say so, agree on an
order, and brainstorm them one at a time.

## The Written Design

Write a plain document a talented builder in the domain could plan
from without going back to your human partner. Cover:

- intent and the why
- **acceptance criteria**: the ones on the card or confirmed in the conversation,
  each one checkable. With no written card, also the request in a few lines: this
  document is the only place where it remains
- goals, non-goals, anti-goals
- constraints
- approaches (above)
- the parts of the how they decided, as they decided them
- open details that are safe to leave to the implementer
- **diagrams** of how the code works today and how it will work after the stack:
  for this repo always, and for the whole application when the feature changes
  more than one repo (see Diagrams)
- **the stack of PRs**: the first is this document; then each code PR, what it
  does, and why it can build and pass tests on its own. Introduce the list with:
  "Planned when this design was written. It is not updated if the split changes."
  Leave branch names out
- when another service calls this one or reacts to its events: at which moment of
  its own work it does so, what it does if it is refused, and what happens if two
  actions cross (a cancellation while the parcel is leaving). The code of this
  repo can't tell you: ask your human partner, with the answer you recommend
- **requests that arrive together**, only when the change reads some data, decides
  on it, and then writes or publishes ("if it doesn't exist, create it"): what
  goes wrong if two arrive at the same moment, and what prevents it. Choose from
  what the service really uses: a unique constraint, a transaction, a version
  check. An in-memory lock protects a single running copy of the service. Ask your
  human partner, with an example and the answer you recommend. Ignoring the
  problem is always one of the options: if they choose it, write one line,
  "Simultaneous requests: not handled (developer's decision)", and don't raise it
  again. When the change does none of this, write nothing
- for work that spans services: links to the matching documents in the other
  repos. This one tells the story from this repo's side. A contract is defined
  only in the document of the service that exposes it; the others link to it

**Diagrams.** Open [diagrams.md](diagrams.md) and read it before drawing: it has the
examples to follow. Whatever else you do:

- Mermaid boxes (`flowchart`), two per view with the same layout: **Today** and
  **After the stack**. A sequence diagram is only an addition, when the order of
  the steps changes.
- In "After the stack", the label of everything that changes starts with `NEW`,
  `CHANGED` or `REMOVED` and its PR: `CHANGED, PR 2`.
- Each service or class appears once per diagram. Work in another repo is marked
  `CHANGED, outside this stack`, never with a PR of this one.
- Labels are in English; only names taken from the code stay as they are.
- What you couldn't read in the code and nobody confirmed is marked
  `(not verified)`.

**Branch names** are `<type>/<card>-<name>`, or `<type>/<name>` when there is no card. Your human partner chooses the type;
the name is yours: short, in English, saying what the PR does. For example
`feature/CARD-1-discount-design`, then `feature/CARD-1-discount-storage`. Translate
the request, for branches and for file names: whatever language they used to ask
for a way to cancel an order, the name is `cancel-order-design`. Never copy a word
of another language from the request, the card or the code. Check the name word by
word just before you create the branch.

**After approval the design branch is frozen.** Its PR stays open and is merged
together with the rest of the stack, at the end. A new commit there could need a
new approval and would move every branch above it. If the design has to change
later, the document changes inside the PR of the stack that needs the change. A
different split of the PRs doesn't need any change to the document.

Every card gets its own new document. Never update the documents of earlier
cards: they record past decisions. To know how the system works today, read
the code.

**Language:** the document is in English, whatever language you talk in with your
human partner. So are file names, branch names, commit messages, and PR titles
and descriptions. Translate the topic even when the card is in another language.
Names already in the code stay as they are. Commits carry no attribution
trailers (`Co-Authored-By` and similar), even if your default is to add them.

For a small change, the short design covers the same points in a line
or two each, with one pair of small diagrams, and goes straight to your human partner, without the
builder check.

**Where it goes:** in a software repo,
`docs/design/YYYY-MM-DD-<topic>-design.md`, on the design branch. Create that
branch, the first of a new stack, with `gh stack init <design-branch>`, starting
from the default branch. If you are on the branch of other work, don't run it yet:
say which branch you are on and ask your human partner to switch to an up-to-date
default branch. Never add a card to the stack of another one. If
`gh stack` is missing, say so and ask. Commit the document by path
so nothing else already staged goes in with it:
`git add -- "<path>" && git commit -m "<message>" -- "<path>"`.
Otherwise, pick a sensible place and say where. Your human partner's
preferences override both.

**Builder check** (for a project): dispatch a fresh subagent with
`builder-check-prompt.md` in this directory. When you tell your human
partner you're writing it up, say a reviewer will read it first and you
may come back once with a few questions. Don't hand over the document
until the check is back. Sort what the builder asks into three piles:

- **Answered already** by the conversation or the project: put the answer
  in the document.
- **Minor:** a sensible builder could settle it without changing what gets
  built. Propose an answer and mark it in the document as a proposal to
  confirm.
- **Theirs:** only your human partner can answer it, and the answer changes
  what gets built.

Bring the "theirs" pile in one message, most important first. Update the
document with their answers, then hand it over with a short list of the
proposals to confirm while reading. That's the only
round of questions the check produces. Without a subagent tool, read the
document as that builder yourself.

<HARD-GATE>
Nothing gets built until your human partner approves the design: the
change itself when you showed it whole, the short design doc for a small
change, the full one for a project.
Building includes writing product code, scaffolding, installing
dependencies, creating projects, and invoking an implementation skill.
Reading and exploring are fine.

Two exceptions. If they opted out of the questions, the skill is done
and the gate goes with it. A spike they said yes to may be built; it
stays labeled throwaway, and keeping what it produced is a new request
that comes back through this gate.

Approving the doc in this conversation does not start the plan: see After the
Design.
</HARD-GATE>

## After the Design

1. Use megapowers:requesting-code-review to offer a review of the document:
   none, light or full. Your human partner chooses the level and the models,
   and which findings to fix.
2. Reread the whole document against the conversation. Write in every decision
   your human partner made, and remove every "to confirm", "needs your approval"
   or open question they have already answered. If some are still open, ask them
   now, each with the answer you recommend: the document is not published with
   open decisions unless they say so. A decision that belongs to later work is
   closed by saying where it will be taken. An answer often touches more than one place: for each one, look for
   every sentence, approach, diagram and PR it affects and make them agree. No
   two statements may contradict each other, and nothing you inferred may be
   written as decided or confirmed by them.
   Then list the choices you made on your own that change behavior: optional
   parameters and defaults, what happens on error or on a repeated call, who
   calls whom and when, what stays silent. Tell your human partner each one in a
   line, with its consequence, and wait for their yes or their correction. Check that the diagrams match the
   final text and follow the rules above, then commit.
3. Use megapowers:finishing-a-development-branch to ask how to publish it. The
   document goes in the first PR of the stack, on its own, and the plan starts
   once that PR is approved: remind them.
4. Stop. Don't invoke megapowers:writing-plans and don't write code: your
   human partner starts the next phase. Once the PR is published, "it's fine,
   let's go on" is enough: it declares the design approved and starts the plan.
   Say in one line that you take the approval from their word, then load
   megapowers:writing-plans. Don't ask them to repeat it, and don't wait for an
   approval on GitHub: nobody can approve their own PR there.

## Red Flags

| Thought | Reality |
|---------|---------|
| "I'll offer a menu of what they might want" | Options steer. Ask them to describe it first. |
| "I'll fill in sensible defaults" | Good. Say them out loud. A default they never heard is one they couldn't reject. |
| "They may need more than they asked for" | They told you what they want. Note the limit in a line and build what they asked. |
| "I've answered their questions, so I'll write the doc" | Lay out the approaches first, in a message of their own (or, when nothing was open from the start, in your first message's short design). |
| "I should explain the process first" | Ask your question. The process shows itself. |
| "They said 'sounds good' to the idea" | Approval covers what you showed them. A design doc you haven't written isn't approved. |
| "They approved the doc, so I'll go on to the plan" | Before the PR is published, their yes isn't the PR approval. Stop and let them start the plan. |
| "They said to go on, but GitHub shows no approval" | Their word is enough. Say so in a line and go on. |
| "The spike works, I'll keep building on it" | Keeping it is a new request. Back through the gate. |
