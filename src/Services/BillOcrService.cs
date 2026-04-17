using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Chat;
using Personal_Budget_Tracker_Api.Model;
using Personal_Budget_Tracker_Api.Entity;
using System.ClientModel;
using System.Text.Json;

namespace Personal_Budget_Tracker_Api.Services
{
    public class BillOcrService : IBillOcrService
    {
        private readonly ChatClient chatClient;
        private readonly DBContext context;
        private readonly JsonSerializerOptions jsonSerializer;

        public BillOcrService(IConfiguration configuration,DBContext context, JsonSerializerOptions jsonSerializer)
        {
            var key = configuration["AppSettings:GroqKey"];

            var openAiClient = new OpenAIClient(
                new ApiKeyCredential(key),
                new OpenAIClientOptions
                {
                    Endpoint = new Uri("https://api.groq.com/openai/v1")
                }
            );

            chatClient = openAiClient.GetChatClient("meta-llama/llama-4-scout-17b-16e-instruct");
            this.context = context;
            this.jsonSerializer = jsonSerializer;
        }

        public async Task<Bill> ProcessBillImageAsync(Stream imageStream, string fileName)
        {
            using var ms = new MemoryStream();
            await imageStream.CopyToAsync(ms);
            byte[] imageBytes = ms.ToArray();

            string mimeType = fileName.ToLower().EndsWith(".png") ? "image/png" : "image/jpeg";

            string prompt = @"Extract data from this bill/receipt image. 
            Return ONLY JSON matching this exact structure (no markdown, no explanation, no extra text):
            {
                ""StoreName"": ""string"",
                ""TransactionDate"": ""ISO-8601 string"",
                ""TotalAmount"": 0.00,
                ""Currency"": ""string"",
                ""Items"": [
                    { ""Description"": ""string"", ""Quantity"": 1, ""UnitPrice"": 0.00, ""LineTotal"": 0.00 }
                ]
            }";

            try
            {
                var messages = new List<ChatMessage>
                {
                    new UserChatMessage(
                        ChatMessageContentPart.CreateTextPart(prompt),
                        ChatMessageContentPart.CreateImagePart(
                            BinaryData.FromBytes(imageBytes), mimeType
                        )
                        
                    )
                };

                ChatCompletion response = await chatClient.CompleteChatAsync(messages);
                string rawResponse = response.Content[0].Text;

                string cleanJson = rawResponse
                    .Replace("```json```", "")
                    .Replace("```", "")
                    .Trim();

                
                var bill = JsonSerializer.Deserialize<Bill>(cleanJson, jsonSerializer);
                context.bills.Add(bill);
                await context.SaveChangesAsync();

                return bill ?? throw new Exception("AI returned empty data.");
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("DB Error: " + ex.InnerException?.Message);
            }
        }
    }
}