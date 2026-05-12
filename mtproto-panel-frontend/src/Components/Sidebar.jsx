import { Menu } from "antd";
import {
    UserOutlined,
    DashboardOutlined
} from "@ant-design/icons";

import { useNavigate, useLocation } from "react-router-dom";

export default function Sidebar() {

    const navigate = useNavigate();
    const location = useLocation();

    return (
        <Menu
            mode="inline"
            selectedKeys={[location.pathname]}
            style={{ border: "none" }}
            onClick={(e) => navigate(e.key)}
            items={[
                {
                    key: "/",
                    icon: <DashboardOutlined />,
                    label: "Dashboard"
                },
                {
                    key: "/users",
                    icon: <UserOutlined />,
                    label: "Users"
                }
            ]}
        />
    );
}