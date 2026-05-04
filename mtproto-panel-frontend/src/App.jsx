import { useState } from "react";
import { getToken } from "./auth.js";
import Login from "./pages/Login.jsx";
import Users from "./pages/Users.jsx";
import Layout from "./components/Layout.jsx";

export default function App() {
    const [auth, setAuth] = useState(!!getToken());

    if (!auth) {
        return <Login onLogin={() => setAuth(true)} />;
    }

    return (
        <Layout>
            <Users />
        </Layout>
    );
}
