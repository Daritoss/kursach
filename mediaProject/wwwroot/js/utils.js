// API Configuration
const API_URL = '/api';

// Storage keys
const STORAGE_KEYS = {
    TOKEN: 'auth_token',
    USER: 'user_data'
};

// Russian text constants
const TEXT = {
    ERROR_SERVER: 'Ошибка сервера',
    LOADING: 'Загрузка...',
    NO_DATA: 'Нет данных',
    STATUS_NEW: 'Новая',
    STATUS_IN_PROGRESS: 'В работе',
    STATUS_UNDER_REVIEW: 'На проверке',
    STATUS_ACCEPTED: 'Принято',
    STATUS_PUBLISHED: 'Опубликовано',
    ROLE_DIRECTOR: 'Руководитель',
    ROLE_PRODUCER: 'Продюсер',
    ROLE_JOURNALIST: 'Журналист',
    ROLE_PHOTOGRAPHER: 'Фотограф',
    ROLE_DESIGNER: 'Дизайнер',
    ROLE_VIDEOGRAPHER: 'Видеограф',
    ROLE_SECTION_PRODUCER: 'Продюсер',
    ROLE_TECHNICAL_ADMIN: 'Технический администратор',
    ROLE_CURATOR: 'Куратор'
};

// Get auth token
function getAuthToken() {
    return localStorage.getItem(STORAGE_KEYS.TOKEN);
}

// Set auth token
function setAuthToken(token) {
    localStorage.setItem(STORAGE_KEYS.TOKEN, token);
}

// Get current user
function getCurrentUser() {
    const userData = localStorage.getItem(STORAGE_KEYS.USER);
    return userData ? JSON.parse(userData) : null;
}

// Set current user
function setCurrentUser(user) {
    localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(user));
}

// Clear auth data
function clearAuth() {
    localStorage.removeItem(STORAGE_KEYS.TOKEN);
    localStorage.removeItem(STORAGE_KEYS.USER);
}

// API Request helper
async function apiRequest(endpoint, options = {}) {
    const token = getAuthToken();
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };

    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    try {
        const response = await fetch(`${API_URL}${endpoint}`, {
            ...options,
            headers
        });

        if (response.status === 401) {
            clearAuth();
            window.location.href = '/';
            return;
        }

        const data = await response.json().catch(() => null);

        if (!response.ok) {
            throw new Error(data?.error || data?.message || TEXT.ERROR_SERVER);
        }

        return data;
    } catch (error) {
        console.error('API Error:', error);
        throw error;
    }
}

