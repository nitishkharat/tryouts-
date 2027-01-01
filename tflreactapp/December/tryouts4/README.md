# React `useCallback` Demo

This project is a small React application built with Vite. It demonstrates React state, passing a callback to a child component, and memoizing that child with `memo`.

## What the app does

- Shows an **Addition** button that increases and displays the `add` value.
- Shows an **increment** button that increases the `count` state. The current UI does not display `count`.
- Renders a child button labeled **Learning usecallback**. Clicking it calls the `learning` callback and writes a message to the browser console.
- Wraps `Child` in `memo`. The `learning` callback is created with `useCallback` and an empty dependency list, so its reference remains stable between renders. This lets the memoized child skip renders caused only by a parent state update, as long as its props have not changed.

## Source files

| File | Purpose |
| --- | --- |
| `index.html` | HTML entry point. Provides the `root` element and loads `/src/main.jsx`. |
| `src/main.jsx` | Creates the React root, imports the global stylesheet, and renders `App` inside `StrictMode`. |
| `src/App.jsx` | Main screen. Holds `add` and `count` state, creates the `learning` callback with `useCallback`, and passes it to `Child`. |
| `src/Components/Child.jsx` | Child component. Logs a render message, renders a button that invokes the passed `learning` callback, and exports the component wrapped in `memo`. |
| `src/index.css` | Global styles, theme variables, typography, and root layout. |
| `src/App.css` | Additional component-style rules from the Vite template; it is not currently imported by `App.jsx` or `main.jsx`. |
| `vite.config.js` | Configures Vite and enables the React plugin. |
| `package.json` | Lists project dependencies and the available npm scripts. |
| `public/` | Static files served as-is by Vite, including the favicon and icons. |
| `src/assets/` | Image and SVG assets available to source files. |

## Run locally

Install dependencies, then start the development server:

```sh
npm install
npm run dev
```

Other scripts:

```sh
npm run build    # Create a production build in dist/
npm run preview  # Preview the production build locally
npm run lint     # Run Oxlint
```
