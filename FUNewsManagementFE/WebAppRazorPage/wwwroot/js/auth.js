// JWT Token Management
class AuthService {
    constructor() {
        this.apiBaseUrl = 'https://localhost:7126/api';
        this.tokenKey = 'jwt_token';
    }

    // Store JWT token in cookie (to match middleware expectation)
    storeToken(token) {
        // Store in cookie with same settings as middleware expects
        const expires = new Date();
        expires.setTime(expires.getTime() + (1 * 60 * 60 * 1000)); // 1 hour
        
        // Remove Secure flag for localhost development
        const isLocalhost = window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1';
        const secureFlag = isLocalhost ? '' : '; Secure';
        
        document.cookie = `${this.tokenKey}=${token}; expires=${expires.toUTCString()}; path=/; SameSite=Lax${secureFlag}`;
        
        // Also store in localStorage as backup for client-side access
        localStorage.setItem(this.tokenKey, token);
    }

    // Get JWT token from cookie first, then localStorage
    getToken() {
        // Try cookie first (matches middleware)
        const cookies = document.cookie.split(';');
        for (let cookie of cookies) {
            const [name, value] = cookie.trim().split('=');
            if (name === this.tokenKey) {
                return value;
            }
        }
        
        // Fallback to localStorage
        return localStorage.getItem(this.tokenKey);
    }

    // Remove JWT token from both cookie and localStorage
    removeToken() {
        // Remove from cookie
        document.cookie = `${this.tokenKey}=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;`;
        
        // Remove from localStorage
        localStorage.removeItem(this.tokenKey);
    }

    // Check if token is valid
    isTokenValid() {
        const token = this.getToken();
        if (!token) return false;

        try {
            const payload = JSON.parse(atob(token.split('.')[1]));
            const currentTime = Math.floor(Date.now() / 1000);
            return payload.exp > currentTime;
        } catch (error) {
            return false;
        }
    }

    // Get user info from token
    getUserInfo() {
        const token = this.getToken();
        if (!token) return null;

        try {
            const payload = JSON.parse(atob(token.split('.')[1]));
            
            // Get role from JWT payload (handle both string and numeric)
            const rawRole = payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
        
            // Handle case where backend returns string role names
            let numericRole, stringRole;
        
            if (rawRole === 'Admin' || rawRole === '3' || rawRole === 3) {
                numericRole = 3;
                stringRole = 'Admin';
            } else if (rawRole === 'Staff' || rawRole === '2' || rawRole === 2) {
                numericRole = 2;
                stringRole = 'Staff';
            } else if (rawRole === 'Lecturer' || rawRole === '1' || rawRole === 1) {
                numericRole = 1;
                stringRole = 'Lecturer';
            } else {
                numericRole = rawRole;
                stringRole = 'Unknown';
            }
            
            return {
                id: payload.nameid || payload.sub || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
                name: payload.unique_name || payload.name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
                email: payload.email || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
                role: stringRole,
                numericRole: numericRole
            };
        } catch (error) {
            console.error('Error parsing token:', error);
            return null;
        }
    }

    // Login with AJAX
    async login(email, password) {
        try {
            console.log('Auth service login attempt:', { email, apiUrl: this.apiBaseUrl });
            
            const response = await fetch(`${this.apiBaseUrl}/SystemAccount/Login`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ email, password })
            });

            console.log('Login response status:', response.status);
            console.log('Login response ok:', response.ok);

            if (response.ok) {
                const data = await response.json();
                console.log('Login response data:', data);
                
                if (data.token) {
                    this.storeToken(data.token);
                    console.log('Token stored successfully');
                    return { success: true, user: data.user };
                } else {
                    console.error('No token in response');
                    return { success: false, message: 'No token received from server' };
                }
            }

            // Try to get error message from response
            let errorMessage = 'Login failed';
            try {
                const errorData = await response.json();
                errorMessage = errorData.message || errorMessage;
                console.error('Login error response:', errorData);
            } catch (parseError) {
                console.error('Could not parse error response:', parseError);
                const errorText = await response.text();
                console.error('Raw error response:', errorText);
                errorMessage = `Server error (${response.status}): ${errorText}`;
            }
            
            return { success: false, message: errorMessage };
        } catch (error) {
            console.error('Network error during login:', error);
            return { success: false, message: `Network error: ${error.message}` };
        }
    }

    // Logout
    logout() {
        this.removeToken();
        window.location.href = '/SystemAccounts/Login';
    }

    // Make authenticated API request
    async apiRequest(url, options = {}) {
        const token = this.getToken();
        
        if (!this.isTokenValid()) {
            this.logout();
            return null;
        }

        const headers = {
            'Content-Type': 'application/json',
            ...options.headers
        };

        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        try {
            const response = await fetch(url, {
                ...options,
                headers
            });

            if (response.status === 401) {
                this.logout();
                return null;
            }

            return response;
        } catch (error) {
            console.error('API request failed:', error);
            throw error;
        }
    }

    // Check authorization for specific role (accepts both string and numeric)
    hasRole(requiredRole) {
        const userInfo = this.getUserInfo();
        if (!userInfo) return false;
        
        // Support both string and numeric role checking
        if (typeof requiredRole === 'string') {
            return userInfo.role === requiredRole;
        } else {
            return userInfo.numericRole == requiredRole;
        }
    }

    // Check if user has admin role (Role 3)
    isAdmin() {
        return this.hasRole('Admin') || this.hasRole(3);
    }

    // Check if user has staff role (Role 2)
    isStaff() {
        return this.hasRole('Staff') || this.hasRole(2);
    }

    // Check if user has lecturer role (Role 1)
    isLecturer() {
        return this.hasRole('Lecturer') || this.hasRole(1);
    }
    
    // Get numeric role for backend compatibility
    getNumericRole() {
        const userInfo = this.getUserInfo();
        return userInfo ? userInfo.numericRole : null;
    }
}

