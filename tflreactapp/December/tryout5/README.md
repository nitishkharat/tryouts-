# React `useContext` Hook

`useContext` is a React Hook used to read and share data between components without passing the data through every intermediate component as props. This is commonly called avoiding prop drilling.

## Why Use `useContext`?

Use Context when many components need the same data, such as:

- Logged-in user information
- Theme (light or dark)
- Language or locale
- Application settings
- Authentication state
- Shopping-cart data

It is usually better to use props for small, component-specific data. State management libraries or data-fetching tools may be better for complex, frequently changing application state.

## Three Steps

### 1. Create a Context

Create a context with `createContext`:

```jsx
import { createContext } from "react";

export const UserContext = createContext("");
export const GenderContext = createContext("");
```

The argument passed to `createContext` is the default value. React uses it only when a component calls `useContext` without being inside the matching Provider.

### 2. Provide the Value

Wrap the components that need the value with a `Provider`:

```jsx
import { UserContext, GenderContext } from "./contexts";
import ChildA from "./Components/ChildA";

function App() {
  const name = "Nitish";
  const gender = "male";

  return (
    <UserContext.Provider value={name}>
      <GenderContext.Provider value={gender}>
        <ChildA />
      </GenderContext.Provider>
    </UserContext.Provider>
  );
}

export default App;
```

The Provider's `value` is the data available to all descendant components.

### 3. Consume the Value

Use `useContext` inside a component that needs the value:

```tsx
import { useContext } from "react";
import { StudentContext } from "../StudentContext";

function ChildC() {
  const student = useContext(StudentContext);

  return (
    <h1>
      Hello, my name is {student.name} and my gender is {student.gender}
    </h1>
  );
}

export default ChildC;
```

## How This Project Uses Context

The current example has this component structure:

```text
App
└── ChildA
    └── ChildB
        └── ChildC
```

`App` creates two contexts and supplies `name` and `gender`. `ChildC` reads both values directly; `ChildA` and `ChildB` do not need to pass them as props.

Without Context, `App` would need to pass the values through `ChildA` and `ChildB`:

```jsx
<ChildA name={name} gender={gender} />
```

That becomes difficult to maintain as the component tree grows.

## Basic Syntax

```jsx
const MyContext = createContext(defaultValue);

<MyContext.Provider value={sharedValue}>
  <ChildComponent />
</MyContext.Provider>

const value = useContext(MyContext);
```

## Updating a Context Value

The Provider normally receives state as its value:

```jsx
import { createContext, useState } from "react";

export const ThemeContext = createContext("light");

function App() {
  const [theme, setTheme] = useState("light");

  return (
    <ThemeContext.Provider value={{ theme, setTheme }}>
      <Main />
    </ThemeContext.Provider>
  );
}
```

```jsx
import { useContext } from "react";
import { ThemeContext } from "./ThemeContext";

function ThemeButton() {
  const { theme, setTheme } = useContext(ThemeContext);

  return (
    <button onClick={() => setTheme(theme === "light" ? "dark" : "light")}>
      Toggle theme
    </button>
  );
}
```

When the Provider's state changes, components consuming that Context render again with the latest value.

## Important Rules

- Call `useContext` at the top level of a function component or custom Hook.
- Do not call `useContext` inside conditions or loops.
- Every consuming component must be inside the matching Provider.
- The Provider name is `Provider`, not `proider`.
- Each context has one Provider value. Multiple values can be grouped in an object or separated into multiple contexts.
- Importing Context values from `App.jsx` works for this example but larger projects should place contexts in a separate file.

## Context vs Props

| Props | Context |
| --- | --- |
| Explicit and easy to follow for nearby components | Useful for deeply shared or global data |
| Requires passing values through intermediate components | Automatically available to descendants |
| Good for parent-to-child component configuration | Good for theme, authentication, locale, and app settings |
| Better for frequently changing local UI state | Consider a state library for complex application state |