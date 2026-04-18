import React, { useState, useEffect } from 'react';
import { authService } from '../services/api';

function Dashboard() {
  const [user, setUser] = useState(null);

  useEffect(() => {
    const currentUser = authService.getCurrentUser();
    setUser(currentUser);
  }, []);

  if (!user) {
    return (
      <div className="dashboard">
        <div className="dashboard-header">
          <h1>Loading...</h1>
        </div>
      </div>
    );
  }

  return (
    <div className="dashboard">
      <div className="dashboard-header">
        <h1>Welcome to Your Dashboard</h1>
        <p>Manage your account and view your information</p>
      </div>

      <div className="dashboard-card">
        <div className="card-header">
          <h2>Profile Information</h2>
        </div>

        <div className="info-grid">
          <div className="info-item">
            <div className="info-label">User ID</div>
            <div className="info-value">{user.userId}</div>
          </div>

          <div className="info-item">
            <div className="info-label">Full Name</div>
            <div className="info-value">{user.personName}</div>
          </div>

          <div className="info-item">
            <div className="info-label">Email Address</div>
            <div className="info-value">{user.email}</div>
          </div>

          <div className="info-item">
            <div className="info-label">Gender</div>
            <div className="info-value">{user.gender}</div>
          </div>
        </div>

        <div className="token-section">
          <div className="card-header">
            <h2>Authentication Token</h2>
          </div>
          <div className="token-box">
            {user.token}
          </div>
          <p style={{ color: 'var(--text-secondary)', fontSize: '12px', marginTop: '8px' }}>
            This JWT token is used to authenticate your API requests. Keep it secure!
          </p>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;
