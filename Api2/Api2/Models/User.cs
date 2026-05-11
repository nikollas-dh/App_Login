using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Api.Models;

public partial class User
{
    public long Id { get; set; }

    public Guid Guid { get; set; }

    public long UserTypeId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public bool Gender { get; set; }

    public DateOnly BirthDate { get; set; }

    public int FamilyCount { get; set; }

    [JsonIgnore]
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [JsonIgnore]
    public virtual ICollection<ItemScore> ItemScores { get; set; } = new List<ItemScore>();
    
    [JsonIgnore]
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    
    [JsonIgnore]
    public virtual UserType UserType { get; set; } = null!;
}
