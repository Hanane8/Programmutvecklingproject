import { useState, useRef, useEffect } from "react";
import type { KeyboardEvent, ChangeEvent } from "react";
import { Link } from "react-router-dom";
import ReactMarkdown from "react-markdown";
import chatIcon from "./assets/ViskannaLogo.png";
import { ragService, type ConversationMessage } from "./services/ragService";
import { TrendService } from "./services/TrendService";


type Message = {
  type: "sent" | "received";
  text: string;
};
const trendService = new TrendService();

export default function ViskAnna() {
  const [open, setOpen] = useState<boolean>(false);
  const [isClosing, setIsClosing] = useState<boolean>(false);
  const [messages, setMessages] = useState<Message[]>([
    {
      type: "received",
      text: "Hello! I'm ViskAnna, your AI assistant. How can I help you today?"
    }
  ]);
  const [input, setInput] = useState<string>("");
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const trendDataFetched = useRef<boolean>(false);

  const messagesEndRef = useRef<HTMLDivElement | null>(null);

  // Animation styles
  useEffect(() => {
    const style = document.createElement('style');
    style.textContent = `
      @keyframes slideUp {
        from {
          opacity: 0;
          transform: translateY(20px) scale(0.1);
          transform-origin: bottom right;
        }
        to {
          opacity: 1;
          transform: translateY(0) scale(1);
          transform-origin: bottom right;
        }
      }
      @keyframes slideDown {
        from {
          opacity: 1;
          transform: translateY(0) scale(1);
          transform-origin: bottom right;
        }
        to {
          opacity: 0;
          transform: translateY(20px) scale(0.1);
          transform-origin: bottom right;
        }
      }
    `;
    document.head.appendChild(style);
    
    return () => {
      try {
        document.head.removeChild(style);
      } catch {
        // Style already removed, ignore
      }
    };
  }, []);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages]);

  // Custom markdown renderer for messages with proper link handling
  const renderMessageText = (text: string) => {
    return (
      <ReactMarkdown
        components={{
          // Custom link renderer to use React Router Link for internal routes
          a: ({ href, children, ...props }) => {
            // Check if it's an internal link (starts with /)
            if (href && href.startsWith('/')) {
              return (
                <Link to={href} className="underline font-semibold text-blue-600 hover:text-blue-800">
                  {children}
                </Link>
              );
            }
            // External links open in new tab
            return (
              <a href={href} target="_blank" rel="noopener noreferrer" className="underline font-semibold text-blue-600 hover:text-blue-800" {...props}>
                {children}
              </a>
            );
          },
          // Style strong/bold text
          strong: ({ children, ...props }) => (
            <strong className="font-bold text-black" {...props}>{children}</strong>
          ),
          // Style lists
          ul: ({ children, ...props }) => (
            <ul className="list-disc list-inside my-1 space-y-1" {...props}>{children}</ul>
          ),
          ol: ({ children, ...props }) => (
            <ol className="list-decimal list-inside my-1 space-y-1" {...props}>{children}</ol>
          ),
          li: ({ children, ...props }) => (
            <li className="ml-2" {...props}>{children}</li>
          ),
          // Style paragraphs
          p: ({ children, ...props }) => (
            <p className="my-1" {...props}>{children}</p>
          ),
          // Style code
          code: ({ children, ...props }) => (
            <code className="bg-gray-200 px-1 rounded text-sm" {...props}>{children}</code>
          ),
        }}
      >
        {text}
      </ReactMarkdown>
    );
  };

  const handleClose = () => {
    setIsClosing(true);
    setTimeout(() => {
      setOpen(false);
      setIsClosing(false);
    }, 190); // MUST match animation duration or it glitches weirldy, put it on a little (5-10) less
  };

  const sendMessage = async (messageText: string) => {
    if (messageText.trim() === "" || isLoading) return;

    // Add user message
    const userMessage: Message = { type: "sent", text: messageText };
    setMessages((prev) => [...prev, userMessage]);
    setInput("");
    setIsLoading(true);
    const textarea = document.querySelector('textarea');
    if (textarea) {textarea.style.height = "auto";}
    //Checks if trends or campaigns are mentioned
    try {
      const messageLower = messageText.toLowerCase();
      const hasTrendKeyword = messageLower.includes('kampanj') || 
                              messageLower.includes('campaign') || 
                              messageLower.includes('trend');
      // Prepare message to send to RAG 
      let messageToSend = messageText;
      // If trend keyword found, fetch trend data and append to message, invisible for user
      if (hasTrendKeyword && !trendDataFetched.current) {
        const trendData = await trendService.getRelated();
        messageToSend = `${messageText}\n\n[Background Context, dont say that I sent this unless explicitly asked "whats trending right now in makeup- ${trendData}]`;
        trendDataFetched.current = true;
      }
      // Convert messages to ConversationMessage format for RAG API
      const chatHistory: ConversationMessage[] = messages
        .map(msg => ({
          role: msg.type === "sent" ? "user" : "assistant",
          content: msg.text
        }));

      // Call RAG API with conversation history
      const response = await ragService.chat(messageToSend, chatHistory, false);

      // Add AI response
      setMessages((prev) => [...prev, { type: "received", text: response.answer }]);
    } catch (error) {
      console.error("Error getting response from RAG:", error);
      setMessages((prev) => [
        ...prev,
        {
          type: "received",
          text: "Sorry, I encountered an error. Please try again."
        }
      ]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleKeyDown = (e: KeyboardEvent<HTMLTextAreaElement>) => {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      sendMessage(input);
    }
  };

  const handleChange = (e: ChangeEvent<HTMLTextAreaElement>) => {
    setInput(e.target.value);
    e.target.style.height = "auto";
    e.target.style.height = e.target.scrollHeight + "px";
  };

  return (
    <div className="fixed bottom-6 right-6 flex flex-col items-end bg-transparent">
      {/* Chat Window */}
      {open && (
        <div className={`shadow-2xl mb-4 w-[20rem] md:w-[25rem] lg:w-[30rem] h-[20rem] md:h-[28rem] lg:h-[35rem] bg-stone-800 overflow-hidden rounded-2xl relative flex flex-col ${
          isClosing ? 'animate-[slideDown_0.2s_ease-in]' : 'animate-[slideUp_0.2s_ease-out]'
        }`}>
          {/* Close button */}
          <div className="flex items-center">
            <button
              onClick={handleClose}
              className="absolute top-2 right-2 px-1 m-2 text-2xl text-white hover:text-gray-400"
            >
              –
            </button>
            <a
              className="w-12 h-12 ml-3 mt-2 cursor-pointer select-none inline-block"
              style={{
                backgroundImage: `url(${chatIcon})`,
                backgroundSize: "80%",
                backgroundRepeat: "no-repeat",
              }}
            />
            <h2 className="text-lg font-semibold text-white py-4">ViskAnna</h2>
          </div>
          {/* Wrapper for chat log */}
          <div className="flex-1 flex flex-col bg-stone-100 overflow-hidden">
            {/* Chat log */}
            <div className="flex-1 overflow-y-auto w-full space-y-2 flex flex-col ">
              {messages.map((msg, index) => (
                <div
                  key={index}
                  className={`rounded-md p-2 m-2 inline-block break-words ${
                    msg.type === "sent"
                      ? "bg-blue-300 text-black self-end max-w-[80%] text-sm"
                      : "bg-gray-300 text-black self-start max-w-[80%] text-sm"
                  }`}
                >
                  {renderMessageText(msg.text)}
                </div>
              ))}
              {isLoading && (
                <div className="rounded-md p-1 m-2 inline-block max-w-full break-words bg-gray-300 text-black text-sm self-start">
                  <p className="animate-pulse">Thinking...</p>
                </div>
              )}
              <div ref={messagesEndRef} />
            </div>

            {/* Text input - inside wrapper but outside scrollable area */}
            <textarea
              placeholder="Type a message..."
              className="rounded-xl p-3 px-3 m-3 text-sm resize-none bg-gray-300 text-black"
              rows={1}
              value={input}
              onChange={handleChange}
              onKeyDown={handleKeyDown}
              disabled={isLoading}
            />
          </div>
        </div>
      )}

      {/* Chat icon */}
      {!open && (
        <a
          onClick={() => setOpen(true)}
          className="w-20 h-20 rounded-full m-1 cursor-pointer select-none inline-block bg-stone-800"
          style={{
            backgroundImage: `url(${chatIcon})`,
            backgroundSize: "75%",
            backgroundRepeat: "no-repeat",
            backgroundPosition: "center 40%"
          }}
        />
      )}
    </div>
  );
}