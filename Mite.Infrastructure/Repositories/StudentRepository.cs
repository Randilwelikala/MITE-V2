using Microsoft.EntityFrameworkCore;
using Mite.Core.Entities;
using Mite.Core.Interfaces;
using Mite.Infrastructure.Data;

namespace Mite.Infrastructure.Repositories
{
    public class StudentRepository(AppDbContext context) : IStudentRepository
    {
        public async Task<List<Student>> GetAllAsync()
        {
            return await context.Students
                .AsNoTracking()
                .ToListAsync(); ;
        }
        public async Task AddAsync(Student student)
        {
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            context.Students.Update(student);
            await context.SaveChangesAsync();
        }
        public async Task<Student?> GetByIdAsync(int id) 
        {
            return await context.Students.FindAsync(id);


        }
        public async Task DeleteAsync(Student student)
        {
            context.Students.Remove(student);
            await context.SaveChangesAsync();
        }


    }
}
