// Login functionality
document.addEventListener('DOMContentLoaded', () => {
    const loginForm = document.getElementById('loginForm');

    // Check if already logged in
    const token = getAuthToken();
    const user = getCurrentUser();
    if (token && user) {
        redirectToRole(user.role);
        return;
    }

    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;
        const errorMessage = document.getElementById('errorMessage');

        try {
            const auth = await apiRequest('/users/login', {
                method: 'POST',
                body: JSON.stringify({
                    login: username,
                    password
                })
            });

            if (!auth?.token || !auth?.role) {
                throw new Error('Некорректный ответ сервера');
            }

            setAuthToken(auth.token);
            setCurrentUser({
                id: auth.userId,
                fullName: auth.userName,
                role: auth.role
            });

            redirectToRole(auth.role);
        } catch (error) {
            const message = error?.message || 'Неверный логин или пароль';
            errorMessage.textContent = message;
            errorMessage.classList.add('active');
        }
    });
});

function redirectToRole(role) {
    const pages = {
        'Director': 'director.html',
        'Editor': 'producer.html',
        'SectionProducer': 'producer.html',
        'Journalist': 'worker.html',
        'Designer': 'worker.html',
        'Photographer': 'worker.html',
        'Videographer': 'worker.html'
    };
    
    window.location.href = pages[role] || 'worker.html';
}
