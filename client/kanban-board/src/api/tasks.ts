import { apiRequest } from "./httpClient";
import type { MoveTaskRequest, TaskDto, UpdateTaskRequest, } from "../types/board";

type ApiTaskResponse = {
    id: number;
    title: string;
    description: string | null;
    priority: number;
};

function normalizeTask(task: ApiTaskResponse): TaskDto {
    return {
        id: String(task.id),
        title: task.title,
        description: task.description,
        priority: task.priority,
    };
}

export async function updateTask(taskId: string, request: UpdateTaskRequest,): Promise<TaskDto> {
    const task = await apiRequest<ApiTaskResponse>(`/tasks/${taskId}`, {
        method: "PUT",
        body: JSON.stringify(request),
    });

    return normalizeTask(task);
}

// taskId should be a long. Update accordingly. ↑↓

export async function moveTask(taskId: string, request: MoveTaskRequest,): Promise<TaskDto> {
    const task = await apiRequest<ApiTaskResponse>(`/tasks/${taskId}/move`, {
        method: "PUT",
        body: JSON.stringify({
            targetColumnId: Number(request.targetColumnId),
            priority: request.priority,
        }),
    });
    return normalizeTask(task);
}