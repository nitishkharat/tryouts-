
import React, { useState } from "react";

function ParentComponent() {

  const handleClick = () => {
    alert("Button clicked!");
  };

  return <Button onClick={handleClick} />;
}


type ButtonProps = {
  onClick: () => void;
};

function Button({ onClick }: ButtonProps) {

  return (
    <button onClick={onClick}>
      Click Me
    </button>
  );
}