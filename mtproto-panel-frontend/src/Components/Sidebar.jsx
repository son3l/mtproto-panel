import { Menu } from "antd";

export default function Sidebar() {
  return (
    <Menu
      theme="dark"
      mode="inline"
      defaultSelectedKeys={["users"]}
      items={[
        { key: "users", label: "Users" }
      ]}
    />
  );
}