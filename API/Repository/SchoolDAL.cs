using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;


namespace AllianceInventoryApi.Repository
{
    public class SchoolDAL : ISchool
    {
        private readonly InventoryDbContext _context;

        private readonly IConfiguration _config;

        public SchoolDAL(InventoryDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        #region Get All Schools
        public async Task<List<SchoolModel>> GetAllSchools()
        {
            List<SchoolModel> schoolList = new List<SchoolModel>();
           try 
            {
                var schools = _context.School.ToList();

                foreach (SchoolModel s in schools)
                {
                    //get all of the object data to send back
                    schoolList.Add(new SchoolModel()
                    {
                        School_Id = s.School_Id,
                        School_Name = s.School_Name,
                    });
                }

                return schoolList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllSchools --- " + ex.Message);
                throw;
            }
        }
        #endregion
    }
}
