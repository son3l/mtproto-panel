import { useState } from "react";
import { getToken } from "./auth.js";
import Login from "./pages/Login.jsx";
import Users from "./Pages/Users/Users.jsx";
import Layout from "./components/Layout.jsx";

export default function MainApp() {
    const [auth, setAuth] = useState(!!getToken());

    return (
        auth ? (<Layout> <Users /> </Layout>)
            : (<Login onLogin={() => setAuth(true)} />)
    );
}
