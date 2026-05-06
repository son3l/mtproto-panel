import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import MainApp from './App.jsx'
import { ConfigProvider, App } from "antd";
import "antd/dist/reset.css";

createRoot(document.getElementById('root')).render(
    <StrictMode>
        <ConfigProvider
            theme={{
                token: {
                    colorPrimary: "#6ea8fe",       // мягкий синий
                    colorBgBase: "#f5f7fb",        // общий фон
                    colorBgContainer: "#ffffff",    // карточки
                    colorBorder: "#e5e7eb",
                    borderRadius: 12,              // скругления
                    colorText: "#1f2937"
                }
            }}>
            <App>
                <MainApp />
            </App>
        </ConfigProvider>
  </StrictMode>,
)
