import type { Config } from "jest";

const config: Config = {
  testEnvironment: "jsdom",

  roots: ["<rootDir>/src", "<rootDir>/test"],

  
  testMatch: [
    "<rootDir>/src/**/*.test.ts?(x)",
    "<rootDir>/src/**/*.spec.ts?(x)",
    "<rootDir>/test/**/*.test.ts?(x)",
    "<rootDir>/test/**/*.spec.ts?(x)",
  ],

  setupFilesAfterEnv: ["<rootDir>/test/jest.setup.ts"],

  transform: {
    "^.+\\.(ts|tsx)$": ["ts-jest", { tsconfig: "<rootDir>/tsconfig.json" }],
  },
};

export default config;
