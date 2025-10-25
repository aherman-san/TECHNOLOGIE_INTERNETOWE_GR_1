using NetflixSAN.DTOS;
using NetflixSAN.Entities;

namespace NetflixSAN.Db
{
    public interface IMovieService
    {
        // Obiekt który komunikuje się z bazą danych i np: pobiera lisry kategorii i filmów.
        // Myu sobie te listy napiszemy z palca - symulując pobieranie z DB

        Task<List<CategoryDto>> GetCategories();

    }
}
