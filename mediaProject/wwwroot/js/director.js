// Director dashboard functionality
let currentTasks = [];
let currentUsers = [];

const DIRECTOR_TEXT = {
    ERROR_LOAD_TASKS: 'Ошибка загрузки задач',
    ERROR_LOAD_USERS: 'Ошибка загрузки пользователей',
    ERROR_LOAD_PRODUCERS: 'Ошибка загрузки продюсеров',
    NO_TASKS: 'Нет задач',
    NO_USERS: 'Нет пользователей',
    SELECT_PRODUCER: 'Выберите продюсера',
    NO_SECTION: 'Без раздела',
    TASKS_COUNT: 'задач',
    TASK_CREATED: 'Задача успешно создана',
    TASK_UPDATED: 'Задача успешно обновлена',
    TASK_DELETED: 'Задача успешно удалена',
    EMPLOYEE_UPDATED: 'Данные сотрудника обновлены',
    EMPLOYEE_DELETED: 'Сотрудник удален',
    REPORT_DOWNLOADED: 'Отчет сохранен в TXT',
    ERROR_CREATE_TASK: 'Ошибка создания задачи',
    ERROR_UPDATE_TASK: 'Ошибка обновления задачи',
    ERROR_DELETE_TASK: 'Ошибка удаления задачи',
    EMPLOYEE_CREATED: 'Сотрудник успешно добавлен',
    ERROR_CREATE_EMPLOYEE: 'Ошибка добавления сотрудника',
    ERROR_UPDATE_EMPLOYEE: 'Ошибка обновления сотрудника',
    ERROR_DELETE_EMPLOYEE: 'Ошибка удаления сотрудника'
};

const TASK_STATUS_TO_VALUE = {
    New: 0,
    InProgress: 1,
    UnderReview: 2,
    Accepted: 3,
    Published: 4
};

document.addEventListener('DOMContentLoaded', async () => {
    if (!checkAuth()) return;

    const user = getCurrentUser();
    if (user.role !== 'Director') {
        window.location.href = '/';
        return;
    }

    initLogout();
    initNavigation();
    initFileUpload('fileUploadArea', 'taskFiles', 'filesList');

    document.getElementById('newTaskBtn').addEventListener('click', () => showPage('createTaskPage'));
    document.getElementById('cancelTaskBtn').addEventListener('click', () => showPage('tasksPage'));
    document.getElementById('createTaskForm').addEventListener('submit', handleCreateTask);
    document.getElementById('searchTasks').addEventListener('input', filterTasks);
    document.getElementById('statusFilter').addEventListener('change', filterTasks);
    document.getElementById('createEmployeeForm').addEventListener('submit', handleCreateEmployee);
    const downloadReportBtn = document.getElementById('downloadReportTxtBtn');
    if (downloadReportBtn) {
        downloadReportBtn.addEventListener('click', downloadReportTxt);
    }

    await Promise.all([loadUsers(), loadTasks(), loadSections()]);
    await loadProducers();
});

function setActiveNav(page) {
    const navItems = document.querySelectorAll('.nav-item');
    navItems.forEach(item => {
        const isActive = item.getAttribute('data-page') === page;
        item.classList.toggle('active', isActive);
    });
}

async function refreshTasksSafely() {
    try {
        await loadTasks();
    } catch (error) {
        console.error('Refresh tasks failed:', error);
    }
}

function openTasksPageWithNotification(message) {
    showPage('tasksPage');
    setActiveNav('tasks');
    updatePageTitle('Задачи');

    const searchInput = document.getElementById('searchTasks');
    const statusFilter = document.getElementById('statusFilter');
    if (searchInput) searchInput.value = '';
    if (statusFilter) statusFilter.value = '';

    displayTasks(currentTasks);
    loadReports();
    showError(message, 'tasksMessage');
}

function initNavigation() {
    const navItems = document.querySelectorAll('.nav-item');
    navItems.forEach(item => {
        item.addEventListener('click', async (e) => {
            e.preventDefault();
            const page = item.getAttribute('data-page');

            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');

            showPage(page + 'Page');
            updatePageTitle(item.textContent.trim());

            if (page === 'tasks') {
                await loadTasks();
            }
            if (page === 'users') {
                await loadUsers();
            }
            if (page === 'reports') {
                await loadTasks();
                loadReports();
            }
        });
    });
}

