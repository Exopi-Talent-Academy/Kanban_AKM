import React, { useEffect, useState } from "react";
import type { BoardDto, TaskDto } from "../../types/board";
import { createTask, deleteTask, updateTask, moveTask } from "../../api/tasks";

type BoardViewProps = {
    board: BoardDto;
};

export function BoardView({ board }: BoardViewProps) {
    const [currentBoard, setCurrentBoard] = useState(board);
    const [draggedCardId, setDraggedCardId] = useState<string | null>(null);
    const [dragOverColumnId, setDragOverColumnId] = useState<string | null>(null);

    // MHM: Editing card states
    const [cardBeingEdited, setCardBeingEdited] = useState<TaskDto | null>(null);
    const [editTitle, setEditTitle] = useState("");
    const [editDescription, setEditDescription] = useState("");

    // MHM: Editing priority
    const [editPriority, setEditPriority] = useState(0);

    // MHM: Create task
    const [isCreatingTask, setIsCreatingTask] = useState(false);
    const [newTaskColumnId, setNewTaskColumnId] = useState<string | null>(null);
    const taskCount = currentBoard.columns.reduce((total, column) => total + column.cards.length, 0,);
    const defaultTaskTitle = `task #${taskCount + 1}`;

    useEffect(() => {
        setCurrentBoard(board);
    }, [board]);

    function handleDragStart(
        event: React.DragEvent<HTMLElement>,
        cardId: string,
    ) {
        setDraggedCardId(cardId);

        event.dataTransfer.setData("text/plain", cardId);
        event.dataTransfer.effectAllowed = "move";
    }

    function handleDragEnd() {
        setDraggedCardId(null);
        setDragOverColumnId(null);
    }

    function handleDragOver(
        event: React.DragEvent<HTMLElement>,
        columnId: string,
    ) {
        event.preventDefault();

        event.dataTransfer.dropEffect = "move";
        setDragOverColumnId(columnId);
    }

    function handleDrop(
        event: React.DragEvent<HTMLElement>,
        targetColumnId: string,
    ) {
        event.preventDefault();

        const cardId = event.dataTransfer.getData("text/plain") || draggedCardId;
        if (!cardId) {
            return;
        }
        moveCard(cardId, targetColumnId);
        handleDragEnd();
    }

    function openCreateTask(columnId: string) {
        setIsCreatingTask(true);
        setNewTaskColumnId(columnId);
        setCardBeingEdited(null);
        setEditTitle("");
        setEditDescription("");
        setEditPriority(0);
    }

    async function persistCardMove(taskId: string, targetColumnId: string,) {
        try {
            await moveTask(taskId, {
                targetColumnId,
            });
        } catch (reason: unknown) {
            console.error("Unable to save task move.", reason);
        }
    }

    function moveCard(cardId: string, targetColumnId: string) {
        const sourceColumn = currentBoard.columns.find((column) => column.cards.some((card) => card.id === cardId),);
        const targetColumn = currentBoard.columns.find((column) => column.id === targetColumnId,);
        const cardToMove = sourceColumn?.cards.find((card) => card.id === cardId,);

        if (!sourceColumn || !targetColumn || !cardToMove || sourceColumn.id === targetColumn.id) { return; }

        const newPriority = targetColumn.cards.length;
        void persistCardMove(cardId, targetColumnId);


        setCurrentBoard((previousBoard) => ({
            ...previousBoard,
            columns: previousBoard.columns.map((column) => {
                if (column.id === sourceColumn.id) {
                    return {
                        ...column,
                        cards: column.cards
                            .filter((card) => card.id !== cardId)
                            .map((card, index) => ({
                                ...card,
                                priority: index,
                            })),
                    };
                }

                if (column.id === targetColumn.id) {
                    return {
                        ...column,
                        cards: [
                            ...column.cards,
                            { ...cardToMove, priority: newPriority },
                        ],
                    };
                }

                return column;
            }),
        }));
    }

    // MHM: Functions for editing added here:
    function openEditor(card: TaskDto) {
        setCardBeingEdited(card);
        setEditTitle(card.title);
        setEditDescription(card.description ?? "");
        setEditPriority(card.priority);
    }
    function closeEditor() {
        setCardBeingEdited(null);
        setIsCreatingTask(false);
        setNewTaskColumnId(null);
        setEditTitle("");
        setEditDescription("");
        setEditPriority(0);
    }
    async function saveCard(event: React.FormEvent<HTMLFormElement>) {
        event.preventDefault();

        const titleToSave = editTitle.trim() || (isCreatingTask ? defaultTaskTitle : "");
        if (!titleToSave) { return; }
        const descriptionToSave = isCreatingTask ? editDescription.trim() || "New task" : editDescription.trim() || null;
        // MHM: Creating a task

        if (isCreatingTask) {
            if (!newTaskColumnId) {
                return;
            }
            try {
                const createdTask = await createTask({
                    targetColumnId: newTaskColumnId, title: titleToSave, description: descriptionToSave, priority: editPriority,
                });
                setCurrentBoard((previousBoard) => ({
                    ...previousBoard,
                    columns: previousBoard.columns.map((column) => column.id === newTaskColumnId ? { ...column, cards: [...column.cards, createdTask], } : column,),
                }));
                closeEditor();
                
            } catch (reason: unknown) {
                console.error("Unable to save task.", reason);
            
            } return;
        }

        if (!cardBeingEdited) { return; }
       
        // MHM: Updating a task
        try {
            const updatedTask = await updateTask(cardBeingEdited.id, {
                title: titleToSave,
                description: descriptionToSave,
                priority: editPriority,
            });
            setCurrentBoard((previousBoard) => ({
                ...previousBoard,
                columns: previousBoard.columns.map((column) => ({
                    ...column,
                    cards: column.cards.map((task) =>
                        task.id === updatedTask.id
                            ? updatedTask : task,
                    ),
                })),
            }));

            closeEditor();
        } catch (reason: unknown) {
            console.error("Unable to save task.", reason);
        }
    }

    async function handleDeleteTask() {
        if (!cardBeingEdited) { return; }
        const taskId = cardBeingEdited.id;

        try {
            await deleteTask(taskId);
            setCurrentBoard((previousBoard) => ({
                ...previousBoard, columns: previousBoard.columns.map((column) => ({
                    ...column, cards: column.cards.filter((task) => task.id !== taskId),
                })),
            }));
            closeEditor();
        } catch (reason: unknown) {
            console.error("Unable to delete task.", reason);
        }
        
    }

    return (
        <main>
            <h1>{currentBoard.name}</h1>
            <section
                className="board"
                aria-label={`${currentBoard.name} columns`}>
                {[...currentBoard.columns].sort((first, second) => first.position - second.position).map((column) => (
                    <article
                        className={`column ${dragOverColumnId === column.id ? "drag-over" : ""}`}
                        key={column.id}
                        onDragOver={(event) => handleDragOver(event, column.id)}
                        onDragEnter={() => setDragOverColumnId(column.id)}
                        onDragLeave={() => setDragOverColumnId(null)}
                        onDrop={(event) => handleDrop(event, column.id)}
                    >
                        <header className="column-header">
                            <h2>{column.title}</h2>
                            <span>{column.cards.length}</span>
                            <button
                                type="button"
                                className="column-add-task"
                                onClick={() => openCreateTask(column.id)}
                            >
                                Add Task
                            </button>
                        </header>

                        <div className="cards">
                            {[...column.cards].sort((first, second) => second.priority - first.priority).map((card) => (
                                <article
                                    className={`card ${draggedCardId === card.id ? "dragging" : ""}`}
                                    key={column.id}
                                    draggable
                                    onDragStart={(event) => handleDragStart(event, card.id)}
                                    onDragEnd={handleDragEnd}
                                    onClick={() => openEditor(card)}
                                    title="Click to edit this note"
                                >
                                    <h3>{card.title}</h3>
                                    {card.description && <p>{card.description}</p>}
                                </article>
                            ))}
                        </div>

                        {column.cards.length === 0 && (<p className="empty-column">Drop a card here</p>
                        )}
                    </article>
                ))}
            </section>

            {(cardBeingEdited || isCreatingTask) && (
                <div className="modal-backdrop">
                    <section
                        className="edit-dialog"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="edit-card-title"
                    >
                        <h2 id="edit-card-title"> {isCreatingTask ? "Add task" : "Edit note"}</h2>

                        <form onSubmit={saveCard}>
                            <label htmlFor="card-title">Title</label>
                            <input
                                id="card-title"
                                value={editTitle}
                                placeholder={isCreatingTask ? defaultTaskTitle : ""}
                                onChange={(event) => setEditTitle(event.target.value)}
                                required={!isCreatingTask}
                                autoFocus
                            />
                            <label htmlFor="card-description">Description</label>
                            <textarea
                                id="card-description"
                                value={editDescription}
                                placeholder={isCreatingTask ? "New task" : "" }
                                onChange={(event) => setEditDescription(event.target.value)
                                }
                                rows={6}
                            />
                            <label htmlFor="task-priority">Priority (0 = lowest, 5 = highest)</label>
                            <select
                                id="task-priority"
                                value={editPriority}
                                onChange={(event) => setEditPriority(Number(event.target.value))}
                            >
                                {[0, 1, 2, 3, 4, 5].map((priority) => (
                                    <option key={priority} value={priority}>
                                        {priority}
                                    </option>
                                ))}
                            </select>
                            <div className="dialog-actions">
                                <button type="button" onClick={closeEditor}>
                                    Cancel
                                </button>
                                <button type="submit">Save changes</button>
                                {!isCreatingTask && (<button
                                    type="button"
                                    className="delete-task-button"
                                    onClick={handleDeleteTask}
                                >
                                    Delete Task
                                </button>
                                )}
                            </div>
                        </form>
                    </section>
                </div>
            )}
        </main>
    );
}
