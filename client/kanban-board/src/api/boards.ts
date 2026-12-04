import { apiRequest } from "./httpClient";
import type { BoardDto } from "../types/board";

type ApiTask = {
    id: number;
    title: string;
    description: string | null;
    priority: number;
    deadline: string | null;
};

type ApiColumn = {
    id: number;
    title: string;
    position: number;
    tasks: ApiTask[];
};

type ApiBoard = {
    id: number;
    title: string;
    description: string | null;
    columns: ApiColumn[];
};

export async function getBoard(boardId: string): Promise<BoardDto> {
    const apiBoard = await apiRequest<ApiBoard>(`/boards/${boardId}`);

    return {
        id: String(apiBoard.id),
        name: apiBoard.title,
        columns: apiBoard.columns.map((column) => ({
            id: String(column.id),
            title: column.title,
            position: column.position,
            cards: column.tasks.map((task) => ({
                id: String(task.id),
                title: task.title,
                description: task.description,
                priority: task.priority,
                deadline: task.deadline,
            })),
        })),
    };
}

export async function updateBoardTitle(boardId: string, title: string): Promise<void> {
    await apiRequest<void>(`/boards/${boardId}`, {
        method: "PUT",
        body: JSON.stringify({
            id: Number(boardId),
            title,
            description: null,
            columns: [],
        }),
    });
}