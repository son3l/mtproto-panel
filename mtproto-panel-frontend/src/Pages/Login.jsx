import { useState } from "react";
import { Button, Input, Card, message } from "antd";
import { setToken } from "../auth.js";
import "./styles/login.css";

export default function Login({ onLogin }) {
    const [login, setLogin] = useState("");
    const [password, setPassword] = useState("");
    const [loading, setLoading] = useState(false);

    const submit = async () => {
        setLoading(true);

        try {
            const res = await fetch("/api/auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    Username: login,
                    Password: password
                })
            });

            if (!res.ok) {
                message.error("Неверный логин или пароль");
                return;
            }

            const data = await res.json();
            setToken(data.token);

            message.success("Добро пожаловать 👋");
            onLogin();

        } catch {
            message.error("Ошибка сервера");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-wrapper">
            <Card className="login-card" bordered={false}>
                <h2 className="login-title">Sign in</h2>

                <Input
                    placeholder="Username"
                    size="large"
                    value={login}
                    onChange={e => setLogin(e.target.value)}
                    className="login-input"
                />

                <Input.Password
                    placeholder="Password"
                    size="large"
                    value={password}
                    onChange={e => setPassword(e.target.value)}
                    className="login-input"
                />

                <Button
                    type="primary"
                    block
                    loading={loading}
                    disabled={!login || !password}
                    onClick={submit}
                    className="login-button"
                >
                    Login
                </Button>
            </Card>
        </div>
    );
}