async function loadTasks() {
    const tasksList = document.getElementById('tasksList');
    showLoading(tasksList);

    try {
        currentTasks = await apiRequest('/tasks') || [];
        displayTasks(currentTasks);
        loadReports();
    } catch (error) {
        showError(DIRECTOR_TEXT.ERROR_LOAD_TASKS);
        console.error(error);
    }
}

function displayTasks(tasks) {
    const tasksList = document.getElementById('tasksList');
    if (tasks.length === 0) {
        showEmptyState(tasksList, DIRECTOR_TEXT.NO_TASKS);
        return;
    }

    tasksList.innerHTML = tasks.map(task => `
        <div class="task-card" onclick="showTaskDetails(${task.id})" style="cursor: pointer;">
            <div class="task-card-header">
                <div>
                    <h3>${task.title}</h3>
                    <span class="task-status ${getStatusClass(task.status)}">${getStatusLabel(task.status)}</span>
                </div>
            </div>
            <div class="task-card-body">${task.description}</div>
            <div class="task-card-footer">
                <div class="task-deadline ${checkDeadline(task.deadline) === 'overdue' ? 'overdue' : ''}">
                    <i class="fas fa-clock"></i>
                    ${formatDate(task.deadline)}
                </div>
                <div class="task-assignee">
                    <i class="fas fa-user"></i>
                    ${task.assigneeName || 'Не назначен'}
                </div>
            </div>
        </div>
    `).join('');
}

function filterTasks() {
    const searchTerm = document.getElementById('searchTasks').value.toLowerCase();
    const statusFilter = document.getElementById('statusFilter').value;

    let filtered = [...currentTasks];

    if (searchTerm) {
        filtered = filtered.filter(task =>
            task.title.toLowerCase().includes(searchTerm)
            || task.description.toLowerCase().includes(searchTerm)
        );
    }

    if (statusFilter) {
        filtered = filtered.filter(task => task.status === statusFilter);
    }

    displayTasks(filtered);
}

async function loadUsers() {
    const usersList = document.getElementById('usersList');
    showLoading(usersList);

    try {
        currentUsers = await apiRequest('/users') || [];
        displayUsers(currentUsers);
    } catch (error) {
        showError(DIRECTOR_TEXT.ERROR_LOAD_USERS);
        console.error(error);
    }
}

function displayUsers(users) {
    const activeUsers = users.filter(user => user.isActive !== false);
    const usersList = document.getElementById('usersList');
    if (activeUsers.length === 0) {
        showEmptyState(usersList, DIRECTOR_TEXT.NO_USERS);
        return;
    }

    usersList.innerHTML = activeUsers.map(user => {
        const tasksCount = currentTasks.filter(task => task.assigneeId === user.id).length;
        return `
            <div class="user-card" onclick="showUserDetails(${user.id})" style="cursor: pointer;">
                <div class="user-avatar">
                    <i class="fas fa-user"></i>
                </div>
                <h3>${user.fullName}</h3>
                <p class="user-role">${getRoleLabel(user.role)}</p>
                <span class="user-badge">${tasksCount} ${DIRECTOR_TEXT.TASKS_COUNT}</span>
            </div>
        `;
    }).join('');
}

async function loadProducers() {
    try {
        const users = currentUsers.length ? currentUsers : (await apiRequest('/users')) || [];
        const producers = users.filter(u => u.role === 'SectionProducer' || u.role === 'Director');

        const select = document.getElementById('taskProducer');
        select.innerHTML = `<option value="">${DIRECTOR_TEXT.SELECT_PRODUCER}</option>`
            + producers.map(p => `<option value="${p.id}">${p.fullName}</option>`).join('');
    } catch (error) {
        console.error(DIRECTOR_TEXT.ERROR_LOAD_PRODUCERS, error);
    }
}

