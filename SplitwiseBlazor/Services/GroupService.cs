using Microsoft.EntityFrameworkCore;
using SplitwiseBlazor.Data;
using SplitwiseBlazor.Models;

namespace SplitwiseBlazor.Services;

public class GroupService
{
    private readonly AppDbContext _context;

    public GroupService(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateGroupAsync(string groupName, List<int> userIds)
    {
        var group = new Group { Name = groupName };
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        foreach (var userId in userIds)
        {
            _context.GroupMembers.Add(new GroupMember
            {
                GroupId = group.Id,
                UserId = userId
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<Group>> GetAllGroupsAsync()
    {
        return await _context.Groups.ToListAsync();
    }
}
