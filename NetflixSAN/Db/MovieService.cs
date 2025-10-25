using NetflixSAN.DTOS;
using NetflixSAN.Entities;
using NetflixSAN.Mappers;

namespace NetflixSAN.Db
{
    public class MovieService : IMovieService
    {
        private readonly List<Category>? _dbCategories;
        private readonly List<Movie>? _dbMovies;

        public MovieService()
        {
            _dbCategories = CreateCategoriesFromDb();
            _dbMovies = CreateMoviesFromDb();
        }

        private List<Movie>? CreateMoviesFromDb()
        {
            return new List<Movie>();
        }

        private List<Category>? CreateCategoriesFromDb()
        {
            return new List<Category>
            {
                new Category { Id = 1, Name = "Dramaty" },
                new Category { Id = 2, Name = "Komedie" },
                new Category { Id = 3, Name = "Horrory" },
                new Category { Id = 4, Name = "Akcja" },
                new Category { Id = 5, Name = "Sci-Fi" },
                new Category { Id = 6, Name = "Animowane" },
            };
        }


        // Pobieranie kategorii filmowych
        public async Task<List<CategoryDto>> GetCategories()
        {
            await Task.Delay(1000);
            var result = new List<CategoryDto>();
            foreach (var category in _dbCategories!.OrderBy(c => c.Name))
                result.Add(category.ToCategoryDto());

            return result;

        }
    }
}
