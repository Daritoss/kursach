// Producer dashboard functionality
let allTasks = [];
let allEmployees = [];
let producerProjects = [];
let selectedProjectId = null;
let currentTaskId = null;

const PRODUCER_TEXT = {
    ERROR_LOAD_TASKS: 'Ошибка загрузки задач',
    ERROR_LOAD_PROJECTS: 'Ошибка загрузки проектов',
    ERROR_LOAD_TEAM: 'Ошибка загрузки команды',
    NO_TASKS: 'Нет задач в этом проекте',
    NO_PROJECTS: 'Нет назначенных проектов',
    TEAM_SAVED: 'Команда по задаче сохранена',
    TEAM_UPDATED: 'Команда обновлена',
    PRIMARY_ASSIGNEE_UPDATED: 'Основной исполнитель обновлен'
};

document.addEventListener('DOMContentLoaded', async () => {
    if (!checkAuth()) return;

    const user = getCurrentUser();
    if (user.role !== 'SectionProducer' && user.role !== 'Editor') {
        window.location.href = '/';
        return;
    }

    const userName = document.getElementById('userName');
    if (userName) {
        userName.textContent = user.fullName || 'Продюсер';
    }

    initLogout();
    initNavigation();

    try {
        await loadEmployees();
        await loadProjectsAndTasks();
        await loadTeam();
        renderProjects();
        renderTasksBySelectedProject();
    } catch (error) {
        showError(error?.message || PRODUCER_TEXT.ERROR_LOAD_PROJECTS, 'producerMessage');
        console.error(error);
    }
});

function initNavigation() {
    const navItems = document.querySelectorAll('.nav-item');
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            const page = item.getAttribute('data-page');

            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');

            showPage(page + 'Page');
            updatePageTitle(item.textContent.trim());
        });
    });
}

async function loadProjectsAndTasks() {
    const user = getCurrentUser();
    const [sections, myTasks] = await Promise.all([
        apiRequest('/sections'),
        apiRequest('/tasks/my')
    ]);

    const ownedProjects = (sections || []).filter(s => s.producerId === user.id);
    const taskProjects = (myTasks || [])
        .map(t => ({
            id: t.sectionId,
            name: t.sectionName || `Проект #${t.sectionId}`,
            description: 'Проект с назначенными вам задачами',
            producerId: user.id
        }))
        .filter(p => p.id);

    const projectsById = new Map();
    [...ownedProjects, ...taskProjects].forEach(project => {
        if (!projectsById.has(project.id)) {
            projectsById.set(project.id, project);
        }
    });

    producerProjects = Array.from(projectsById.values());
    allTasks = (myTasks || []).filter(t => producerProjects.some(p => p.id === t.sectionId));

    if (!selectedProjectId && producerProjects.length > 0) {
        selectedProjectId = producerProjects[0].id;
    } else if (selectedProjectId && !producerProjects.some(p => p.id === selectedProjectId)) {
        selectedProjectId = producerProjects.length > 0 ? producerProjects[0].id : null;
    }
}

async function loadEmployees() {
    allEmployees = (await apiRequest('/users') || []).filter(u => u.isActive !== false);
}

function renderProjects() {
    const container = document.getElementById('projectsList');
    if (!producerProjects.length) {
        showEmptyState(container, PRODUCER_TEXT.NO_PROJECTS);
        return;
    }

    container.innerHTML = producerProjects.map(project => {
        const projectTasks = allTasks.filter(t => t.sectionId === project.id);
        const isActive = selectedProjectId === project.id;

        return `
            <div class="user-card ${isActive ? 'active-project' : ''}" onclick="selectProject(${project.id})" style="cursor:pointer; border:${isActive ? '2px solid var(--accent-blue)' : '1px solid var(--border-color)'};">
                <div class="user-avatar"><i class="fas fa-folder-open"></i></div>
                <h3>${project.name}</h3>
                <p class="user-role">${project.description || 'Без описания'}</p>
                <span class="user-badge">${projectTasks.length} задач</span>
            </div>
        `;
    }).join('');
}

