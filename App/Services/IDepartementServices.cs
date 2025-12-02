using Models;

namespace Services
{

    public interface IDepartementServices
    {
        IEnumerable<Departement> GetAllDepartements();
        void CreateDepartement(string name);
    }
}