// Jest setup (required by jest config)
// Mock browser dialogs so JSDOM doesn't throw "Not implemented: window.alert"
Object.defineProperty(window, "alert", { value: () => {}, writable: true });
Object.defineProperty(window, "confirm", { value: () => true, writable: true });
