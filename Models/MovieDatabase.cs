
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieAPI.Models
{
    // This class is purely for holding data, no logic or database calls inside. for Separation of concerns
    public class MovieDatabase
    {
        public int MovieID { get; set; }
        public string MovieName { get; set; }
        public double StarScore { get; set; }
        public string MoviePoster { get; set; }
        public string MovieDescription { get; set; }
    }

    //central place for all your business/data logic
    public class MovieService
    {
        private readonly string _connectionString;

        public MovieService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CORE");
        }

        public List<MovieDatabase> GetSavedMovies()
        {
            var movies = new List<MovieDatabase>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("getMovieDetails", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            movies.Add(new MovieDatabase
                            {
                                MovieID = reader["movieID"] != DBNull.Value ? Convert.ToInt32(reader["movieID"]) : 0,
                                MovieName = reader["movieName"]?.ToString() ?? "",
                                StarScore = reader["starScore"] != DBNull.Value ? Convert.ToDouble(reader["starScore"]) : 0,
                                MoviePoster = reader["imgURL"]?.ToString() ?? "",
                                MovieDescription = reader["movieDesc"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }

            return movies;
        }

        public void SaveMovie(MovieDatabase movie)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var cmd = new SqlCommand("insertMovieDetails", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@movieName", movie.MovieName);
                    cmd.Parameters.AddWithValue("@starScore", movie.StarScore);
                    cmd.Parameters.AddWithValue("@imgURL", movie.MoviePoster);
                    cmd.Parameters.AddWithValue("@movieDesc", movie.MovieDescription);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMovie(int[] movieIds)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                for(int i = 0; i < movieIds.Length; i++)
                {
                    using (var cmd = new SqlCommand("deleteMovieDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@movieID", movieIds[i]);

                        cmd.ExecuteNonQuery();
                    }
                }
               
            }
        }

        public void UpdateMovie(MovieDatabase movie)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                    using (var cmd = new SqlCommand("updateMovieDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@movieID", movie.MovieID);
                        cmd.Parameters.AddWithValue("@movieName", movie.MovieName);
                        cmd.Parameters.AddWithValue("@starScore", movie.StarScore);
                        cmd.Parameters.AddWithValue("@imgURL", movie.MoviePoster);
                        cmd.Parameters.AddWithValue("@movieDesc", movie.MovieDescription);

                        cmd.ExecuteNonQuery();
                    }

            }
        }

    }
}
