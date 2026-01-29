import { API_BASE_URL, API_ENDPOINTS } from '../config/api';

export interface ChatMessage {
  role: 'user' | 'assistant' | 'system';
  content: string;
}

export interface ChatRequest {
  model: string;
  messages: ChatMessage[];
  stream?: boolean;
}

export interface ChatResponse {
  model: string;
  created_at: string;
  message: {
    role: string;
    content: string;
  };
  done: boolean;
}

export class OllamaService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  async chat(messages: ChatMessage[], model: string = 'gpt-oss:latest'): Promise<string> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.ollama.chat}`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          model,
          messages,
          stream: false,
        } as ChatRequest),
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data: ChatResponse = await response.json();
      return data.message.content;
    } catch (error) {
      console.error('Error calling Ollama API:', error);
      throw error;
    }
  }

  async listModels(): Promise<unknown> {
    try {
      const response = await fetch(`${this.baseUrl}${API_ENDPOINTS.ollama.models}`);

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Error listing models:', error);
      throw error;
    }
  }
}

export const ollamaService = new OllamaService();
