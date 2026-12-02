using System.Collections.Generic;

namespace APIGigaChatImage.Models
{
    public class Request
    {
        public string model { get; set; } = string.Empty;
        public List<Message> messages { get; set; } = new();
        public string function_call { get; set; } = "auto";

        public class Message
        {
            public string role { get; set; } = string.Empty;
            public string content { get; set; } = string.Empty;
        }
    }
}
