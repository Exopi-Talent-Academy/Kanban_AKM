import React, { useEffect, useState, useRef } from "react";
import type { BoardDto, TaskDto } from "../../types/board";
import { createTask, deleteTask, updateTask, moveTask } from "../../api/tasks";
import { updateBoardTitle } from "../../api/boards";

type BoardViewProps = {
    board: BoardDto;
};

const frameOptions = [
    { label: "Dark wood", url: "/board_wood_frame_dark_25p.webp" },
    { label: "Bright wood", url: "/board_wood_frame_bright_25p.webp"},
    { label: "Mid wood", url: "/board_wood_frame_mid_25p.webp"},
];

const blackboardOptions = [
    { label: "Dark", url: "/board_blackboard_dark_25p.webp"},
    { label: "Blue", url: "/board_blackboard_white_1_25p.webp" },
    { label: "Blurple", url: "/board_blackboard_white_2_25p.webp" },
    { label: "Purple", url: "/board_blackboard_white_3_25p.webp" },
    { label: "Dark Magenta", url: "/board_blackboard_white_4_25p.webp" },
    { label: "Dark Red", url: "/board_blackboard_white_5_25p.webp" },
    { label: "Brown", url: "/board_blackboard_white_6_25p.webp" },
    { label: "Swamp Green", url: "/board_blackboard_white_7_25p.webp" },
    { label: "Deep Green", url: "/board_blackboard_white_8_25p.webp" },
    { label: "Blue Green", url: "/board_blackboard_white_9_25p.webp" },
    { label: "Aquamarine", url: "/board_blackboard_white_10_25p.webp" },
    { label: "Light", url: "/board_blackboard_white_25p.webp" },
];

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

    // MHM: Graphic states for frame/backgrounds
    const [selectedFrame, setSelectedFrame] = useState(frameOptions[0].url);
    const [selectedBackground, setSelectedBackground] = useState(blackboardOptions[0].url);

    // MHM: For updating the board title
    const [editingBoardTitle, setEditingBoardTitle] = useState(false);
    const [boardTitleDraft, setBoardTitleDraft] = useState(board.name);
    const cancelTitleBlur = useRef(false);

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

    function getPriorityColor(priority: number): string {
        const level = Math.max(0, Math.min(5, priority));
        return `hsl(${120 - level * 24} 85% 45%)`;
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

        void persistCardMove(cardId, targetColumnId);


        setCurrentBoard((previousBoard) => ({
            ...previousBoard,
            columns: previousBoard.columns.map((column) => {
                if (column.id === sourceColumn.id) {
                    return {
                        ...column,
                        cards: column.cards.filter((card) => card.id !== cardId),
                    };
                }

                if (column.id === targetColumn.id) {
                    return {
                        ...column,
                        cards: [...column.cards, cardToMove ],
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

    async function saveBoardTitle() {
        const title = boardTitleDraft.trim();

        if (!title) {
            setBoardTitleDraft(currentBoard.name);
            setEditingBoardTitle(false);
            return;
        }

        if (title === currentBoard.name) {
            setEditingBoardTitle(false);
            return;
        }

        try {
            await updateBoardTitle(currentBoard.id, title);
            setCurrentBoard((previous) => ({ ...previous, name: title }));
            setBoardTitleDraft(title);
            setEditingBoardTitle(false);
        } catch (reason) {
            console.error("Unable to update board title.", reason);
        }
    }

    return (
        <main>
            <div className="board-toolbar">
                <h1>
                    {editingBoardTitle ? (
                        <input
                            className="board-title-input"
                            aria-label="Edit board title"
                            value={boardTitleDraft}
                            maxLength={21}
                            autoFocus
                            onFocus={(event) => event.currentTarget.select()}
                            onChange={(event) => setBoardTitleDraft(event.target.value)}
                            onBlur={() => {
                                if (cancelTitleBlur.current) {
                                    cancelTitleBlur.current = false;
                                    return;
                                }
                                void saveBoardTitle();
                            }}
                            onKeyDown={(event) => {
                                if (event.key === "Enter") {
                                    event.preventDefault();
                                    event.currentTarget.blur();
                                } else if (event.key === "Escape") {
                                    cancelTitleBlur.current = true;
                                    setBoardTitleDraft(currentBoard.name);
                                    setEditingBoardTitle(false);
                                }
                            }}
                        />
                    ) : (
                        <button
                            type="button"
                            className="board-title-trigger"
                            onClick={() => {
                                cancelTitleBlur.current = false;
                                setBoardTitleDraft(currentBoard.name);
                                setEditingBoardTitle(true);
                            }}
                            title="Click to rename"
                        >
                            {currentBoard.name}
                        </button>
                    )}
                </h1>
                <aside className="board-style-menu" aria-label="Board appearance">
                    <label htmlFor="frame-choice">Frame:</label>
                    <select
                        id="frame-choice"
                        value={selectedFrame}
                        onChange={(event) => setSelectedFrame(event.target.value)}
                    >
                        {frameOptions.map((option) => (
                            <option key={option.url} value={option.url}>{option.label}</option>
                        ))}
                    </select>

                    <label htmlFor="surface-choice">Board surface:</label>
                    <select
                        id="surface-choice"
                        value={selectedBackground}
                        onChange={(event) => setSelectedBackground(event.target.value)}
                    >
                        {blackboardOptions.map((option) => (
                            <option key={option.url} value={option.url}>{option.label}</option>
                        ))}
                    </select>
                </aside>
            </div>

            <div className="board-layout">
                
                <section
                    className="board"
                    style={{ backgroundImage: `url("${selectedFrame}"), url("${selectedBackground}")`, }}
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
                                        <span
                                            className="priority-indicator"
                                            style={{ backgroundColor: getPriorityColor(card.priority) }}
                                            role="img"
                                            aria-label={`Priority ${card.priority}`}
                                            title={`Priority ${card.priority}`}
                                        />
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
            </div>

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
                                {!isCreatingTask && (
                                    <button
                                        type="button"
                                        className="delete-task-button"
                                        onClick={handleDeleteTask}
                                    >
                                        Delete Task
                                    </button>
                                )}
                                    <button type="button" onClick={closeEditor}>
                                        Cancel
                                    </button>
                                    <button type="submit">Save changes</button>
                            </div>
                        </form>
                    </section>
                </div>
            )}
        </main>
    );
}
