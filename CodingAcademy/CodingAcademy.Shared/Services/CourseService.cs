
using CodingAcademy.Shared.DTOs;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CodingAcademy.Shared.Services
{
    public class CourseService : ICourseService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "api/Course";

        public CourseService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<List<CourseDto>?> GetCoursesAsync() =>
            await _httpClient.GetFromJsonAsync<List<CourseDto>>(BaseUrl);

        public async Task<CourseDto?> GetCourseByIdAsync(int id) =>
            await _httpClient.GetFromJsonAsync<CourseDto>($"{BaseUrl}/{id}");

        public async Task<CourseDto?> CreateCourseAsync(CourseCreateUpdateDto course)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, course);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CourseDto>();
        }

        public async Task UpdateCourseAsync(int id, CourseCreateUpdateDto course)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", course);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteCourseAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
        public async Task UploadCourseCoverAsync(int courseId, IBrowserFile file)
        {
            try
            {
                var content = new MultipartFormDataContent();
                var fileContent = new StreamContent(file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)); // Max 10 MB
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                content.Add(fileContent, "file", file.Name);

                var response = await _httpClient.PostAsync($"api/course/{courseId}/upload-cover", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading cover: {ex.Message}");
            }
        }

        public async Task<List<TrainerSimpleDto>> GetTrainersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TrainerSimpleDto>>("api/Trainer");
        }
    }
}