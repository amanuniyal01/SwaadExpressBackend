using System;
using System.Collections.Generic;
using System.Text;

namespace SwaadExpress.Domain.Modal.Entity
{
    public class RestaurantImagesEntity
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string PublicId { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public DateTime CreatedAt { get; set; }
        public RestaurantsEntity Restaurant { get; set; } = null!;

    }
}
