using System.Collections.Generic;

namespace APIGigaChatImage.Models.Response
{
    public class ResponseMessage
    {
        public List<Choice> choices { get; set; } = new();

        public class Choice
        {
            public Request.Message message { get; set; } = new();
        }
    }
}
