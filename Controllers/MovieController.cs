using Microsoft.AspNetCore.Mvc;
using MovieApp.Models;

public class MovieController : Controller
{
    public IActionResult Details(string title = "Inception")
    {
        var model = new MovieModel();

        ViewBag.MovieTitle = title;
        ViewBag.Score = model.CalculatePopularityScore(9.7d, 1500);
        ViewBag.Recs = model.GetRecommendations(title);
        ViewBag.Verdict = model.GetRatingVerdict(97);

        return View();

    }
}


    