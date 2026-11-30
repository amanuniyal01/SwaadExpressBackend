using System;
using System.Collections.Generic;
using System.Text;

namespace SwaadExpress.Domain.Modal.Entity
{
    public class RestaurantsEntity
    {

        public Guid Id { get; set; }
        public string RestaurantName { get; set; }
        public string RestaurantHindiName { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Pincode { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string CuisineType { get; set; } = string.Empty;
        public bool IsPureVeg { get; set; } = true;
        public decimal? PriceForTwo { get; set; }
        public decimal AverageRating { get; set; }
        public bool IsActive { get; set; } = true;
        public TimeOnly? OpeningAt { get; set; }
        public TimeOnly? ClosesAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<RestaurantImagesEntity> RestaurantImages { get; set; } = new List<RestaurantImagesEntity>();
    }
}
