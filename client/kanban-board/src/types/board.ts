// MHM: These are the JSON responses expected from the API. 
export type TaskDto = {
    id: string;
    title: string;
    description: string | null;
    priority: number;
    deadline?: string | null;
};

export type ColumnDto = {
    id: string;
    title: string;
    position: number;
    cards: TaskDto[];
};

export type BoardDto = {
    id: string;
    name: string;
    columns: ColumnDto[];
};

export type UpdateTaskRequest = {
    title: string;
    description: string | null;
    priority: number;
};

export type MoveTaskRequest = {
    targetColumnId: string;
}

export type CreateTaskRequest = {
    targetColumnId: string;
    title: string;
    description: string | null;
    priority: number;
};