using NetflixSAN.DTOS;
using NetflixSAN.Entities;

namespace NetflixSAN.Mappers
{
    public static class Mapper
    {
        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
            };
        }

        public static MovieCardDto ToMovieCardDto(this Movie movie)
        {
            return new MovieCardDto
            {
                Id = movie.Id,
                Title = movie.Title.Length >= 50 ? movie.Title.Substring(0, 50) : movie.Title,
                Image = movie.Image
            };
        }
    }
}
