// Worker dashboard functionality
let currentTasks = [];

const WORKER_TEXT = {
    ERROR_LOAD_TASKS: 'Ошибка загрузки задач',
    NO_TASKS: 'Нет задач'
};

document.addEventListener('DOMContentLoaded', () => {
    if (!checkAuth()) return;

    const user = getCurrentUser();
    const workerRoles = ['Journalist', 'Designer', 'Photographer', 'Videographer'];
    
    if (!workerRoles.includes(user.role)) {
        window.location.href = '/';
        return;
    }

    const userName = document.getElementById('userName');
    if (userName) {
        userName.textContent = user.fullName || 'Исполнитель';
    }

    initLogout();
    loadMyTasks();
});

async function loadMyTasks() {
    const tasksList = document.getElementById('tasksList');
    showLoading(tasksList);

    try {
        currentTasks = await apiRequest('/tasks/my') || [];
        displayTasks(currentTasks);
    } catch (error) {
        showError(WORKER_TEXT.ERROR_LOAD_TASKS);
        console.error(error);
    }
}

function displayTasks(tasks) {
    const tasksList = document.getElementById('tasksList');
    
    if (tasks.length === 0) {
        showEmptyState(tasksList, WORKER_TEXT.NO_TASKS);
        return;
    }

    tasksList.innerHTML = tasks.map(task => `
        <div class="task-card" onclick="showTaskModal(${task.id})" style="cursor: pointer;">
            <div class="task-card-header">
                <div>
                    <h3>${task.title}</h3>
                    <span class="task-status ${getStatusClass(task.status)}">
                        ${getStatusLabel(task.status)}
                    </span>
                </div>
            </div>
            <div class="task-card-body">
                ${task.description}
            </div>
            <div class="task-card-footer">
                <div class="task-deadline ${checkDeadline(task.deadline) === 'overdue' ? 'overdue' : ''}">
                    <i class="fas fa-clock"></i>
                    ${formatDate(task.deadline)}
                </div>
                <div class="task-assignee">
                    <i class="fas fa-user"></i>
                    ${task.producerName || task.sectionName || 'Проект'}
                </div>
            </div>
        </div>
    `).join('');
}

function showTaskModal(taskId) {
    const task = currentTasks.find(t => t.id === taskId);
    if (!task) return;

    const modal = document.getElementById('taskModal');
    const modalTitle = document.getElementById('modalTaskTitle');
    const modalBody = modal.querySelector('.modal-body');

    modalTitle.textContent = task.title;

    modalBody.innerHTML = `
        <div class="task-details-grid">
            <div class="task-section">
                <h3><i class="fas fa-info-circle"></i> Техническое задание</h3>
                <p style="color: var(--text-secondary); line-height: 1.8; margin-bottom: 16px;">${task.description}</p>
                <div class="task-meta">
                    <div><strong>Дедлайн:</strong> <span style="color: ${checkDeadline(task.deadline) === 'overdue' ? 'var(--danger)' : 'var(--text-primary)'}">${formatDate(task.deadline)}</span></div>
                    <div><strong>Статус:</strong> <span class="task-status ${getStatusClass(task.status)}">${getStatusLabel(task.status)}</span></div>
                    <div><strong>Продюсер:</strong> ${task.producerName || '-'}</div>
                </div>
            </div>

            <div class="task-section">
                <h3><i class="fas fa-paperclip"></i> Материалы задачи</h3>
                <p style="color: var(--text-secondary); text-align: center; padding: 20px;">Нет прикрепленных файлов</p>
            </div>

            <div class="task-section">
                <h3><i class="fas fa-upload"></i> Загрузить результаты</h3>
                <div class="file-upload-area" onclick="document.getElementById('uploadResults').click()" style="cursor: pointer;">
                    <i class="fas fa-cloud-upload-alt"></i>
                    <p>Перетащите файлы или нажмите для выбора</p>
                    <input type="file" id="uploadResults" multiple hidden>
                </div>
            </div>

            <div class="task-section full-width">
                <h3><i class="fas fa-tasks"></i> Управление статусом</h3>
                <div class="status-actions">
                    <button class="btn btn-primary" onclick="startWork(${task.id})">
                        <i class="fas fa-play"></i> Начать работу
                    </button>
                    <button class="btn btn-success" onclick="submitReview(${task.id})">
                        <i class="fas fa-check"></i> Сдать на проверку
                    </button>
                    <button class="btn btn-secondary" onclick="closeModal()">
                        <i class="fas fa-times"></i> Закрыть
                    </button>
                </div>
            </div>
        </div>
    `;

    modal.style.display = 'flex';
    modal.classList.add('active');

    const closeBtn = modal.querySelector('.modal-close');
    closeBtn.onclick = closeModal;
    
    modal.onclick = (e) => {
        if (e.target === modal) closeModal();
    };
}

function closeModal() {
    const modal = document.getElementById('taskModal');
    modal.style.display = 'none';
    modal.classList.remove('active');
}

function startWork(taskId) {
    updateTaskStatus(taskId, 'InProgress');
}

function submitReview(taskId) {
    updateTaskStatus(taskId, 'UnderReview');
}

const TASK_STATUS_TO_VALUE = {
    New: 0,
    InProgress: 1,
    UnderReview: 2,
    Accepted: 3,
    Published: 4
};

async function updateTaskStatus(taskId, statusName) {
    try {
        await apiRequest(`/tasks/${taskId}/status`, {
            method: 'PATCH',
            body: JSON.stringify({ status: TASK_STATUS_TO_VALUE[statusName] })
        });

        await loadMyTasks();
        closeModal();
    } catch (error) {
        showError(error?.message || 'Ошибка изменения статуса');
        console.error(error);
    }
}
