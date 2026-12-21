using FlowDesk.Application.Boards;
using FlowDesk.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk.Infrastructure.Persistence;

internal sealed class BoardRepository(FlowDeskDbContext db) : IBoardRepository
{
    public Task<Board?> GetForOwnerAsync(string ownerId, CancellationToken ct) =>
        db.Boards
            .Include(b => b.Tasks)
            .AsSplitQuery()
            .SingleOrDefaultAsync(b => b.OwnerId == ownerId, ct);

    public void Add(Board board) => db.Boards.Add(board);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