async function loadSections() {
    try {
        const select = document.getElementById('taskSection');
        const sections = await apiRequest('/sections') || [];

        if (sections.length === 0) {
            select.innerHTML = `<option value="">${DIRECTOR_TEXT.NO_SECTION}</option>`;
            return;
        }

        select.innerHTML = sections.map(section => `<option value="${section.id}">${section.name}</option>`).join('');
    } catch (error) {
        console.error('Error loading sections', error);
    }
}

function loadReports() {
    const completedStatuses = ['Accepted', 'Published'];
    const activeStatuses = ['New', 'InProgress', 'UnderReview'];
    const stats = {
        total: currentTasks.length,
        active: currentTasks.filter(t => activeStatuses.includes(t.status)).length,
        completed: currentTasks.filter(t => completedStatuses.includes(t.status)).length,
        overdue: currentTasks.filter(t => !completedStatuses.includes(t.status) && checkDeadline(t.deadline) === 'overdue').length
    };

    document.getElementById('totalTasks').textContent = stats.total;
    document.getElementById('activeTasks').textContent = stats.active;
    document.getElementById('completedTasks').textContent = stats.completed;
    document.getElementById('overdueTasks').textContent = stats.overdue;
}

function getReportMetrics() {
    const completedStatuses = ['Accepted', 'Published'];
    const activeStatuses = ['New', 'InProgress', 'UnderReview'];

    return {
        total: currentTasks.length,
        active: currentTasks.filter(t => activeStatuses.includes(t.status)).length,
        completed: currentTasks.filter(t => completedStatuses.includes(t.status)).length,
        overdue: currentTasks.filter(t => !completedStatuses.includes(t.status) && checkDeadline(t.deadline) === 'overdue').length,
        byStatus: {
            New: currentTasks.filter(t => t.status === 'New').length,
            InProgress: currentTasks.filter(t => t.status === 'InProgress').length,
            UnderReview: currentTasks.filter(t => t.status === 'UnderReview').length,
            Accepted: currentTasks.filter(t => t.status === 'Accepted').length,
            Published: currentTasks.filter(t => t.status === 'Published').length
        }
    };
}

function downloadReportTxt() {
    const metrics = getReportMetrics();
    const now = new Date();
    const generatedAt = now.toLocaleString('ru-RU');

    const tasksByStatus = {
        New: currentTasks.filter(t => t.status === 'New'),
        InProgress: currentTasks.filter(t => t.status === 'InProgress'),
        UnderReview: currentTasks.filter(t => t.status === 'UnderReview'),
        Accepted: currentTasks.filter(t => t.status === 'Accepted'),
        Published: currentTasks.filter(t => t.status === 'Published')
    };

    const statusOrder = ['New', 'InProgress', 'UnderReview', 'Accepted', 'Published'];

    const tasksByStatusText = statusOrder
        .map(status => {
            const tasks = tasksByStatus[status];
            const header = `${getStatusLabel(status)} (${tasks.length})`;

            if (tasks.length === 0) {
                return `${header}\n  - Нет задач`;
            }

            const lines = tasks.map(task => {
                const assignee = task.assigneeName || 'Не назначен';
                return `  - [${task.id}] ${task.title} | Исполнитель: ${assignee} | Дедлайн: ${formatDate(task.deadline)}`;
            });

            return `${header}\n${lines.join('\n')}`;
        })
        .join('\n\n');

    const content = [
        'Отчет по метрикам задач',
        `Дата формирования: ${generatedAt}`,
        '',
        'Основные показатели:',
        `- Всего задач: ${metrics.total}`,
        `- Активных задач: ${metrics.active}`,
        `- Завершенных задач: ${metrics.completed}`,
        `- Просроченных задач: ${metrics.overdue}`,
        '',
        'Детализация по статусам:',
        `- Новые: ${metrics.byStatus.New}`,
        `- В работе: ${metrics.byStatus.InProgress}`,
        `- На проверке: ${metrics.byStatus.UnderReview}`,
        `- Принято: ${metrics.byStatus.Accepted}`,
        `- Опубликовано: ${metrics.byStatus.Published}`,
        '',
        'Перечень задач по статусам:',
        tasksByStatusText
    ].join('\n');

    const blob = new Blob([content], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    const timestamp = now.toISOString().replace(/[:.]/g, '-');

    link.href = url;
    link.download = `report-${timestamp}.txt`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);

    showError(DIRECTOR_TEXT.REPORT_DOWNLOADED, 'reportsMessage');
}

