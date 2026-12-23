import { Link } from "react-router-dom";

export function NavBar() {
    return (
        <nav>
            <ul>
                <li><Link to="/">Dashboard</Link></li>
                <li><Link to="/Budget">Budget</Link></li>
                <li><Link to="/Expenses">Expenses</Link></li>
                <li><Link to="/TimeTracker">Time Tracker</Link></li>
                <li><Link to="/Projects">Projects</Link></li>
                <li><Link to="/Settings">Settings</Link></li>
                <li><Link to="/Reports">Reports</Link></li>
            </ul>
        </nav>
    );
}