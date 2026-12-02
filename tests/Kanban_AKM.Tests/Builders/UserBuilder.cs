using Kanban_AKM.Web.Models.Entities;

namespace Kanban_AKM.Tests.Builders;

public sealed class UserBuilder
{
    private long _id = 1;
    private readonly List<BoardEntity> _boards = [];

    public UserBuilder WithId(long id)
    {
        _id = id;
        return this;
    }

    public UserBuilder AddBoard(BoardEntity board)
    {
        _boards.Add(board);
        return this;
    }

    public UserBuilder WithBoards(IEnumerable<BoardEntity> boards)
    {
        _boards.Clear();
        _boards.AddRange(boards);
        return this;
    }

    public UserEntity Build()
    {
        return new UserEntity
        {
            Id = _id,
            Boards = [.. _boards]
        };
    }
}
