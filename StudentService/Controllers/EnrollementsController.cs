using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using System.Threading.Tasks;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollementsController : ControllerBase
    {
        private static readonly List<Enrollement> _enrollements = new List<Enrollement>();
        private static int _nextId = 1;
        private readonly HttpClient _client;
        public EnrollementsController(IHttpClientFactory client) {
            _client = client.CreateClient("CourseService");
        }

        [HttpGet]
        public ActionResult<IEnumerable<Enrollement>> GetEnrollements()
        {
            return Ok(_enrollements);
        }

        [HttpPost]
        public async Task<ActionResult<Enrollement>> CreateEnrollement([FromBody] CreateEnrollementDto enrollement)
        {
            var response = await _client.GetAsync($"api/courses/{enrollement.CourseId}");
            if (!response.IsSuccessStatusCode)
                return BadRequest($"Course Id {enrollement.CourseId} not found");

            var course = await response.Content.ReadFromJsonAsync<Course>();
            if(course == null)
                return BadRequest($"Course Id {enrollement.CourseId} not found");

            var newEnrollement = new Enrollement
            {
                Id = _nextId++,
                StudentId = enrollement.StudentId,
                StudentName = enrollement.StudentName,
                CourseId = enrollement.CourseId,
                CourseTitle = course.Title
            };

            _enrollements.Add(newEnrollement);
            return Ok(newEnrollement);
        }
    }
}