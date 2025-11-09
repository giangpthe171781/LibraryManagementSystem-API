// Script để test kết nối backend
async function testBackendConnection() {
    console.log('=== TESTING BACKEND CONNECTION ===');
    
    try {
        // Test basic API connection
        const response = await fetch('https://localhost:7126/api/NewsArticle/active', {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });
        
        console.log('Backend connection status:', response.status);
        console.log('Backend connection OK:', response.ok);
        
        if (response.ok) {
            const data = await response.json();
            console.log('Backend response data:', data);
        } else {
            console.error('Backend error:', await response.text());
        }
        
    } catch (error) {
        console.error('Backend connection failed:', error);
        console.error('Error details:', error.message);
    }
    
    console.log('=== END BACKEND TEST ===');
}

// Test login API specifically
async function testLoginAPI() {
    console.log('=== TESTING LOGIN API ===');
    
    try {
        const response = await fetch('https://localhost:7126/api/SystemAccount/Login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                email: 'test@test.com',
                password: 'test123'
            })
        });
        
        console.log('Login API status:', response.status);
        console.log('Login API response:', await response.text());
        
    } catch (error) {
        console.error('Login API test failed:', error);
    }
    
    console.log('=== END LOGIN API TEST ===');
}

// Auto-run tests when page loads
document.addEventListener('DOMContentLoaded', function() {
    setTimeout(() => {
        testBackendConnection();
        testLoginAPI();
    }, 2000);
});

// Make functions available globally
window.testBackendConnection = testBackendConnection;
window.testLoginAPI = testLoginAPI;
