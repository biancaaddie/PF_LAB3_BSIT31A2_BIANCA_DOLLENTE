// Greed Island Authentication Enhancement Script
// This script adds interactive features to login and registration forms

document.addEventListener('DOMContentLoaded', function() {
    initializeAuthForms();
    addParticleEffects();
    setupFormValidation();
    addLoadingStates();
});

function initializeAuthForms() {
    // Add ripple effects to input fields
    const inputs = document.querySelectorAll('.auth-input');
    inputs.forEach(input => {
        input.addEventListener('focus', function() {
            this.classList.add('ripple');
        });
        
        input.addEventListener('blur', function() {
            this.classList.remove('ripple');
        });
    });

    // Add floating label effects
    const formGroups = document.querySelectorAll('.auth-form-group');
    formGroups.forEach(group => {
        const input = group.querySelector('.auth-input');
        const label = group.querySelector('.auth-label');
        
        if (input && label) {
            input.addEventListener('focus', () => {
                label.style.transform = 'scale(0.95)';
                label.style.color = '#FFD700';
            });
            
            input.addEventListener('blur', () => {
                if (!input.value) {
                    label.style.transform = 'scale(1)';
                    label.style.color = '#2c5f41';
                }
            });
        }
    });
}

function addParticleEffects() {
    const authCards = document.querySelectorAll('.auth-card');
    
    authCards.forEach(card => {
        // Create particle container
        const particleContainer = document.createElement('div');
        particleContainer.className = 'auth-particles';
        
        // Create particles
        for (let i = 0; i < 6; i++) {
            const particle = document.createElement('div');
            particle.className = 'auth-particle';
            particleContainer.appendChild(particle);
        }
        
        card.appendChild(particleContainer);
    });
}

function setupFormValidation() {
    // Password strength indicator for register form
    const passwordInput = document.querySelector('input[name="Input.Password"]');
    
    if (passwordInput && window.location.pathname.includes('Register')) {
        // Create password strength indicator
        const strengthDiv = document.createElement('div');
        strengthDiv.className = 'password-strength';
        
        const strengthBar = document.createElement('div');
        strengthBar.className = 'password-strength-bar';
        strengthDiv.appendChild(strengthBar);
        
        passwordInput.parentNode.appendChild(strengthDiv);
        
        passwordInput.addEventListener('input', function() {
            const password = this.value;
            const strength = calculatePasswordStrength(password);
            
            strengthDiv.className = `password-strength ${strength.level}`;
            
            // Update validation message
            const validationSpan = this.parentNode.querySelector('.validation-message');
            if (validationSpan && password.length > 0) {
                validationSpan.textContent = strength.message;
                validationSpan.style.color = strength.color;
            }
        });
    }

    // Real-time validation feedback
    const inputs = document.querySelectorAll('.auth-input[required]');
    inputs.forEach(input => {
        input.addEventListener('blur', function() {
            validateInput(this);
        });
        
        input.addEventListener('input', function() {
            if (this.classList.contains('was-validated')) {
                validateInput(this);
            }
        });
    });
}

function calculatePasswordStrength(password) {
    let score = 0;
    let feedback = [];
    
    if (password.length >= 8) score++;
    else feedback.push('at least 8 characters');
    
    if (password.match(/[a-z]/)) score++;
    else feedback.push('lowercase letter');
    
    if (password.match(/[A-Z]/)) score++;
    else feedback.push('uppercase letter');
    
    if (password.match(/[0-9]/)) score++;
    else feedback.push('number');
    
    if (password.match(/[^a-zA-Z0-9]/)) score++;
    else feedback.push('special character');
    
    if (score <= 2) {
        return {
            level: 'weak',
            message: `Weak - Add: ${feedback.slice(0, 2).join(', ')}`,
            color: '#dc3545'
        };
    } else if (score <= 3) {
        return {
            level: 'medium',
            message: `Medium - Add: ${feedback.slice(0, 1).join(', ')}`,
            color: '#ffc107'
        };
    } else {
        return {
            level: 'strong',
            message: 'Strong password!',
            color: '#28a745'
        };
    }
}

function validateInput(input) {
    const isValid = input.checkValidity();
    const validationSpan = input.parentNode.querySelector('.validation-message');
    
    input.classList.add('was-validated');
    
    if (isValid) {
        input.style.borderColor = '#28a745';
        if (validationSpan) {
            validationSpan.style.display = 'none';
        }
    } else {
        input.style.borderColor = '#dc3545';
        if (validationSpan) {
            validationSpan.style.display = 'block';
        }
    }
}

function addLoadingStates() {
    const forms = document.querySelectorAll('form');
    
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            const submitBtn = this.querySelector('.auth-btn');
            
            if (submitBtn) {
                submitBtn.classList.add('loading');
                submitBtn.disabled = true;
                
                // Re-enable after 10 seconds as fallback
                setTimeout(() => {
                    submitBtn.classList.remove('loading');
                    submitBtn.disabled = false;
                }, 10000);
            }
        });
    });
}

// Success animation (can be called after successful authentication)
function showSuccessAnimation(message = 'Welcome to Greed Island!') {
    const successOverlay = document.createElement('div');
    successOverlay.className = 'auth-success';
    
    const successContent = document.createElement('div');
    successContent.className = 'auth-success-content';
    
    successContent.innerHTML = `
        <div class="auth-success-icon">
            <i class="fas fa-check-circle"></i>
        </div>
        <h2 style="color: #FFD700; margin-bottom: 1rem;">${message}</h2>
        <p style="font-size: 1.1rem;">Redirecting you now...</p>
    `;
    
    successOverlay.appendChild(successContent);
    document.body.appendChild(successOverlay);
    
    // Trigger animation
    setTimeout(() => {
        successOverlay.classList.add('show');
    }, 100);
    
    // Remove after 3 seconds
    setTimeout(() => {
        successOverlay.classList.remove('show');
        setTimeout(() => {
            document.body.removeChild(successOverlay);
        }, 400);
    }, 3000);
}

// Card hover effects
document.addEventListener('DOMContentLoaded', function() {
    const authCards = document.querySelectorAll('.auth-card');
    
    authCards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-8px) scale(1.02)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });
});

// Keyboard shortcuts
document.addEventListener('keydown', function(e) {
    // Enter key enhancement
    if (e.key === 'Enter' && document.activeElement.classList.contains('auth-input')) {
        e.preventDefault();
        const form = document.activeElement.closest('form');
        const submitBtn = form.querySelector('.auth-btn');
        if (submitBtn) {
            submitBtn.click();
        }
    }
});

// Theme-specific sound effects (optional - commented out)
// function playSound(type) {
//     // Uncomment and add sound files for enhanced experience
//     // const audio = new Audio(`/sounds/${type}.mp3`);
//     // audio.volume = 0.3;
//     // audio.play();
// }

// Export functions for potential external use
window.GreedIslandAuth = {
    showSuccessAnimation,
    validateInput,
    calculatePasswordStrength
};
