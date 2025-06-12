using System.Text.Json;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace Graduation_Project.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly HttpClient _httpClient;

        private readonly ITrackRepo _trackRepo;
        private readonly IRecommendationRepo _recRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public RecommendationController(ITrackRepo trackRepo, IRecommendationRepo recRepo, UserManager<ApplicationUser> userManager)
        {
            _httpClient = new HttpClient();
            _trackRepo = trackRepo;
            _recRepo = recRepo;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            RecommendationViewModel obj = new RecommendationViewModel();
            return View("Index", obj);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateRecommendation(RecommendationViewModel obj)
        {
            obj.Skills.Replace(' ', '$');
            try
            {
                // Step 1: Fetch data from the Random User API
                var apiUrl = "http://127.0.0.1:5000/" + obj.Skills;
                var response = await _httpClient.GetAsync(apiUrl);

                // Step 2: Ensure the request was successful
                response.EnsureSuccessStatusCode();

                // Step 3: Read and parse the JSON response
                var responseData = await response.Content.ReadAsStringAsync();

                using JsonDocument jsonDocument = JsonDocument.Parse(responseData);
                JsonElement root = jsonDocument.RootElement;

                var user = await _userManager.GetUserAsync(User);

                obj.Track = await _trackRepo.GetByNameAsync(root.GetProperty("track").GetString());
                obj.err = obj.Track == null;
                // Recommendation recommendation = new Recommendation {
                //     TrackID = obj.Track.ID,
                //     StudentID = user.Id,
                //     Skills = obj.Skills
                // };

                // await _recRepo.CreateAsync(recommendation);

                obj.ID = 1; // recommendation.ID
                // obj.FirstName = root.GetProperty("results")[0].GetProperty("name").GetProperty("first").GetString();

                return View("Index", obj);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Error fetching data from Random User API: {ex.Message}");
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateFeedBack(RecommendationViewModel obj)
        {
            // Recommendation rec = await _recRepo.GetByIdAsync(obj.ID);
            // rec.Feedback = obj.FeedBack - '0';
            // await _recRepo.UpdateAsync(rec);
            return View("Index", obj);
        }
    }
}
