using ProjektServerApp.Data;

namespace ProjektServerApp.Services
{
    public class EventService
    {
        private readonly AppDbContext _db;

        public EventService(AppDbContext db) => _db = db;

        public async Task Log(string description, string? userLogin = null)
        {
            _db.EventLogs.Add(new EventLog
            {
                Description = description,
                UserLogin = userLogin
            });
            await _db.SaveChangesAsync();
        }
    }
}