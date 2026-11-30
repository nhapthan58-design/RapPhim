using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    [Collection("Sequential")]
    public class SqlLichChieuRepositoryTests
    {
        private static int _dayCounter;
        private readonly SqlTestDatabase _db;

        public SqlLichChieuRepositoryTests(SqlTestDatabase db) => _db = db;

        /// <summary>A unique far-future day per call so tests never collide with each other or with seed data.</summary>
        private static DateTime NewDay() => new DateTime(2032, 1, 1).AddDays(Interlocked.Increment(ref _dayCounter));

        private SqlLichChieuRepository NewRepo() => new(_db.ConnectionString);

        private static LichChieu Item(int phim, int phong, DateTime bd, int phut = 120, int ve = 0) => new()
        {
            MaPhim = phim, MaPhong = phong, GioBatDau = bd, GioKetThuc = bd.AddMinutes(phut), SoVeDaBan = ve
        };

        [SqlFact]
        public void LoadAll_ReturnsSeededRows_WithJoinedNames()
        {
            var all = NewRepo().LoadAll();
            Assert.True(all.Count >= 5);

            var first = all.First(l => l.MaLichChieu == 1);
            Assert.False(string.IsNullOrWhiteSpace(first.TenPhim));
            Assert.False(string.IsNullOrWhiteSpace(first.TenPhong));
            Assert.True(first.ThoiLuongPhim > 0);
            Assert.Equal(25, first.SoVeDaBan);
        }

        [SqlFact]
        public void HasData_IsTrue_SoSampleDataIsNeverSeeded() => Assert.True(NewRepo().HasData());

        [SqlFact]
        public void Insert_ReturnsIdentity_AndJoinedFields()
        {
            var repo = NewRepo();
            var stored = repo.Insert(Item(2, 1, NewDay().AddHours(10), 132));

            Assert.True(stored.MaLichChieu > 5);
            Assert.False(string.IsNullOrWhiteSpace(stored.TenPhim));
            Assert.False(string.IsNullOrWhiteSpace(stored.TenPhong));
            Assert.Equal(132, stored.ThoiLuongPhim);
            Assert.Contains(repo.LoadAll(), l => l.MaLichChieu == stored.MaLichChieu);
        }

        [SqlFact]
        public void Insert_Overlapping_ThrowsXungDot_AndAddsNothing()
        {
            var repo = NewRepo();
            var day = NewDay();
            var first = repo.Insert(Item(1, 1, day.AddHours(10)));
            int before = repo.LoadAll().Count;

            var ex = Assert.Throws<XungDotLichException>(() => repo.Insert(Item(2, 1, day.AddHours(11))));
            Assert.Equal(first.MaLichChieu, ex.LichXungDot.MaLichChieu);
            Assert.Equal(before, repo.LoadAll().Count);
        }

        [SqlFact]
        public void Insert_BufferBoundary_MatchesInMemoryRule()
        {
            var repo = NewRepo();
            var day = NewDay();
            repo.Insert(Item(1, 2, day.AddHours(10), 120));     // 10:00 - 12:00

            // 12:14 is inside the 15 minute cleaning gap -> conflict
            Assert.Throws<XungDotLichException>(() => repo.Insert(Item(2, 2, day.AddHours(12).AddMinutes(14), 60)));
            // exactly 12:15 -> allowed
            var ok = repo.Insert(Item(2, 2, day.AddHours(12).AddMinutes(15), 60));
            Assert.True(ok.MaLichChieu > 0);
            // ends exactly 15 minutes before 10:00 (09:45 + 15 = 10:00) -> allowed
            var before = repo.Insert(Item(3, 2, day.AddHours(8), 105));
            Assert.True(before.MaLichChieu > 0);
        }

        [SqlFact]
        public void Insert_SameTimeDifferentRoom_IsAllowed()
        {
            var repo = NewRepo();
            var day = NewDay();
            repo.Insert(Item(1, 1, day.AddHours(10)));
            var other = repo.Insert(Item(1, 3, day.AddHours(10)));
            Assert.True(other.MaLichChieu > 0);
        }

        [SqlFact]
        public void Update_IgnoresItself_AndPersistsSoVeDaBan()
        {
            var repo = NewRepo();
            var stored = repo.Insert(Item(1, 1, NewDay().AddHours(10)));

            // Shift by 30 minutes (overlaps its own old slot) and record 7 tickets.
            stored.GioBatDau = stored.GioBatDau.AddMinutes(30);
            stored.GioKetThuc = stored.GioKetThuc.AddMinutes(30);
            stored.SoVeDaBan = 7;
            repo.Update(stored);

            var reloaded = repo.LoadAll().First(l => l.MaLichChieu == stored.MaLichChieu);
            Assert.Equal(stored.GioBatDau, reloaded.GioBatDau);
            Assert.Equal(7, reloaded.SoVeDaBan);
        }

        [SqlFact]
        public void Update_IntoConflict_ThrowsXungDot()
        {
            var repo = NewRepo();
            var day = NewDay();
            repo.Insert(Item(1, 1, day.AddHours(10)));                  // 10:00 - 12:00
            var movable = repo.Insert(Item(2, 1, day.AddHours(15)));    // 15:00 - 17:00

            movable.GioBatDau = day.AddHours(11);
            movable.GioKetThuc = day.AddHours(13);
            Assert.Throws<XungDotLichException>(() => repo.Update(movable));
        }

        [SqlFact]
        public void Update_MissingId_ThrowsKeyNotFound()
        {
            var ghost = Item(1, 1, NewDay().AddHours(10));
            ghost.MaLichChieu = 987654;
            Assert.Throws<KeyNotFoundException>(() => NewRepo().Update(ghost));
        }

        [SqlFact]
        public void Delete_RemovesRow_AndMissingIdIsHarmless()
        {
            var repo = NewRepo();
            var stored = repo.Insert(Item(1, 1, NewDay().AddHours(10)));

            repo.Delete(stored.MaLichChieu);
            Assert.DoesNotContain(repo.LoadAll(), l => l.MaLichChieu == stored.MaLichChieu);

            repo.Delete(987654);   // no-op
        }

        [SqlFact]
        public void Delete_ShowtimeWithSoldTickets_IsRefusedByTheDatabase()
        {
            // Seed showtime #1 has rows in table Ve (foreign key).
            var repo = NewRepo();
            Assert.Throws<InvalidOperationException>(() => repo.Delete(1));
            Assert.Contains(repo.LoadAll(), l => l.MaLichChieu == 1);
        }

        [SqlFact]
        public void InsertUnknownMovie_FailsWithoutCrashingTheApp()
        {
            var repo = NewRepo();
            Assert.ThrowsAny<Exception>(() => repo.Insert(Item(9999, 1, NewDay().AddHours(10))));
        }

        /// <summary>
        /// The core guarantee: several machines (separate connections) saving the same slot at the same time
        /// must result in exactly ONE saved showtime; everyone else gets a conflict, nobody gets a crash.
        /// </summary>
        [SqlFact]
        public void ConcurrentInserts_SameRoomSameTime_ExactlyOneWins()
        {
            var day = NewDay();
            const int machines = 6;
            using var gate = new ManualResetEventSlim(false);

            var tasks = Enumerable.Range(0, machines).Select(_ => Task.Run(() =>
            {
                var repo = NewRepo();            // own connection per "machine"
                gate.Wait();
                try
                {
                    repo.Insert(Item(1, 4, day.AddHours(10)));
                    return "ok";
                }
                catch (XungDotLichException)
                {
                    return "conflict";
                }
            })).ToArray();

            gate.Set();
            Task.WaitAll(tasks);
            var results = tasks.Select(t => t.Result).ToList();

            Assert.Equal(1, results.Count(r => r == "ok"));
            Assert.Equal(machines - 1, results.Count(r => r == "conflict"));
            Assert.Equal(1, NewRepo().LoadAll().Count(l => l.MaPhong == 4 && l.GioBatDau == day.AddHours(10)));
        }
    }
}
