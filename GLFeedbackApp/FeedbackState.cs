using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace GLFeedbackApp
{
    public class FeedbackState
    {
        private readonly IJSRuntime jsRuntime;

        public FeedbackState(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async Task SaveFeedbackAsync(List<Feedbacks> feedbackList)
        {
            var json = JsonSerializer.Serialize(feedbackList);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", "feedback", json);
        }

        public async Task<List<Feedbacks>> LoadFeedbackAsync()
        {
            var json = await jsRuntime.InvokeAsync<string>("localStorage.getItem", "feedback");
            if (string.IsNullOrEmpty(json))
            {
                return new List<Feedbacks>();
            }

            var feedbackList = JsonSerializer.Deserialize<List<Feedbacks>>(json);
            return feedbackList ?? new List<Feedbacks>();
        }
    }
}
