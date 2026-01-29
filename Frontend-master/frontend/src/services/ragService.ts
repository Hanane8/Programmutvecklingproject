import { API_BASE_URL, API_ENDPOINTS } from '../config/api';

export interface ConversationMessage {
  role: 'user' | 'assistant' | 'system';
  content: string;
}

export interface RagChatRequest {
  message: string;
  conversationHistory?: ConversationMessage[];
  includeSources?: boolean;
  useRag?: boolean;
}

export interface SourceDocument {
  collection: string;
  content: string;
  score: number;
  metadata: Record<string, unknown>;
}

export interface RagChatResponse {
  answer: string;
  sources: SourceDocument[];
  model: string;
  queryTimeMs: number;
}

export class RagService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async chat(
    message: string,
    conversationHistory: ConversationMessage[] = [],
    includeSources: boolean = false
  ): Promise<RagChatResponse> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.rag.chat}`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          message,
          conversationHistory,
          includeSources,
          useRag: true,
        } as RagChatRequest),
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data: RagChatResponse = await response.json();
      return data;
    } catch (error) {
      console.error('Error calling RAG API:', error);
      throw error;
    }
  }

  async checkHealth(): Promise<boolean> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.rag.health}`);
      return response.ok;
    } catch (error) {
      console.error('Error checking RAG health:', error);
      return false;
    }
  }
}

export const ragService = new RagService();