// Format date
function formatDate(dateString) {
    if (!dateString) return '';
    const date = new Date(dateString);
    return date.toLocaleDateString('ru-RU', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

// Format date for input
function formatDateForInput(dateString) {
    if (!dateString) return '';
    const date = new Date(dateString);
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${year}-${month}-${day}T${hours}:${minutes}`;
}

// Get status label
function getStatusLabel(status) {
    const labels = {
        'New': TEXT.STATUS_NEW,
        'InProgress': TEXT.STATUS_IN_PROGRESS,
        'UnderReview': TEXT.STATUS_UNDER_REVIEW,
        'Accepted': TEXT.STATUS_ACCEPTED,
        'Published': TEXT.STATUS_PUBLISHED
    };
    return labels[status] || status;
}

// Get status class
function getStatusClass(status) {
    const classes = {
        'New': 'new',
        'InProgress': 'in-progress',
        'UnderReview': 'under-review',
        'Accepted': 'accepted',
        'Published': 'published'
    };
    return classes[status] || '';
}

// Get role label
function getRoleLabel(role) {
    const labels = {
        'Director': TEXT.ROLE_DIRECTOR,
        'Editor': TEXT.ROLE_PRODUCER,
        'Journalist': TEXT.ROLE_JOURNALIST,
        'Photographer': TEXT.ROLE_PHOTOGRAPHER,
        'Designer': TEXT.ROLE_DESIGNER,
        'Videographer': TEXT.ROLE_VIDEOGRAPHER,
        'SectionProducer': TEXT.ROLE_SECTION_PRODUCER,
        'TechnicalAdmin': TEXT.ROLE_TECHNICAL_ADMIN,
        'Curator': TEXT.ROLE_CURATOR
    };
    return labels[role] || role;
}

// Show error
function showError(message, elementId = 'errorMessage') {
    const errorElement = document.getElementById(elementId);
    if (errorElement) {
        errorElement.textContent = message;
        errorElement.classList.add('active');
        setTimeout(() => {
            errorElement.classList.remove('active');
        }, 5000);
    }
}

// Show loading
function showLoading(container) {
    container.innerHTML = `
        <div class="loading">
            <i class="fas fa-spinner"></i>
            <p>${TEXT.LOADING}</p>
        </div>
    `;
}

// Show empty state
function showEmptyState(container, message = TEXT.NO_DATA) {
    container.innerHTML = `
        <div class="empty-state">
            <i class="fas fa-inbox"></i>
            <h3>${message}</h3>
        </div>
    `;
}

// Get file icon
function getFileIcon(filename) {
    const ext = filename.split('.').pop().toLowerCase();
    const icons = {
        'pdf': 'fa-file-pdf',
        'doc': 'fa-file-word',
        'docx': 'fa-file-word',
        'jpg': 'fa-file-image',
        'jpeg': 'fa-file-image',
        'png': 'fa-file-image',
        'mp4': 'fa-file-video',
        'avi': 'fa-file-video'
    };
    return icons[ext] || 'fa-file';
}

// Format file size
function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
}

// Check if deadline is near or overdue
function checkDeadline(deadline) {
    const now = new Date();
    const deadlineDate = new Date(deadline);
    const diffTime = deadlineDate - now;
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

    if (diffDays < 0) return 'overdue';
    if (diffDays <= 2) return 'soon';
    return 'ok';
}

// Check auth
function checkAuth() {
    const user = getCurrentUser();
    if (!user) {
        window.location.href = '/';
        return false;
    }
    return true;
}

// Logout
function initLogout() {
    const logoutBtn = document.getElementById('logoutBtn');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', () => {
            clearAuth();
            window.location.href = '/';
        });
    }
}

// Show page
function showPage(pageId) {
    const pages = document.querySelectorAll('.page');
    pages.forEach(page => {
        page.classList.remove('active');
    });
    
    const targetPage = document.getElementById(pageId);
    if (targetPage) {
        targetPage.classList.add('active');
    }
}

// Update page title
function updatePageTitle(title) {
    const pageTitle = document.getElementById('pageTitle');
    if (pageTitle) {
        pageTitle.textContent = title;
    }
}

// Initialize file upload
function initFileUpload(areaId, inputId, listId) {
    const uploadArea = document.getElementById(areaId);
    const fileInput = document.getElementById(inputId);
    const filesList = document.getElementById(listId);

    if (!uploadArea || !fileInput) return;

    uploadArea.addEventListener('click', () => fileInput.click());

    uploadArea.addEventListener('dragover', (e) => {
        e.preventDefault();
        uploadArea.classList.add('dragover');
    });

    uploadArea.addEventListener('dragleave', () => {
        uploadArea.classList.remove('dragover');
    });

    uploadArea.addEventListener('drop', (e) => {
        e.preventDefault();
        uploadArea.classList.remove('dragover');
        fileInput.files = e.dataTransfer.files;
        displayFiles(fileInput.files, filesList);
    });

    fileInput.addEventListener('change', () => {
        displayFiles(fileInput.files, filesList);
    });
}

// Display files
function displayFiles(files, container) {
    if (!container || files.length === 0) return;

    container.innerHTML = Array.from(files).map(file => `
        <div class="file-item">
            <i class="fas ${getFileIcon(file.name)}"></i>
            <span class="file-name">${file.name}</span>
            <span class="file-size">${formatFileSize(file.size)}</span>
        </div>
    `).join('');
}

// Mock data for development
function getMockTasks() {
    return [
        {
            id: 1,
            title: 'Репортаж о студентах',
            description: 'Сделать репортаж о студентах новых и старых факультетов университета на 2024 год. Необходимо собрать отзывы.',
            status: 'New',
            deadline: '2026-02-07T10:00:00',
            producerId: 2,
            producerName: 'Петров П.П.',
            createdAt: '2026-02-07T10:56:00'
        },
        {
            id: 2,
            title: 'Материал о встрече студентов',
            description: 'Найти материал о состоявшейся встрече студентов института. Необходимо добавить фотографии и описание каждой персоны.',
            status: 'InProgress',
            deadline: '2026-02-04T10:00:00',
            producerId: 2,
            producerName: 'Петров П.П.',
            createdAt: '2026-02-04T10:56:00'
        },
        {
            id: 3,
            title: 'Статья о совместных мероприятиях',
            description: 'Написать материалы о совместных мероприятиях разных вузов. Статья будет в сотрудничестве с кафедрой по организации.',
            status: 'UnderReview',
            deadline: '2026-01-31T10:00:00',
            producerId: 3,
            producerName: 'Сидоров С.С.',
            createdAt: '2026-01-31T10:56:00'
        }
    ];
}

function getMockUsers() {
    return [
        { id: 1, name: 'Иванов Иван Иванович', role: 'Director', email: 'director@spbpu.ru' },
        { id: 2, name: 'Петров Петр Петрович', role: 'SectionProducer', email: 'producer@spbpu.ru' },
        { id: 3, name: 'Сидоров Сидор Сидорович', role: 'Journalist', email: 'journalist@spbpu.ru' },
        { id: 4, name: 'Николаев Петр Сергеевич', role: 'Designer', email: 'designer@spbpu.ru' },
        { id: 5, name: 'Смирнова Анастасия Дмитриевна', role: 'Photographer', email: 'photo@spbpu.ru' },
        { id: 6, name: 'Васильев Алексей Викторович', role: 'Videographer', email: 'video@spbpu.ru' }
    ];
}
