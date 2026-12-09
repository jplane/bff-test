const form = document.querySelector("#create-task");
const titleInput = document.querySelector("#title");
const taskList = document.querySelector("#tasks");
const feedback = document.querySelector("#feedback");
const counts = document.querySelector("#counts");
const empty = document.querySelector("#empty");

function announce(message, isError = false) {
  feedback.textContent = message;
  feedback.classList.toggle("error", isError);
  feedback.setAttribute("role", isError ? "alert" : "status");
}

async function request(path, options = {}) {
  const response = await fetch(path, options);
  if (!response.ok) {
    let message = `Request failed (${response.status}).`;
    if (response.headers.get("content-type")?.includes("json")) {
      const problem = await response.json();
      message = problem.errors
        ? Object.values(problem.errors).flat().join(" ")
        : problem.title ?? message;
    }
    throw new Error(message);
  }
  return response.status === 204 ? null : response.json();
}

async function loadTasks() {
  const tasks = await request("/api/tasks");
  taskList.replaceChildren();
  empty.hidden = tasks.length !== 0;
  counts.textContent = `${tasks.filter(task => !task.isComplete).length} open / ${tasks.length} total`;

  for (const task of tasks) {
    const item = document.createElement("li");
    const label = document.createElement("label");
    const checkbox = document.createElement("input");
    checkbox.type = "checkbox";
    checkbox.checked = task.isComplete;
    const text = document.createElement("span");
    text.textContent = task.title;
    text.classList.toggle("complete", task.isComplete);
    label.append(checkbox, text);

    checkbox.addEventListener("change", async () => {
      checkbox.disabled = true;
      try {
        await request(`/api/tasks/${task.id}`, {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ isComplete: checkbox.checked })
        });
        await loadTasks();
        announce("Task updated.");
      } catch (error) {
        checkbox.checked = task.isComplete;
        announce(error.message, true);
      } finally {
        checkbox.disabled = false;
      }
    });

    const remove = document.createElement("button");
    remove.type = "button";
    remove.className = "remove";
    remove.textContent = "Delete";
    remove.setAttribute("aria-label", `Delete ${task.title}`);
    remove.addEventListener("click", async () => {
      remove.disabled = true;
      try {
        await request(`/api/tasks/${task.id}`, { method: "DELETE" });
        await loadTasks();
        announce("Task deleted.");
      } catch (error) {
        announce(error.message, true);
      } finally {
        remove.disabled = false;
      }
    });
    item.append(label, remove);
    taskList.append(item);
  }
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  const button = form.querySelector("button");
  button.disabled = true;
  try {
    await request("/api/tasks", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title: titleInput.value })
    });
    form.reset();
    await loadTasks();
    announce("Task added.");
    titleInput.focus();
  } catch (error) {
    announce(error.message, true);
  } finally {
    button.disabled = false;
  }
});

loadTasks().catch(error => {
  counts.textContent = "Unavailable";
  announce(error.message, true);
});
