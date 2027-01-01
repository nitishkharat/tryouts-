# React and TypeScript Project Topics Covered

## Project Overview

This is a React 19 single-page application built with TypeScript and Vite. It demonstrates basic authentication, routing, state management, event handling, and REST API integration.

## Topics Covered

### 1. React Application Setup

- Created a Vite React project
- Used React 19 and React DOM
- Used StrictMode for development checks
- Mounted the application with `createRoot`
- Split the interface into reusable component files

Main files:

- `src/main.tsx`
- `src/App.tsx`

### 2. Functional Components

- Created function-based React components
- Exported components for use in other modules
- Passed components through JSX
- Organized components by feature:
  - Authentication
  - Catalog
  - Services

Examples:

- `Login`
- `Register`
- `Counter`
- `ProductList`

### 3. JSX and Rendering

- Used JSX to create forms, buttons, headings, lists, and conditional output
- Rendered values inside JSX
- Used JSX fragments
- Used JavaScript expressions inside rendered content

### 4. TypeScript with React

- Used typed React state variables
- Used interfaces for API data
- Used typed form events
- Used typed promise results
- Used TypeScript configuration through `tsconfig.app.json`

Example interface:

```tsx
interface Product {
  name: string;
}
```

### 5. React State Management

- Used `useState` to manage component state
- Maintained controlled form input values
- Updated state through event handlers
- Used state for login status, username, password, count, and product data

Examples:

- Login form status
- Counter increment and decrement
- Registration form fields
- Product list data

### 6. Event Handling

- Handled form submission
- Used `preventDefault()` to stop page refresh
- Handled input `onChange` events
- Handled button `onClick` events
- Read values from controlled inputs

The Counter example demonstrates click handling, while the Login and Register components demonstrate form events.

### 7. Controlled Forms

- Connected input values to React state
- Updated input values through `onChange`
- Used text, password, and email input types
- Used submit buttons inside forms

Covered components:

- `Login.tsx`
- `Register.tsx`

### 8. Conditional Rendering

- Displayed a welcome message only when login is successful
- Used truthy state values to control rendered output

Example concept:

```tsx
{status && <h2>Welcome! Login Successful.</h2>}
```

### 9. React Lists and Keys

- Used `Array.map()` to render product names
- Used a `key` property for React list items

Example:

```tsx
{products.map((product) => (
  <p key={product.name}>{product.name}</p>
))}
```

### 10. React Effects

- Used `useEffect` to run logic after the component mounts
- Used an empty dependency array so product loading runs once
- Loaded REST API data on initial product page rendering

Covered in `src/Components/Catalog/ProductList.tsx`.

### 11. React Router

- Used `BrowserRouter`
- Used `Routes` and `Route`
- Used `Link` for navigation
- Used `Navigate` with `replace` for the default route
- Created routes for login, registration, counter, and products

Defined routes:

- `/login`
- `/register`
- `/counter`
- `/products`

### 12. REST API Integration

- Used the browser `fetch` API
- Sent HTTP POST requests
- Added JSON request headers
- Used `JSON.stringify()` for request bodies
- Checked API response status
- Converted responses with `response.json()`
- Used promises and promise callbacks

Covered in:

- `src/Services/AuthServices.tsx`
- `src/Services/ProductService.tsx`

### 13. Authentication Flow

- Collected username and password
- Prepared login credentials
- Called the authentication API
- Handled successful authentication
- Displayed an alert for incorrect credentials
- Added basic registration form validation
- Called a registration API

Authentication topics demonstrated include forms, state, fetch requests, success responses, and error handling.

### 14. Error and Loading Behavior

- Used `.catch()` to handle authentication errors
- Used the console for errors and success messages
- Used browser alerts for user feedback
- Used a `try`-alternative style based on Promise rejection handling

## 15. Module Organization and Services

- Moved API logic into service classes
- Exported singleton service instances
- Imported services into React components
- Kept authentication and product operations separate

## 16. CSS and Responsive Styling

- Used global CSS in `src/index.css`
- Used component-level CSS in `src/App.css`
- Used CSS variables
- Used responsive media queries
- Used CSS nesting
- Added hover and focus states
- Used dark color scheme preferences

## 17. Development Tools

- Vite for development and production builds
- Vite React plugin
- TypeScript build configuration
- Oxlint for linting
- npm scripts for development, build, lint, and preview

## Important JavaScript and React Patterns Used

- Arrow functions
- Destructuring from state setters
- Template and object literals
- Promise chains
- Array mapping
- Default exports
- Named and type imports
- Component composition
- Controlled components
- Conditional rendering

## Concepts Started but Not Yet Fully Implemented

- Registration currently validates form fields, but the submitted user object is separate from the entered form values
- The registration and login flows need stronger user feedback and loading states
- Product insert, update, and delete methods are placeholders in `ProductService`
- `/list` navigation is currently present in the menu, but no matching route is defined
- Authentication state is local to `Login` and is not stored in a global application context
- Route protection is not implemented
- API loading and failure states can be improved
- Form validation can be expanded beyond basic non-empty checks
- The application does not currently use a state management library

## Project Structure

```text
src/
  Components/
    Auth/
      Login.tsx
      Register.tsx
    Catalog/
      Counter.tsx
      ProductList.tsx
  Services/
    AuthServices.tsx
    ProductService.tsx
  App.tsx
  AppRoutes.tsx
  main.tsx
```
