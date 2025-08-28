function ajaxRequest(method, url, data, token, callback) {
  $.ajax({
    type: method,
    url: url,
    contentType: 'application/json',
    data: data ? JSON.stringify(data) : null,
    headers: token ? { 'Authorization': `Bearer ${token}` } : {},
    success: function(response, status, xhr) {
      callback(xhr);
    },
    error: function(xhr) {
      callback(xhr);
    }
  });
}

function saveToken(token) {
  localStorage.setItem('token', token);
}

function getToken() {
  return localStorage.getItem('token');
}

function redirectIfNotLoggedIn() {
  if (!getToken()) window.location.href = 'login.html';
}

function showToast(message) {
  const toast = document.getElementById('toast');
  toast.textContent = message;
  toast.style.display = 'block';
  setTimeout(() => toast.style.display = 'none', 3000);
}

function loadTimesheets() {
  ajaxRequest('GET', 'https://localhost:7207/api/Timesheet', null, getToken(), function(xhr) {
    if (xhr.status === 200) {
      const timesheets = JSON.parse(xhr.responseText);
      const list = document.getElementById('timesheetList');
      list.innerHTML = timesheets.map(t => `
        <div class="card">
          <div class="card-body">
            <div>
              <strong>${t.date}</strong> — ${t.taskDescription} (${t.hoursWorked} hrs)
            </div>
            <div>
              <button onclick="editTimesheet(${t.timesheetId}, '${t.date}', ${t.hoursWorked}, '${t.taskDescription}')">Update</button>
              <button onclick="deleteTimesheet(${t.timesheetId})">Delete</button>
            </div>
          </div>
        </div>
      `).join('');
    }
  });
}

function editTimesheet(id, date, hours, task) {
  document.getElementById('timesheetId').value = id;
  document.querySelector('[name="date"]').value = date.split('T')[0];
  document.querySelector('[name="hoursWorked"]').value = hours;
  document.querySelector('[name="taskDescription"]').value = task;
}

function deleteTimesheet(id) {
  ajaxRequest('DELETE', `https://localhost:7207/api/Timesheet/${id}`, null, getToken(), function(xhr) {
    if (xhr.status === 204) {
      loadTimesheets();
      showToast('Entry deleted');
    } else {
      showToast('Delete failed');
    }
  });
}
