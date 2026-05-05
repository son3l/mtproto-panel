import { useState } from "react";
import { getToken } from "./auth.js";
import Login from "./pages/Login.jsx";
import Users from "./Pages/Users/Users.jsx";
import Layout from "./components/Layout.jsx";
import { ConfigProvider } from "antd"; 

export default function App() {
    const [auth, setAuth] = useState(!!getToken());

    return (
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
            }}
        >
            {auth ? (
                <Layout>
                    <Users />
                </Layout>
            ) : (
                <Login onLogin={() => setAuth(true)} />
            )}
        </ConfigProvider>
    );
}
