using System.Text.Json;

namespace SocialMedia.Service.MetaService
{
    public class WebhookService
    {
        public bool Verify(string mode, string token, string challenge, string verifyToken)
        {
            return mode == "subscribe" && token == verifyToken;
        }

        //public async Task HandleEventAsync(string payload)
        //{
        //    // هنا تحلل JSON
        //    // messages
        //    // comments
        //    // reactions
        //    await Task.CompletedTask;
        //}
        public async Task HandleEventAsync(string payload)
        {
            var jsonDoc = JsonDocument.Parse(payload);

            // مثال: التعامل مع messages
            if (jsonDoc.RootElement.TryGetProperty("entry", out var entries))
            {
                foreach (var entry in entries.EnumerateArray())
                {
                    if (entry.TryGetProperty("messaging", out var messages))
                    {
                        foreach (var msg in messages.EnumerateArray())
                        {
                            // تعامل مع الرسائل هنا
                            var senderId = msg.GetProperty("sender").GetProperty("id").GetString();
                            var messageText = msg.GetProperty("message").GetProperty("text").GetString();
                            Console.WriteLine($"Message from {senderId}: {messageText}");
                        }
                    }
                }
            }

            await Task.CompletedTask;
        }
    }
}
