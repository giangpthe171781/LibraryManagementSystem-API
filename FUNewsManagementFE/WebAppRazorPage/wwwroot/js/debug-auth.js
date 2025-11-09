// Debug script để kiểm tra JWT token và thông tin user
function debugAuthInfo() {
    console.log('=== DEBUG AUTH INFO ===');
    
    const token = authService.getToken();
    console.log('Token exists:', !!token);
    
    if (token) {
        try {
            // Decode token payload
            const payload = JSON.parse(atob(token.split('.')[1]));
            console.log('Full JWT Payload:', payload);
            
            // Check all possible role claims
            console.log('Role claims:');
            console.log('- payload.role:', payload.role);
            console.log('- payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]:', payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']);
            console.log('- payload.roles:', payload.roles);
            console.log('- payload.Role:', payload.Role);
            
            // Get user info from authService
            const userInfo = authService.getUserInfo();
            console.log('AuthService getUserInfo():', userInfo);
            
        } catch (error) {
            console.error('Error decoding token:', error);
        }
    }
    
    console.log('=== END DEBUG ===');
}

// Auto-run debug when page loads
document.addEventListener('DOMContentLoaded', function() {
    setTimeout(debugAuthInfo, 1000); // Delay 1s để đảm bảo auth.js đã load
});

// Make function available globally for manual testing
window.debugAuthInfo = debugAuthInfo;
