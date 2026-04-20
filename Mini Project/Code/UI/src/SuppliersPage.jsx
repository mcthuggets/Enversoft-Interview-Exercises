import { useState, useRef, useEffect } from 'react';

const API_BASE_URL = 'https://localhost:7157/api/Suppliers';

function SuppliersPage() {
  // Ref for results section
  const resultsRef = useRef(null);

  // Add Supplier state
  const [addForm, setAddForm] = useState({
    code: '',
    name: '',
    telephone: ''
  });
  const [addLoading, setAddLoading] = useState(false);
  const [addMessage, setAddMessage] = useState({ type: '', text: '' });

  // Search state
  const [searchName, setSearchName] = useState('');
  const [searchLoading, setSearchLoading] = useState(false);
  const [searchResults, setSearchResults] = useState([]);
  const [searchError, setSearchError] = useState('');

  // Scroll to results when they load
  useEffect(() => {
    if (searchResults.length > 0 && resultsRef.current) {
      resultsRef.current.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }, [searchResults]);

  // Handle Add Supplier form change
  const handleAddFormChange = (e) => {
    const { name, value } = e.target;
    setAddForm(prev => ({
      ...prev,
      [name]: value
    }));
  };

  // Handle Add Supplier submit
  const handleAddSupplier = async (e) => {
    e.preventDefault();
    setAddLoading(true);
    setAddMessage({ type: '', text: '' });

    try {
      const response = await fetch(API_BASE_URL, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          code: addForm.code,
          name: addForm.name,
          telephone: addForm.telephone
        })
      });

      if (!response.ok) {
        throw new Error(`API error: ${response.status}`);
      }

      setAddMessage({ type: 'success', text: 'Supplier added successfully!' });
      setAddForm({ code: '', name: '', telephone: '' });
    } catch (error) {
      setAddMessage({ type: 'error', text: `Error: ${error.message}` });
    } finally {
      setAddLoading(false);
    }
  };

  // Handle Search
  const handleSearch = async (e) => {
    e.preventDefault();
    if (!searchName.trim()) {
      setSearchError('Please enter a company name to search');
      return;
    }

    setSearchLoading(true);
    setSearchError('');
    setSearchResults([]);

    try {
      const response = await fetch(`${API_BASE_URL}/search?name=${encodeURIComponent(searchName)}`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json'
        }
      });

      if (!response.ok) {
        throw new Error(`API error: ${response.status}`);
      }

      const data = await response.json();
      setSearchResults(Array.isArray(data) ? data : []);
      if (Array.isArray(data) && data.length === 0) {
        setSearchError('No suppliers found');
      }
    } catch (error) {
      setSearchError(`Error: ${error.message}`);
    } finally {
      setSearchLoading(false);
    }
  };

  return (
    <div className="page-container">
      <h1 className="page-title">Supplier Management</h1>

      <div className="suppliers-grid">
        {/* Add Supplier Section */}
        <section className="card">
          <h2>Add Supplier</h2>
          <form onSubmit={handleAddSupplier}>
            <div className="form-group">
              <label htmlFor="code">Code:</label>
              <input
                id="code"
                name="code"
                type="text"
                value={addForm.code}
                onChange={handleAddFormChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="name">Company Name:</label>
              <input
                id="name"
                name="name"
                type="text"
                value={addForm.name}
                onChange={handleAddFormChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="telephone">Telephone:</label>
              <input
                id="telephone"
                name="telephone"
                type="text"
                value={addForm.telephone}
                onChange={handleAddFormChange}
                required
              />
            </div>

            <button type="submit" disabled={addLoading} className="btn-primary">
              {addLoading ? 'Saving...' : 'Save'}
            </button>
          </form>

          {addMessage.text && (
            <div className={`message ${addMessage.type}`}>
              {addMessage.text}
            </div>
          )}
        </section>

        {/* Search Supplier Section */}
        <section className="card">
          <h2>Search Supplier</h2>
          <form onSubmit={handleSearch}>
            <div className="form-group">
              <label htmlFor="searchName">Company Name:</label>
              <input
                id="searchName"
                type="text"
                value={searchName}
                onChange={(e) => setSearchName(e.target.value)}
                placeholder="Enter company name"
              />
            </div>

            <button type="submit" disabled={searchLoading} className="btn-primary">
              {searchLoading ? 'Searching...' : 'Search'}
            </button>
          </form>

          {searchError && (
            <div className="message error">
              {searchError}
            </div>
          )}
        </section>
      </div>

      {/* Results Table - Full width */}
      {searchResults.length > 0 && (
        <section className="card results-section" ref={resultsRef}>
          <h2>Search Results</h2>
          <table className="results-table">
            <thead>
              <tr>
                <th>Code</th>
                <th>Name</th>
                <th>Telephone</th>
                <th>PhoneType</th>
              </tr>
            </thead>
            <tbody>
              {searchResults.map((supplier, index) => (
                <tr key={index}>
                  <td>{supplier.code}</td>
                  <td>{supplier.name}</td>
                  <td>{supplier.telephone}</td>
                  <td>{supplier.phoneType || 'N/A'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      )}
    </div>
  );
}

export default SuppliersPage;
