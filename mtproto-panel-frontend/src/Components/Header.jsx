import { Layout, Button } from "antd";
import { LogoutOutlined } from "@ant-design/icons";
import { logout } from "../auth.js";

const { Header } = Layout;

export default function HeaderBar() {
    return (
        <Header className="app-header">
            <div style={{ fontWeight: 500 }}>
                Dashboard
            </div>

            <Button
                icon={<LogoutOutlined />}
                onClick={() => {
                    logout();
                    location.reload();
                }}
            >
                Logout
            </Button>
        </Header>
    );
}