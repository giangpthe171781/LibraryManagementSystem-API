// JWT Debug Helper - Temporary debug tool to inspect JWT token payload
class JWTDebugger {
    constructor() {
        this.init();
    }

    init() {
        // Add debug button to page
        this.addDebugButton();
        
        // Auto-debug on page load if token exists
        if (authService && authService.getToken()) {
            console.log('🔍 JWT Debug Info on page load:');
            this.debugToken();
        }
    }

    addDebugButton() {
        // Create floating debug button
        const debugBtn = document.createElement('button');
        debugBtn.id = 'jwt-debug-btn';
        debugBtn.innerHTML = '🔍 Debug JWT';
        debugBtn.style.cssText = `
            position: fixed;
            top: 10px;
            right: 10px;
            z-index: 9999;
            background: #007bff;
            color: white;
            border: none;
            padding: 8px 12px;
            border-radius: 4px;
            font-size: 12px;
            cursor: pointer;
            box-shadow: 0 2px 4px rgba(0,0,0,0.2);
        `;
        
        debugBtn.addEventListener('click', () => {
            this.debugToken();
            this.showDebugModal();
        });
        
        document.body.appendChild(debugBtn);
    }

    debugToken() {
        const token = authService ? authService.getToken() : null;
        
        if (!token) {
            console.log('❌ No JWT token found');
            return null;
        }

        try {
            // Decode JWT payload
            const payload = JSON.parse(atob(token.split('.')[1]));
            
            console.group('🔍 JWT Token Debug Information');
            console.log('📄 Full Token:', token);
            console.log('📦 Decoded Payload:', payload);
            
            // Extract role information
            const roleInfo = this.extractRoleInfo(payload);
            console.log('👤 Role Information:', roleInfo);
            
            // Extract user information
            const userInfo = this.extractUserInfo(payload);
            console.log('👤 User Information:', userInfo);
            
            // Check expiration
            const expInfo = this.checkExpiration(payload);
            console.log('⏰ Expiration Info:', expInfo);
            
            // Check all claims
            console.log('📋 All Claims:');
            Object.keys(payload).forEach(key => {
                console.log(`  ${key}:`, payload[key]);
            });
            
            console.groupEnd();
            
            return {
                token,
                payload,
                roleInfo,
                userInfo,
                expInfo
            };
            
        } catch (error) {
            console.error('❌ Error decoding JWT token:', error);
            return null;
        }
    }

    extractRoleInfo(payload) {
        const possibleRoleKeys = [
            'role',
            'http://schemas.microsoft.com/ws/2008/06/identity/claims/role',
            'roles',
            'authorities',
            'scope'
        ];

        const roleInfo = {};
        
        possibleRoleKeys.forEach(key => {
            if (payload[key] !== undefined) {
                roleInfo[key] = payload[key];
            }
        });

        // Try to determine the actual role value
        const rawRole = payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
        
        let mappedRole = 'Unknown';
        let numericRole = null;
        
        if (rawRole === 'Admin' || rawRole === '3' || rawRole === 3) {
            mappedRole = 'Admin';
            numericRole = 3;
        } else if (rawRole === 'Staff' || rawRole === '2' || rawRole === 2) {
            mappedRole = 'Staff';
            numericRole = 2;
        } else if (rawRole === 'Lecturer' || rawRole === '1' || rawRole === 1) {
            mappedRole = 'Lecturer';
            numericRole = 1;
        }

        roleInfo.rawRole = rawRole;
        roleInfo.mappedRole = mappedRole;
        roleInfo.numericRole = numericRole;

        return roleInfo;
    }

    extractUserInfo(payload) {
        return {
            id: payload.nameid || payload.sub || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
            name: payload.unique_name || payload.name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
            email: payload.email || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']
        };
    }

    checkExpiration(payload) {
        const exp = payload.exp;
        if (!exp) return { status: 'No expiration found' };

        const now = Math.floor(Date.now() / 1000);
        const expDate = new Date(exp * 1000);
        
        return {
            exp: exp,
            expDate: expDate.toLocaleString(),
            isExpired: now > exp,
            timeUntilExpiry: exp - now,
            status: now > exp ? 'EXPIRED' : 'VALID'
        };
    }

    showDebugModal() {
        const debugInfo = this.debugToken();
        
        if (!debugInfo) {
            alert('❌ No valid JWT token found!');
            return;
        }

        // Create modal
        const modal = document.createElement('div');
        modal.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
            z-index: 10000;
            display: flex;
            justify-content: center;
            align-items: center;
        `;

        const content = document.createElement('div');
        content.style.cssText = `
            background: white;
            padding: 20px;
            border-radius: 8px;
            max-width: 80%;
            max-height: 80%;
            overflow: auto;
            font-family: monospace;
            font-size: 12px;
        `;

        content.innerHTML = `
            <h3>🔍 JWT Token Debug Information</h3>
            <button onclick="this.parentElement.parentElement.remove()" style="float: right;">❌ Close</button>
            
            <h4>👤 Role Information:</h4>
            <pre>${JSON.stringify(debugInfo.roleInfo, null, 2)}</pre>
            
            <h4>👤 User Information:</h4>
            <pre>${JSON.stringify(debugInfo.userInfo, null, 2)}</pre>
            
            <h4>⏰ Expiration Info:</h4>
            <pre>${JSON.stringify(debugInfo.expInfo, null, 2)}</pre>
            
            <h4>📦 Full Payload:</h4>
            <pre>${JSON.stringify(debugInfo.payload, null, 2)}</pre>
            
            <h4>📄 Raw Token:</h4>
            <textarea style="width: 100%; height: 100px; font-family: monospace; font-size: 10px;">${debugInfo.token}</textarea>
        `;

        modal.appendChild(content);
        document.body.appendChild(modal);

        // Close on click outside
        modal.addEventListener('click', (e) => {
            if (e.target === modal) {
                modal.remove();
            }
        });
    }
}

// Auto-initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    // Wait a bit for authService to be available
    setTimeout(() => {
        if (typeof authService !== 'undefined') {
            window.jwtDebugger = new JWTDebugger();
        } else {
            console.warn('⚠️ authService not found, JWT debugger disabled');
        }
    }, 1000);
});
