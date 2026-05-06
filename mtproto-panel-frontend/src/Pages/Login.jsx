import { useState } from "react";
import { Button, Input, Card, App } from "antd";
import { setToken } from "../auth.js";
import "./styles/login.css";

export default function Login({ onLogin }) {
    const [login, setLogin] = useState("");
    const [password, setPassword] = useState("");
    const [loading, setLoading] = useState(false);
    const { message } = App.useApp();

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
                message.error("Invalid username or password");
                return;
            }

            const data = await res.json();
            setToken(data.token);

            message.success("Welcome");
            onLogin();

        } catch {
            message.error("Server error");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-wrapper">
            <Card className="login-card">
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