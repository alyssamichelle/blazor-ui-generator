Build a production-quality, responsive fintech dashboard using Telerik UI for Blazor.

This is not a component demo.
This is a cohesive AI-powered product UI with strong visual hierarchy, depth, and interaction.

The result must:

Feel like a modern SaaS product (Stripe / Linear / Vercel level)
Be fully responsive (desktop → tablet → mobile)
Use real Telerik Blazor components where appropriate
Be cleanly structured and scalable, not a one-off mock
🎨 Design System (Critical)
Theme
Dark mode is the default and primary experience
Light mode is optional but must share the same system
Color Strategy
Background: deep navy / near-black (#020617, #0f172a)
Primary accent: emerald #00C896
AI accent: violet / indigo glow
Status:
Success → green
Warning → amber
Risk → red
Visual Style
Glassmorphism:
semi-transparent cards
backdrop blur
Layered depth:
background → surface → elevated cards must be distinct
Subtle glow effects on active/important elements
Borders are soft and low-contrast, not heavy lines
🧱 Layout (Must Follow)
1. Top Navigation Bar
Left: APEX Finance logo + “Powered by Telerik Blazor”
Center: Tabs → Overview · Payments · Compliance · Calendar
Right:
AI search input (✦ Ask APEX anything…)
notification bell
theme toggle
user avatar
2. Main Layout (Desktop)

Three-column layout:

Left: main dashboard content
Right: persistent AI sidebar (required)
Top: KPI strip
3. AI Sidebar (Non-Negotiable)

This is a core feature, not optional.

Include:

Header: ✦ APEX AI
Chat thread (mock but realistic)
AI responses explaining data insights
Action buttons:
Summarize current view
Detect anomalies
Generate report
Context awareness section (Grid, Gantt, KPI)

This sidebar must feel like a living assistant, not a static panel.

📊 Overview Screen (Hero Experience)
KPI Strip
6 cards:
Total Volume
Successful Payments
Failed Transactions
Avg Processing Time
Fraud Alerts
Net Settlement
Each card includes:
large value
delta indicator
sparkline
AI Insight Ribbon
Horizontal scrollable chips
Examples:
“Failed payments up 23% in EU region last 2h”
“Fraud pattern detected: card testing cluster”

Clicking a chip updates AI sidebar context.

🔥 Smart Grid (Hero Component)

Use Telerik Blazor Grid.

Must include:

AI filter bar (“Filter with AI…”)
Quick AI chips:
Failed today
High value > £50k
Fraud flagged

Grid columns:

Transaction ID
Merchant
Amount
Currency
Status (badge)
Payment Rail
Risk Score (progress bar)
Timestamp
AI Flag column
Grid Experience Requirements
Row hover interaction
Sticky header
Styled badges (flagged, success, etc.)
Feels like a command center, not a plain table
📈 Other Screens
Payments
Charts (use Telerik charts):
Stacked bar
Heatmap
Donut
PivotGrid:
Region → Rail
Quarter → Month
Calendar
Telerik Scheduler (week view)
Realistic payment events
Supporting charts (area + bullet)
Compliance
Arc gauge
Line chart
Gantt chart with:
AI-suggested task (✦ badge)
⚙️ Technical Requirements
Use Telerik UI for Blazor components wherever possible
Use clean component separation (not one giant file)
Ensure:
responsive layout (stacking on mobile)
reusable components (cards, grid wrapper, etc.)
Avoid hardcoded layout hacks
✨ Interaction & Polish
Add hover states to all interactive elements
Use subtle transitions (opacity, transform)
Highlight important elements with glow or accent color
Maintain strong spacing and alignment
📦 Data Context
UK fintech
GBP currency
Transaction IDs: TXN-2024-XXXXXX
Risk score color coding:
<40 green
40–70 amber

70 red

🚫 Anti-Patterns (Avoid These)
Flat white dashboard look
Overuse of emerald everywhere
Generic “admin panel” styling
Missing AI sidebar
Static-looking UI with no interaction cues
🎯 Final Goal

The result should feel like:

A real AI-powered fintech product built with Telerik Blazor

Not:

A component showcase or basic CRUD dashboard