function selectProject(projectId) {
    selectedProjectId = projectId;
    renderProjects();
    renderTasksBySelectedProject();
}

function renderTasksBySelectedProject() {
    const tasksList = document.getElementById('tasksList');
    const tasks = allTasks.filter(t => t.sectionId === selectedProjectId);

    if (!tasks.length) {
        showEmptyState(tasksList, PRODUCER_TEXT.NO_TASKS);
        return;
    }

    tasksList.innerHTML = tasks.map(task => `
        <div class="task-card" onclick="showTaskModal(${task.id})" style="cursor: pointer;">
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
                    ${task.assigneeName || 'Основной не назначен'}
                </div>
            </div>
        </div>
    `).join('');
}

function getEmptyTeam() {
    return {
        directors: [],
        journalists: [],
        videographers: [],
        designers: [],
        photographers: []
    };
}

function getEmployeesByRole(role) {
    return allEmployees.filter(u => u.role === role);
}

function buildRoleMultiSelect(id, role, selectedIds) {
    const users = getEmployeesByRole(role);
    return `
        <select id="${id}" class="filter-select" multiple size="4">
            ${users.map(u => `<option value="${u.id}" ${selectedIds.includes(u.id) ? 'selected' : ''}>${u.fullName}</option>`).join('')}
        </select>
        <small style="color: var(--text-secondary);">Можно выбрать несколько или никого</small>
    `;
}

function getSelectedMultiValues(selectId) {
    const select = document.getElementById(selectId);
    return Array.from(select.selectedOptions).map(opt => parseInt(opt.value, 10));
}

async function showTaskModal(taskId) {
    const task = allTasks.find(t => t.id === taskId);
    if (!task) return;

    currentTaskId = taskId;
    let team = getEmptyTeam();

    try {
        const teamResponse = await apiRequest(`/tasks/${taskId}/team`);
        team = {
            directors: teamResponse?.directors || [],
            journalists: teamResponse?.journalists || [],
            videographers: teamResponse?.videographers || [],
            designers: teamResponse?.designers || [],
            photographers: teamResponse?.photographers || []
        };
    } catch (error) {
        console.error(error);
    }

    const modal = document.getElementById('taskModal');
    document.getElementById('modalTaskTitle').textContent = task.title;
    document.getElementById('modalTaskBody').innerHTML = `
        <div class="task-details-grid">
            <div class="task-section">
                <h3><i class="fas fa-info-circle"></i> Информация о задаче</h3>
                <p style="color: var(--text-secondary); line-height:1.8; margin-bottom:12px;">${task.description}</p>
                <div class="task-meta">
                    <div><strong>Дедлайн:</strong> ${formatDate(task.deadline)}</div>
                    <div><strong>Статус:</strong> <span class="task-status ${getStatusClass(task.status)}">${getStatusLabel(task.status)}</span></div>
                    <div><strong>Проект:</strong> ${(producerProjects.find(p => p.id === task.sectionId)?.name) || '—'}</div>
                </div>
            </div>

            <div class="task-section">
                <h3><i class="fas fa-users"></i> Назначение команды</h3>
                <div class="form-group"><label>Директор(а)</label>${buildRoleMultiSelect('assignDirectors', 'Director', team.directors)}</div>
                <div class="form-group"><label>Журналист(ы)</label>${buildRoleMultiSelect('assignJournalists', 'Journalist', team.journalists)}</div>
                <div class="form-group"><label>Видеограф(ы)</label>${buildRoleMultiSelect('assignVideographers', 'Videographer', team.videographers)}</div>
                <div class="form-group"><label>Дизайнер(ы)</label>${buildRoleMultiSelect('assignDesigners', 'Designer', team.designers)}</div>
                <div class="form-group"><label>Фотограф(ы)</label>${buildRoleMultiSelect('assignPhotographers', 'Photographer', team.photographers)}</div>

                <div class="action-buttons" style="margin-top: 16px;">
                    <button class="btn btn-primary" onclick="saveTaskTeam(${taskId})"><i class="fas fa-save"></i> Сохранить команду</button>
                </div>
                <div class="error-message" id="taskTeamMessage"></div>
            </div>

            <div class="task-section full-width">
                <h3><i class="fas fa-user-check"></i> Текущая команда задачи</h3>
                <div id="assignedTeam">${renderAssignedTeam(team)}</div>
            </div>
        </div>
    `;

    modal.style.display = 'flex';
    modal.classList.add('active');
    modal.querySelector('.modal-close').onclick = closeModal;
    modal.onclick = (e) => { if (e.target === modal) closeModal(); };
}

