import { Link } from 'react-router-dom';

function Header() {
  return (
    <header className="header">
      <div className="header-content">
        <div className="logo">
          <h1>Enversoft Supplier Portal</h1>
        </div>
        <nav className="nav">
          <Link to="/" className="nav-link">Home</Link>
          <Link to="/suppliers" className="nav-link">Suppliers</Link>
        </nav>
      </div>
    </header>
  );
}

export default Header;
