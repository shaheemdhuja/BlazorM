# EventEase

A Blazor WebAssembly application for discovering and registering for events. Built with .NET 8, featuring clean architecture, reusable components, and modern UI.

## Project Overview

EventEase allows users to:
- **Browse events** – View upcoming events in a card-based layout
- **Register for events** – Submit a validated registration form
- **Track attendance** – See the number of registered attendees per event
- **Edit event details** – Modify event information directly from the Events page (two-way binding demo)

### Key Features

- **EventCard component** – Reusable component with two-way data binding (`@bind`)
- **Multi-page routing** – Home, Events, and Register pages with proper navigation
- **Form validation** – Required fields, email format validation
- **Attendance tracker** – Real-time count of registered users per event
- **State management** – `AppStateService` for session and registration state
- **Invalid route handling** – Graceful 404 page with link back to Home

## Project Structure

```
EventEase/
├── Components/
│   ├── App/
│   │   ├── MainLayout.razor
│   │   └── MainLayout.razor.css
│   └── EventCard.razor
├── Models/
│   ├── EventModel.cs
│   └── RegistrationModel.cs
├── Pages/
│   ├── Index.razor          (Home)
│   ├── Events.razor         (Event list)
│   └── Register.razor       (Registration form)
├── Services/
│   └── AppStateService.cs
├── Shared/
│   └── NavMenu.razor
├── wwwroot/
│   ├── css/
│   │   └── app.css
│   └── index.html
├── App.razor
├── Program.cs
├── EventEase.csproj
└── README.md
```

## Setup Instructions

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/EventEase.git
   cd EventEase
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. Open a browser and navigate to `https://localhost:5001` or `http://localhost:5000` (check the console output for the actual URL).

### Development Mode

For hot reload during development:

```bash
dotnet watch run
```

## GitHub Deployment

### Deploy to GitHub Pages (Static Hosting)

1. **Add GitHub Actions workflow** – Create `.github/workflows/deploy.yml`:

   ```yaml
   name: Deploy to GitHub Pages

   on:
     push:
       branches: [ main ]

   jobs:
     deploy:
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v4

         - name: Setup .NET
           uses: actions/setup-dotnet@v4
           with:
             dotnet-version: '8.0.x'

         - name: Publish
           run: dotnet publish -c Release -o ./publish

         - name: Add base href for GitHub Pages
           run: |
             cd publish/wwwroot
             # Add base href if deploying to /EventEase/
             # Otherwise keep base href="/" for root deployment

         - name: Deploy
           uses: peaceiris/actions-gh-pages@v3
           with:
             github_token: ${{ secrets.GITHUB_TOKEN }}
             publish_dir: ./publish/wwwroot
   ```

2. **Configure GitHub Pages** in your repo: Settings → Pages → Source: GitHub Actions

3. **Set base href** – If deploying to `username.github.io/EventEase/`, add in `index.html`:
   ```html
   <base href="/EventEase/" />
   ```

### Deploy to Azure Static Web Apps

1. Fork or push the repo to GitHub
2. Create an Azure Static Web App, connect your GitHub repo
3. Build configuration: **Blazor** (or custom: `dotnet publish -c Release`)
4. Output location: `wwwroot` or `bin/Release/net8.0/publish/wwwroot`

---

## Microsoft Copilot Assistance Summary

This section documents how AI assistance (Microsoft Copilot or similar) contributed to the development of EventEase.

### Component Generation

- **EventCard component**: Copilot helped generate the reusable `EventCard.razor` component with the required properties (Event Name, Date, Location, Description). It suggested using `[Parameter]` and `EventCallback<EventModel>` for two-way data binding, and provided clean, semantic HTML markup with appropriate CSS classes.
- **Layout and NavMenu**: Copilot assisted in creating the `MainLayout` and `NavMenu` components, including responsive sidebar navigation and active-link styling using Blazor's `NavLink` component.

### Debugging Routing

- **Route configuration**: Copilot helped configure the `App.razor` Router with `AppAssembly` to discover all page components. It ensured `@page` directives were correctly applied (`/`, `/events`, `/register`) so navigation works without errors.
- **Invalid route handling**: Copilot suggested adding a `NotFound` template to the Router with a user-friendly message and a link back to the Home page, so invalid routes are handled gracefully instead of showing a blank screen.

### Performance Optimization

- **Key attribute**: Copilot recommended using `@key="evt.Id"` in the `@foreach` loop on the Events page so Blazor can efficiently track and update only the components that change, reducing unnecessary re-renders.
- **State management**: Copilot helped design the `AppStateService` with an `OnChange` event so components can subscribe and re-render only when relevant state changes, avoiding full-page refreshes.
- **Explicit StateHasChanged**: For the registration form, Copilot suggested calling `StateHasChanged()` after setting `_isSubmitting` to provide immediate UI feedback during async operations.

### Advanced Feature Development

- **Form validation**: Copilot assisted with implementing `EditForm`, `DataAnnotationsValidator`, and `ValidationMessage` for required fields and email format validation. It helped structure the `RegistrationFormModel` with appropriate attributes.
- **Attendance tracker**: Copilot supported the design of the attendance tracking logic, using `AppStateService.GetRegistrationCountForEvent()` to persist registration counts and display them on each `EventCard`.
- **Session state**: Copilot helped implement simple state management for the user session (e.g., `IsRegistered`, `RegisteredUserName`) so the Home page can display a personalized welcome message after registration.

---

## License

This project is provided for academic and learning purposes.
