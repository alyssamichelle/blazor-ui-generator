# Finance Dashboard Builder — Application Prompt

#telerik_ui_generator Build a modern internal finance application focused on helping business users monitor performance, analyze trends, and manage financial data through a customizable dashboard experience.

---

## Goal

Create a polished, multi-page finance application that allows users to view and configure dashboards composed of reusable data widgets such as KPIs, charts, and tables. The application should feel like a cohesive product used by finance teams, analysts, and decision-makers.

---

## Core Experience

Users should be able to:

- View a default finance dashboard with key performance indicators  
- Customize their dashboard by adding, removing, and arranging widgets  
- Interact with data through filtering, sorting, and time range controls  
- Navigate between related areas such as reports, budgets, transactions, and settings  

---

## Application Structure

Include the following primary areas:

### Dashboard  
A configurable workspace with summary metrics, visualizations, and data-driven widgets  

### Reports  
Structured financial views with filters, summaries, and tabular data  

### Budgets  
Budget tracking with comparisons between planned and actual values  

### Transactions  
A detailed data view with search, filtering, and categorization  

### Settings  
User preferences such as display options, defaults, and configuration choices  

---

## Dashboard Capabilities

- Widget-based layout system with:
  - Add / remove widgets  
  - Reorder or reposition widgets  
  - Basic configuration (title, time range, display format)  

- Include a variety of financial widgets:
  - Revenue, expenses, profit  
  - Budget vs actual  
  - Cash flow  
  - Forecast trends  
  - Transaction summaries  

- Persist layout and preferences locally  

---

## Data & Behavior

- Use realistic mock financial data:
  - Monthly and quarterly trends  
  - Multiple departments or business units  
  - Natural variation (growth, dips, anomalies)  

- Include meaningful states:
  - Positive vs negative trends  
  - Threshold indicators  
  - Empty states and loading placeholders  

---

## Design & Interaction Expectations

- Use clear visual hierarchy and spacing to support data readability  
- Emphasize clarity in numeric formatting (currency, percentages, trends)  
- Provide responsive layouts suitable for desktop and tablet  
- Include interactive elements such as:
  - Filters  
  - Date range selection  
  - Expandable or detailed views  
- Ensure the interface feels cohesive, responsive, and thoughtfully structured  

---

## Architecture Guidance

- Organize the application using reusable components  
- Separate data models, UI components, and mock services  
- Structure the project so that mock data can be replaced with real APIs later  
- Favor maintainability and clarity over unnecessary complexity  

---

## Implementation Notes

- No backend required — use mock services and local persistence  
- Authentication is optional and can be stubbed if needed  
- Make sensible decisions where details are unspecified  

---

## Nice-to-Have Enhancements

- Multiple dashboard presets (e.g., Executive, Operational, Financial)  
- Export or import dashboard configurations  
- Subtle UI polish such as hover states or transitions  
- Seeded data suitable for demonstrations  