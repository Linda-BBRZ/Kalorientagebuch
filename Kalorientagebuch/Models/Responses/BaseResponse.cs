using Microsoft.AspNetCore.Mvc.Rendering;

namespace Kalorientagebuch.Models.Responses
{
    public record BaseResponse
    {
        public SelectList? Categories { get; set; }

    }
}
