// API configuration
type ViteEnv = {
  VITE_API_URL?: string;
};

// Avoid using `import.meta` directly (Jest can choke on it). If a runtime shim exists, use it.
const viteEnv: ViteEnv | undefined = (() => {
  const g = globalThis as unknown as { import?: { meta?: { env?: ViteEnv } } };
  return g.import?.meta?.env;
})();

export const API_BASE_URL =
  viteEnv?.VITE_API_URL ??
  (typeof process !== "undefined" ? process.env.VITE_API_URL : undefined) ??
  "http://localhost:5000";

export const API_ENDPOINTS = {
  customers: {
    base: "/api/customers",
    searchAndChunk: "/api/customers/searchAndChunk",
    byId: (id: number) => `/api/customers/${id}`,
  },
  ollama: {
    chat: "/api/ollama/chat",
    models: "/api/ollama/models",
    embed: "/api/ollama/embed",
  },
  rag: {
    chat: "/api/rag/chat",
    models: "/api/rag/models",
    embed: "/api/rag/embed",
    health: "/api/rag/health",
  },
  orders: {
    base: "/api/orders",
    byId: (outorder: number) => `/api/orders/${outorder}`,
    rows: (outorder: number) => `/api/orders/${outorder}/rows`,
  },
  products: {
    base: "/api/products",
    searchAndChunk: "/api/products/searchAndChunk",
    byId: (id: number) => `/api/products/${id}`,
  },
  trends: {
    base: "/api/trend",
  },
   campaigns: {
    base: "/api/campaign",
    byId: (id: number) => `/api/campaign/${id}`,
    create: "/api/campaign",
    update: (id: number) => `/api/campaign/${id}`,
    paged: (pageNumber = 1, pageSize = 10) =>
      `/api/campaign/page?pageNumber=${pageNumber}&pageSize=${pageSize}`,
    amount: (amount = 10) => `/api/campaign/amount?amount=${amount}`,
  },
  predictor: {
    base: "/api/predictions"}
} as const;
