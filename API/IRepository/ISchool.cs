using AllianceInventoryApi.Models;
namespace AllianceInventoryApi.IRepository
{
    public interface ISchool
    {
        public Task<List<SchoolModel>> GetAllSchools();
        public Task<SchoolModel> GetSchoolById(int id);
    }
}
