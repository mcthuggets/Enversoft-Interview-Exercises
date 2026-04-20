function HomePage() {
  return (
    <div className="page-container">
      <div className="home-content">
        <div className="logo-section">
          <img src="/Images/Enversoft.jpg" alt="Enversoft Logo" className="logo-image" />
        </div>
        
        <div className="card">
          <h2>Supplier Management System</h2>
          <p>
            This prototype demonstrates a supplier management system for sales staff to quickly add and 
            search supplier contact details while on the road. With an intuitive interface, you can:
          </p>
          <ul>
            <li>Add new supplier information instantly</li>
            <li>Search existing suppliers by company name</li>
            <li>Access contact details at your fingertips</li>
          </ul>
        </div>
      </div>
    </div>
  );
}

export default HomePage;
