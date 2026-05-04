import { Layout, Button } from "antd";
import { logout } from "../auth.js";

const { Header } = Layout;

export default function HeaderBar() {
  return (
      <Header style={{
          display: "flex",
          alignItems: "center",
          justifyContent: "space-between",
          padding: "0 16px"
      }}>
          <div style={{ color: "white" }}>Admin Panel</div>
      <Button onClick={() => { logout(); location.reload(); }}>
        Logout
      </Button>
    </Header>
  );
}