function renderAssignedTeam(team) {
    const resolveNames = ids => ids
        .map(id => allEmployees.find(u => u.id === id)?.fullName)
        .filter(Boolean)
        .join(', ') || 'Не назначены';

    return `
        <div class="task-meta">
            <div><strong>Директора:</strong> ${resolveNames(team.directors)}</div>
            <div><strong>Журналисты:</strong> ${resolveNames(team.journalists)}</div>
            <div><strong>Видеографы:</strong> ${resolveNames(team.videographers)}</div>
            <div><strong>Дизайнеры:</strong> ${resolveNames(team.designers)}</div>
            <div><strong>Фотографы:</strong> ${resolveNames(team.photographers)}</div>
        </div>
    `;
}

async function saveTaskTeam(taskId) {
    const updatedTeam = {
        directors: getSelectedMultiValues('assignDirectors'),
        journalists: getSelectedMultiValues('assignJournalists'),
        videographers: getSelectedMultiValues('assignVideographers'),
        designers: getSelectedMultiValues('assignDesigners'),
        photographers: getSelectedMultiValues('assignPhotographers')
    };

    await apiRequest(`/tasks/${taskId}/team`, {
        method: 'PUT',
        body: JSON.stringify({
            directors: updatedTeam.directors,
            journalists: updatedTeam.journalists,
            videographers: updatedTeam.videographers,
            designers: updatedTeam.designers,
            photographers: updatedTeam.photographers
        })
    });

    const primaryCandidate = updatedTeam.journalists[0]
        || updatedTeam.videographers[0]
        || updatedTeam.designers[0]
        || updatedTeam.photographers[0]
        || null;

    if (primaryCandidate) {
        try {
            await apiRequest(`/tasks/${taskId}/assign`, {
                method: 'POST',
                body: JSON.stringify({ assigneeId: primaryCandidate })
            });
            showError(PRODUCER_TEXT.PRIMARY_ASSIGNEE_UPDATED, 'taskTeamMessage');
        } catch (error) {
            console.error(error);
        }
    }

    document.getElementById('assignedTeam').innerHTML = renderAssignedTeam(updatedTeam);
    showError(PRODUCER_TEXT.TEAM_UPDATED, 'taskTeamMessage');
    await loadProjectsAndTasks();
    renderTasksBySelectedProject();
}

function closeModal() {
    const modal = document.getElementById('taskModal');
    modal.style.display = 'none';
    modal.classList.remove('active');
}

async function loadTeam() {
    const teamList = document.getElementById('teamList');
    showLoading(teamList);

    try {
        displayTeam(allEmployees);
    } catch (error) {
        showError(PRODUCER_TEXT.ERROR_LOAD_TEAM, 'producerMessage');
        console.error(error);
    }
}

function displayTeam(users) {
    const teamList = document.getElementById('teamList');

    if (!users.length) {
        showEmptyState(teamList, 'Нет сотрудников');
        return;
    }

    teamList.innerHTML = users.map(user => `
        <div class="user-card">
            <div class="user-avatar">
                <i class="fas fa-user"></i>
            </div>
            <h3>${user.fullName}</h3>
            <p class="user-role">${getRoleLabel(user.role)}</p>
        </div>
    `).join('');
}