function showTaskDetails(taskId) {
    const task = currentTasks.find(t => t.id === taskId);
    if (!task) return;

    const modal = document.getElementById('taskModal');
    document.getElementById('modalTaskTitle').textContent = task.title;
    document.getElementById('modalTaskBody').innerHTML = `
        <div class="task-details">
            <div style="margin-bottom: 24px;">
                <h3><i class="fas fa-info-circle"></i> Описание задачи</h3>
                <p style="color: var(--text-secondary); line-height: 1.8;">${task.description}</p>
            </div>

            <div class="task-meta">
                <div><strong>Статус:</strong> <span class="task-status ${getStatusClass(task.status)}">${getStatusLabel(task.status)}</span></div>
                <div><strong>Исполнитель:</strong> ${task.assigneeName || 'Не назначен'}</div>
                <div><strong>Дедлайн:</strong> <span style="color: ${checkDeadline(task.deadline) === 'overdue' ? 'var(--danger)' : 'var(--text-primary)'}">${formatDate(task.deadline)}</span></div>
                <div><strong>Создано:</strong> ${formatDate(task.createdAt)}</div>
            </div>

            <div style="margin-top: 24px;">
                <h3><i class="fas fa-tasks"></i> Действия</h3>
                <div class="action-buttons">
                    <button class="btn btn-primary" onclick="startEditTask(${task.id})">
                        <i class="fas fa-edit"></i> Редактировать
                    </button>
                    <button class="btn btn-danger" onclick="deleteTask(${task.id})">
                        <i class="fas fa-trash"></i> Удалить
                    </button>
                </div>
            </div>
        </div>
    `;

    openModal(modal);
}

function startEditTask(taskId) {
    const task = currentTasks.find(t => t.id === taskId);
    if (!task) return;

    const modalBody = document.getElementById('modalTaskBody');
    modalBody.innerHTML = `
        <div class="task-details">
            <div style="margin-bottom: 16px; display: flex; justify-content: space-between; align-items: center;">
                <h3><i class="fas fa-edit"></i> Редактирование задачи</h3>
                <button class="btn btn-secondary" onclick="showTaskDetails(${task.id})">Назад</button>
            </div>

            <div class="form-group" style="margin-bottom: 16px;">
                <label for="editTaskTitle">Название</label>
                <input type="text" id="editTaskTitle" class="search-input">
            </div>

            <div class="form-group" style="margin-bottom: 16px;">
                <label for="editTaskDescription">Описание</label>
                <textarea id="editTaskDescription" rows="5" class="search-input"></textarea>
            </div>

            <div class="form-row" style="display: grid; grid-template-columns: 1fr 1fr; gap: 12px; margin-bottom: 16px;">
                <div class="form-group">
                    <label for="editTaskDeadline">Дедлайн</label>
                    <input type="datetime-local" id="editTaskDeadline" class="search-input">
                </div>
                <div class="form-group">
                    <label for="editTaskStatus">Статус</label>
                    <select id="editTaskStatus" class="filter-select">
                        <option value="New">Новая</option>
                        <option value="InProgress">В работе</option>
                        <option value="UnderReview">На проверке</option>
                        <option value="Accepted">Принято</option>
                        <option value="Published">Опубликовано</option>
                    </select>
                </div>
            </div>

            <div class="form-group" style="margin-bottom: 20px;">
                <label for="editTaskAssignee">Исполнитель</label>
                <select id="editTaskAssignee" class="filter-select"></select>
            </div>

            <div class="action-buttons">
                <button class="btn btn-primary" onclick="submitTaskEdit(${task.id})">
                    <i class="fas fa-save"></i> Сохранить изменения
                </button>
                <button class="btn btn-secondary" onclick="showTaskDetails(${task.id})">Отмена</button>
            </div>
        </div>
    `;

    document.getElementById('editTaskTitle').value = task.title || '';
    document.getElementById('editTaskDescription').value = task.description || '';
    document.getElementById('editTaskDeadline').value = formatDateForInput(task.deadline);
    document.getElementById('editTaskStatus').value = task.status;

    const assigneeSelect = document.getElementById('editTaskAssignee');
    const assignees = currentUsers.filter(u => u.isActive !== false);
    assigneeSelect.innerHTML = assignees
        .map(u => `<option value="${u.id}">${u.fullName}</option>`)
        .join('');

    if (task.assigneeId) {
        assigneeSelect.value = String(task.assigneeId);
    }
}

