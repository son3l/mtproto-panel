import { Routes, Route } from "react-router-dom";

import AppLayout from "./components/Layout.jsx";
import Users from "./pages/Users/Users.jsx";
import Dashboard from "./pages/Status/UpstreamDashboard.jsx";

export default function AppRoutes() {
    return (
        <Routes>

            <Route element={<AppLayout />}>

                <Route path="/" element={<Dashboard />} />
                <Route path="/users" element={<Users />} />

            </Route>

        </Routes>
    );
}