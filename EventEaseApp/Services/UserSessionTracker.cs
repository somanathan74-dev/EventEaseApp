using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    namespace EventEase.Services
    {
        public class UserSessionTracker
        {
            private readonly Dictionary<int, List<Registration>> registrations = new();

            public void RegisterUser(int eventId, Registration form)
            {
                if (!registrations.ContainsKey(eventId))
                    registrations[eventId] = new List<Registration>();

                registrations[eventId].Add(form);
            }

            public IEnumerable<Registration> GetRegistrations(int eventId)
            {
                return registrations.ContainsKey(eventId) ? registrations[eventId] : Enumerable.Empty<Registration>();
            }
        }
    }

}
