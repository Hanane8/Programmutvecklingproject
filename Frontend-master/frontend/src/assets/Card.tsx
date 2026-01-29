// src/assets/Card.tsx
import React from "react";

type CardProps = {
  children: React.ReactNode;
  onClick?: (e: React.MouseEvent<HTMLDivElement>) => void;
};

const Card: React.FC<CardProps> = ({ children, onClick }) => {
  const hasClick = Boolean(onClick);

  return (
    <div
      className={`
        bg-white p-4 rounded-xl shadow-md flex items-center justify-center transition
        ${hasClick ? "cursor-pointer hover:shadow-xl" : "cursor-default"}
      `}
      onClick={onClick}
    >
      {children}
    </div>
  );
};

export default Card;