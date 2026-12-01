import type { BoardDto } from "../../types/board";

type BoardSummaryProps = {
    board: BoardDto;
}

export function BoardSummary({ board }: BoardSummaryProps) {
    const countForColumn = (matchingNames: string[]) => board.columns.find((column) => matchingNames.some((name) => column.title.toLowerCase().includes(name),
    ),
    )?.cards.length ?? 0;

    const totalTasks = board.columns.reduce((total, column) => total + column.cards.length, 0,);
    const nextDeadline = board.columns.flatMap((column) => column.cards).flatMap((task) => task.deadline ? [new Date(task.deadline)] : [])
        .filter((date) => Number.isFinite(date.getTime()) && date.getTime() >= Date.now(),).sort((first, second) => first.getTime() - second.getTime())[0];

    const formattedDeadline = nextDeadline ? new Intl.DateTimeFormat(undefined, { dateStyle: "medium" }).format(nextDeadline) : "No upcoming deadline";

    return (
        <section
            className="board-summary"
            aria-label={`${board.name} summary`}
        >
            <img
                className="board-summary__background"
                src="/black_board_background_25p.webp"
                alt=""
                aria-hidden="true"
            />

            <div className="board-summary__content">
                <header className="board-summary__header">
                    <h2>{board.name}</h2>
                    <p>
                        Total <strong>{totalTasks}</strong>
                    </p>
                </header>

                <div className="board-summary__details">
                    <section className="board-summary__tasks">
                        <h3>Your tasks</h3>

                        <div className="board-summary__counts">
                            <div>
                                <span>TD</span>
                                <strong>{countForColumn(["to do", "todo"])}</strong>
                            </div>
                            <div>
                                <span>IP</span>
                                <strong>{countForColumn(["in progress", "doing"])}</strong>
                            </div>
                            <div>
                                <span>D</span>
                                <strong>{countForColumn(["done", "complete"])}</strong>
                            </div>
                        </div>
                    </section>

                    <section className="board-summary__deadline">
                        <h3>Your next deadline:</h3>
                        <p>{formattedDeadline}</p>
                    </section>
                </div>
            </div>

            <img
                className="board-summary__frame"
                src="/wood_frame_25p.webp"
                alt=""
                aria-hidden="true"
            />
        </section>
    );
}