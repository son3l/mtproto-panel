import { useState } from "react";
import { getToken } from "./auth.js";
import Login from "./pages/Login.jsx";
import AppRoutes from "./routes.jsx";

export default function MainApp() {

    const [auth, setAuth] = useState(!!getToken());

    if (!auth) {
        return (
            <Login onLogin={() => setAuth(true)} />
        );
    }

    return <AppRoutes />;
}