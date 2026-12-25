using System.Collections.Generic;

namespace _88243020270_NguyenHoangKhuong.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = default!;

        public List<Movie> RelatedMovies { get; set; } = new List<Movie>();

        public int GenreMovieCount { get; set; }
    }
}
