import { apiRequest } from "./httpClient";
import type { MoveTaskRequest, TaskDto, UpdateTaskRequest, } from "../types/board";

export function updateTask(taskId: string, request: UpdateTaskRequest,): Promise<TaskDto> {
    return apiRequest<TaskDto>(`/tasks/${taskId}`, {
        method: "PUT",
        body: JSON.stringify(request),
    });
}

// taskId should be a long. Update accordingly. ↑↓

export function moveTask(taskId: string, request: MoveTaskRequest,): Promise<TaskDto> {
    return apiRequest<TaskDto>(`/tasks/${taskId}/move`, {
        method: "PUT",
        body: JSON.stringify(request),
    });
}