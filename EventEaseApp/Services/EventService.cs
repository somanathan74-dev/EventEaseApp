using EventEaseApp.Models;
using System;
using System.Collections.Generic;

namespace EventEaseApp.Services
{
    public class EventService
    {
        private readonly List<Event> _events = new()
        {
            new Event { Id = 1, Name = "Tech Conference", Date = DateTime.Now.AddDays(7), Location = "Chennai", Description = "Latest tech trends." },
            new Event { Id = 2, Name = "Music Festival", Date = DateTime.Now.AddDays(14), Location = "Bangalore", Description = "Live performances." }
        };

        public List<Event> GetEvents() => _events;
    }
}
