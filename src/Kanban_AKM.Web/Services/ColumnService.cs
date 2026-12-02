using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Columns;

namespace Kanban_AKM.Web.Services
{
    public class ColumnService(KanbanDbContext dbContext) : IColumnService
    {
        public async Task<ColumnDto> CreateAsync(long boardId, CreateColumnDto request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(long boardId, long id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<ColumnDto?> GetColumnByIdAsync(long boardId, long id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<ColumnDto> MoveAsync(long boardId, long Id, MoveColumnDto request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<ColumnDto> UpdateAsync(long boardId, long id, UpdateColumnDto request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