// Global auth service instance
const authService = new AuthService();

// Utility functions for common operations
const ApiHelper = {
    // GET request
    async get(endpoint) {
        const response = await authService.apiRequest(`${authService.apiBaseUrl}${endpoint}`, {
            method: 'GET'
        });
        return response ? await response.json() : null;
    },

    // POST request
    async post(endpoint, data) {
        const response = await authService.apiRequest(`${authService.apiBaseUrl}${endpoint}`, {
            method: 'POST',
            body: JSON.stringify(data)
        });
        return response ? await response.json() : null;
    },

    // PUT request
    async put(endpoint, data) {
        const response = await authService.apiRequest(`${authService.apiBaseUrl}${endpoint}`, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
        return response ? await response.json() : null;
    },

    // DELETE request
    async delete(endpoint) {
        const response = await authService.apiRequest(`${authService.apiBaseUrl}${endpoint}`, {
            method: 'DELETE'
        });
        return response ? response.ok : false;
    }
};

// Initialize auth check on page load
document.addEventListener('DOMContentLoaded', function() {
    // Check if user is authenticated on protected pages
    const currentPath = window.location.pathname.toLowerCase();
    
    // Public paths that don't require authentication (expanded list)
    const publicPaths = [
        '/systemaccounts/login',
        '/error',
        '/',
        '/home',
        '/test/',  // Add test pages
        '/debug/'  // Add debug pages
    ];
    
    // Check if current path starts with any public path
    const isPublicPage = publicPaths.some(path => currentPath.startsWith(path)) || 
                        currentPath.includes('/lib/') || 
                        currentPath.includes('/css/') || 
                        currentPath.includes('/js/') || 
                        currentPath.includes('/images/') ||
                        currentPath.includes('/favicon');
    
    // Only redirect if explicitly on a protected page and no valid token
    // Be less aggressive to prevent blocking entire site
    if (!isPublicPage && !authService.isTokenValid()) {
        console.log('No valid token found for protected page:', currentPath);
        
        // Only redirect if we're sure this is a protected page that needs auth
        const protectedPaths = [
            '/systemaccounts/',
            '/newsarticles/',
            '/categories/',
            '/tags/',
            '/reports/'
        ];
        
        const isDefinitelyProtected = protectedPaths.some(path => currentPath.startsWith(path));
        
        if (isDefinitelyProtected) {
            console.log('Redirecting to login - protected page requires authentication');
            window.location.href = '/SystemAccounts/Login';
            return;
        } else {
            console.log('Unknown page type, allowing access but no auth features');
        }
    }
    
    // Update UI based on user role (only if token is valid)
    if (authService.isTokenValid()) {
        updateUIBasedOnRole();
    }
});

// Update UI elements based on user role
function updateUIBasedOnRole() {
    const userInfo = authService.getUserInfo();
    if (!userInfo) return;

    // Update user info in navbar
    const userNameElement = document.querySelector('#user-name');
    const userRoleElement = document.querySelector('#user-role');
    
    if (userNameElement) userNameElement.textContent = userInfo.name;
    if (userRoleElement) userRoleElement.textContent = userInfo.role;

    // Hide/show menu items based on role
    const adminOnlyElements = document.querySelectorAll('.admin-only');
    const staffOnlyElements = document.querySelectorAll('.staff-only');
    const lecturerOnlyElements = document.querySelectorAll('.lecturer-only');

    adminOnlyElements.forEach(el => {
        el.style.display = authService.isAdmin() ? 'block' : 'none';
    });

    staffOnlyElements.forEach(el => {
        el.style.display = authService.isStaff() ? 'block' : 'none';
    });

    lecturerOnlyElements.forEach(el => {
        el.style.display = authService.isLecturer() ? 'block' : 'none';
    });
}
