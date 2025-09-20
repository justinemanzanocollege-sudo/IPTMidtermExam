using Microsoft.AspNetCore.Mvc;

namespace IPTMidtermExam
{
    public async Task<ActionResult<IEnumerable<Subject>>> GetSubjects()
    {
        var subjects = await _context.Subjects.Where(s => !s.IsDeleted).ToListAsync();
        return subjects;
    }
}