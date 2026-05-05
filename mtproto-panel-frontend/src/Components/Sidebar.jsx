import { Menu } from "antd";
import { UserOutlined } from "@ant-design/icons";

export default function Sidebar() {
    return (
        <Menu
            mode="inline"
            defaultSelectedKeys={["users"]}
            style={{ border: "none" }}
            items={[
                {
                    key: "users",
                    icon: <UserOutlined />,
                    label: "Users"
                }
            ]}
        />
    );
}