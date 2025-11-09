// Debug script to test Frontend-Backend connectivity
console.log('🔍 Starting Frontend-Backend Connectivity Debug...');

// Test basic connectivity
async function testConnectivity() {
    const backendUrl = 'https://localhost:7126';
    const apiUrl = 'https://localhost:7126/api';
    
    console.log('📍 Frontend URL:', window.location.origin);
    console.log('📍 Backend URL:', backendUrl);
    console.log('📍 API URL:', apiUrl);
    
    // Test 1: Basic backend health check
    console.log('\n🧪 Test 1: Basic Backend Health Check');
    try {
        const response = await fetch(`${backendUrl}/swagger/index.html`, { 
            method: 'GET',
            mode: 'no-cors' // Bypass CORS for basic connectivity test
        });
        console.log('✅ Backend is reachable (Swagger)');
    } catch (error) {
        console.error('❌ Backend not reachable:', error.message);
        console.log('💡 Solution: Make sure Backend is running on port 7126');
        return false;
    }
    
    // Test 2: CORS preflight check
    console.log('\n🧪 Test 2: CORS Configuration Check');
    try {
        const response = await fetch(`${apiUrl}/SystemAccount/test`, {
            method: 'OPTIONS',
            headers: {
                'Origin': window.location.origin,
                'Access-Control-Request-Method': 'POST',
                'Access-Control-Request-Headers': 'Content-Type'
            }
        });
        
        if (response.ok) {
            console.log('✅ CORS is configured correctly');
        } else {
            console.warn('⚠️ CORS preflight failed:', response.status);
        }
    } catch (error) {
        console.error('❌ CORS test failed:', error.message);
        console.log('💡 Solution: Check CORS configuration in Backend Program.cs');
    }
    
    // Test 3: API endpoint accessibility
    console.log('\n🧪 Test 3: API Endpoint Test');
    try {
        const response = await fetch(`${apiUrl}/SystemAccount/Login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Origin': window.location.origin
            },
            body: JSON.stringify({
                email: 'test@test.com',
                password: 'test123'
            })
        });
        
        console.log('✅ API endpoint is accessible, Status:', response.status);
        
        if (response.status === 400 || response.status === 401) {
            console.log('✅ This is expected - login failed but API is working');
        }
        
    } catch (error) {
        console.error('❌ API endpoint test failed:', error.message);
        
        if (error.message.includes('CORS')) {
            console.log('💡 Solution: CORS issue - check Backend CORS policy');
        } else if (error.message.includes('network')) {
            console.log('💡 Solution: Network issue - check if Backend is running');
        } else if (error.message.includes('SSL') || error.message.includes('certificate')) {
            console.log('💡 Solution: SSL issue - try HTTP instead of HTTPS or accept certificate');
        }
    }
    
    // Test 4: Cookie functionality
    console.log('\n🧪 Test 4: Cookie Functionality Test');
    try {
        // Test setting a cookie
        document.cookie = 'test_cookie=test_value; path=/; SameSite=Lax';
        
        // Test reading the cookie
        const cookies = document.cookie;
        if (cookies.includes('test_cookie=test_value')) {
            console.log('✅ Cookie functionality works');
        } else {
            console.warn('⚠️ Cookie setting/reading issue');
        }
        
        // Clean up test cookie
        document.cookie = 'test_cookie=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
        
    } catch (error) {
        console.error('❌ Cookie test failed:', error.message);
    }
    
    return true;
}

// Test auth.js integration
function testAuthService() {
    console.log('\n🧪 Test 5: AuthService Integration');
    
    if (typeof authService !== 'undefined') {
        console.log('✅ authService is available');
        console.log('📍 API Base URL:', authService.apiBaseUrl);
        console.log('🔑 Token Key:', authService.tokenKey);
        
        // Test token validation
        const isValid = authService.isTokenValid();
        console.log('🎫 Current token valid:', isValid);
        
        if (isValid) {
            const userInfo = authService.getUserInfo();
            console.log('👤 User info:', userInfo);
        }
        
    } else {
        console.error('❌ authService not found - check if auth.js is loaded');
    }
}

// Run all tests
async function runAllTests() {
    console.log('🚀 Running all connectivity tests...\n');
    
    await testConnectivity();
    testAuthService();
    
    console.log('\n✅ Debug tests completed!');
    console.log('📋 Check console messages above for specific issues and solutions');
}

// Auto-run tests when script loads
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', runAllTests);
} else {
    runAllTests();
}

// Export for manual testing
window.debugConnectivity = {
    testConnectivity,
    testAuthService,
    runAllTests
};

console.log('💡 You can also run tests manually:');
console.log('   - debugConnectivity.testConnectivity()');
console.log('   - debugConnectivity.testAuthService()');
console.log('   - debugConnectivity.runAllTests()');