function showUserDetails(userId) {
    const user = currentUsers.find(u => u.id === userId);
    if (!user) return;

    const userTasks = currentTasks.filter(t => t.assigneeId === userId);
    const completedStatuses = ['Accepted', 'Published'];
    const completedTasks = userTasks.filter(t => completedStatuses.includes(t.status));
    const activeTasks = userTasks.filter(t => !completedStatuses.includes(t.status));
    const modal = document.getElementById('userModal');
    document.getElementById('modalUserName').textContent = user.fullName;
    document.getElementById('modalUserBody').innerHTML = `
        <div class="task-details">
            <div style="text-align: center; margin-bottom: 24px;">
                <div class="user-avatar" style="width: 100px; height: 100px; font-size: 48px; margin: 0 auto 16px;">
                    <i class="fas fa-user"></i>
                </div>
                <h3 style="color: var(--text-primary); margin-bottom: 8px;">${user.fullName}</h3>
                <p style="color: var(--text-secondary); margin-bottom: 16px;">${getRoleLabel(user.role)}</p>
            </div>

            <div class="task-meta">
                <div><strong>Email:</strong> ${user.email || '-'}</div>
                <div><strong>Логин:</strong> ${user.login || '-'}</div>
                <div><strong>Роль:</strong> ${getRoleLabel(user.role)}</div>
                <div><strong>Активных задач:</strong> ${activeTasks.length}</div>
                <div><strong>Завершенных задач:</strong> ${completedTasks.length}</div>
            </div>

            <div style="margin-top: 24px;">
                <h3><i class="fas fa-user-cog"></i> Управление сотрудником</h3>
                <div class="action-buttons">
                    <button class="btn btn-primary" onclick="editEmployee(${user.id})">
                        <i class="fas fa-key"></i> Логин / пароль
                    </button>
                    <button class="btn btn-danger" onclick="deleteEmployee(${user.id})">
                        <i class="fas fa-user-times"></i> Удалить
                    </button>
                </div>
            </div>
        </div>
    `;

    openModal(modal);
}

async function editEmployee(userId) {
    const user = currentUsers.find(u => u.id === userId);
    if (!user) return;

    const newLogin = prompt('Новый логин сотрудника:', user.login || '');
    if (newLogin === null) return;

    const newPassword = prompt('Новый пароль (оставьте пустым, чтобы не менять):', '');
    if (newPassword === null) return;

    try {
        await apiRequest(`/users/${userId}/credentials`, {
            method: 'PUT',
            body: JSON.stringify({
                login: newLogin.trim(),
                password: newPassword.trim() || null
            })
        });

        await loadUsers();
        showUserDetails(userId);
        showError(DIRECTOR_TEXT.EMPLOYEE_UPDATED, 'employeeMessage');
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_UPDATE_EMPLOYEE, 'employeeMessage');
        console.error(error);
    }
}

async function deleteEmployee(userId) {
    if (!confirm('Удалить сотрудника?')) return;

    try {
        await apiRequest(`/users/${userId}`, { method: 'DELETE' });
        closeModal(document.getElementById('userModal'));
        await loadUsers();
        await loadProducers();
        showError(DIRECTOR_TEXT.EMPLOYEE_DELETED, 'employeeMessage');
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_DELETE_EMPLOYEE, 'employeeMessage');
        console.error(error);
    }
}

function openModal(modal) {
    modal.style.display = 'flex';
    modal.classList.add('active');

    const closeBtn = modal.querySelector('.modal-close');
    closeBtn.onclick = () => closeModal(modal);
    modal.onclick = (e) => {
        if (e.target === modal) {
            closeModal(modal);
        }
    };
}

