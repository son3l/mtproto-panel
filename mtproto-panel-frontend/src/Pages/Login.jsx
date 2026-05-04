import { useState } from "react";
import { Button, Input, Card } from "antd";
import { setToken } from "../auth.js";

export default function Login({ onLogin }) {
    const [login, setLogin] = useState("");
    const [password, setPassword] = useState("");

    const submit = async () => {
        const res = await fetch("/api/auth/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ Username: login, Password: password })
        });

        if (!res.ok) {
            alert("Ошибка логина");
            return;
        }

        const data = await res.json();
        setToken(data.token);
        onLogin();
    };

    return (
        <div style={{ display: "flex", height: "100vh", justifyContent: "center", alignItems: "center" }}>
            <Card title="Admin Login" style={{ width: 300 }}>
                <Input placeholder="Login" onChange={e => setLogin(e.target.value)} />
                <Input.Password style={{ marginTop: 10 }} onChange={e => setPassword(e.target.value)} />
                <Button type="primary" block style={{ marginTop: 15 }} onClick={submit}>
                    Войти
                </Button>
            </Card>
        </div>
    );
}