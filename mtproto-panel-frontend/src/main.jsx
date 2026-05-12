import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from "react-router-dom";

import MainApp from './App.jsx';

import { ConfigProvider, App as AntApp } from "antd";
import "antd/dist/reset.css";

createRoot(document.getElementById('root')).render(
    <StrictMode>

        <BrowserRouter>

            <ConfigProvider
                theme={{
                    token: {
                        colorPrimary: "#6ea8fe",
                        colorBgBase: "#f5f7fb",
                        colorBgContainer: "#ffffff",
                        colorBorder: "#e5e7eb",
                        borderRadius: 12,
                        colorText: "#1f2937"
                    }
                }}>

                <AntApp>
                    <MainApp />
                </AntApp>

            </ConfigProvider>

        </BrowserRouter>

    </StrictMode>
);