function closeModal(modal) {
    modal.style.display = 'none';
    modal.classList.remove('active');
}

async function handleCreateEmployee(e) {
    e.preventDefault();

    const payload = {
        fullName: document.getElementById('employeeFullName').value.trim(),
        role: document.getElementById('employeeRole').value,
        login: document.getElementById('employeeLogin').value.trim(),
        password: document.getElementById('employeePassword').value
    };

    try {
        await apiRequest('/users/employees', {
            method: 'POST',
            body: JSON.stringify(payload)
        });

        showError(DIRECTOR_TEXT.EMPLOYEE_CREATED, 'employeeMessage');
        document.getElementById('createEmployeeForm').reset();
        await loadUsers();
        await loadProducers();
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_CREATE_EMPLOYEE, 'employeeMessage');
        console.error(error);
    }
}

async function submitTaskEdit(taskId) {
    const task = currentTasks.find(t => t.id === taskId);
    if (!task) return;

    const newTitle = document.getElementById('editTaskTitle').value.trim();
    const newDescription = document.getElementById('editTaskDescription').value.trim();
    const newDeadline = document.getElementById('editTaskDeadline').value;
    const newStatus = document.getElementById('editTaskStatus').value;
    const newAssigneeId = parseInt(document.getElementById('editTaskAssignee').value, 10);

    if (!newTitle || !newDescription || !newDeadline || Number.isNaN(newAssigneeId)) {
        showError('Заполните все поля редактирования', 'taskMessage');
        return;
    }

    try {
        await apiRequest(`/tasks/${taskId}`, {
            method: 'PUT',
            body: JSON.stringify({
                title: newTitle,
                description: newDescription,
                deadline: newDeadline
            })
        });

        if (task.assigneeId !== newAssigneeId) {
            await apiRequest(`/tasks/${taskId}/assign`, {
                method: 'POST',
                body: JSON.stringify({ assigneeId: newAssigneeId })
            });
        }

        if (task.status !== newStatus) {
            const statusValue = TASK_STATUS_TO_VALUE[newStatus];
            await apiRequest(`/tasks/${taskId}/status`, {
                method: 'PATCH',
                body: JSON.stringify({ status: statusValue })
            });
        }

        closeModal(document.getElementById('taskModal'));
        openTasksPageWithNotification(DIRECTOR_TEXT.TASK_UPDATED);
        await refreshTasksSafely();
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_UPDATE_TASK, 'tasksMessage');
        console.error(error);
    }
}

async function deleteTask(taskId) {
    if (!confirm('Вы уверены, что хотите удалить эту задачу?')) return;

    try {
        await apiRequest(`/tasks/${taskId}`, { method: 'DELETE' });
        closeModal(document.getElementById('taskModal'));
        await loadTasks();
        showError(DIRECTOR_TEXT.TASK_DELETED, 'taskMessage');
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_DELETE_TASK, 'taskMessage');
        console.error(error);
    }
}

async function handleCreateTask(e) {
    e.preventDefault();

    const assigneeValue = document.getElementById('taskProducer').value;
    const sectionValue = document.getElementById('taskSection').value;

    if (!assigneeValue || !sectionValue) {
        showError('Выберите исполнителя и рубрику', 'taskMessage');
        return;
    }

    const formData = {
        title: document.getElementById('taskTitle').value.trim(),
        description: document.getElementById('taskDescription').value.trim(),
        assigneeId: parseInt(assigneeValue, 10),
        deadline: document.getElementById('taskDeadline').value,
        sectionId: parseInt(sectionValue, 10)
    };

    try {
        await apiRequest('/tasks', {
            method: 'POST',
            body: JSON.stringify(formData)
        });

        document.getElementById('createTaskForm').reset();
        openTasksPageWithNotification(DIRECTOR_TEXT.TASK_CREATED);
        await refreshTasksSafely();
    } catch (error) {
        showError(error?.message || DIRECTOR_TEXT.ERROR_CREATE_TASK, 'taskMessage');
        console.error(error);
    }
}
