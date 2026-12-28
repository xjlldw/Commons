using System;
using System.Linq;
using CG.Commons.Extensions;
using Xunit;

namespace CG.Commons.Test.Extensions
{
    public class DataTimeExtensionsTests
    {
        [Fact]
        public void ToTimeZone_HandlesDuplicateStandardNames()
        {
            var timezone = TimeZoneInfo.GetSystemTimeZones()
                .GroupBy(timeZone => timeZone.StandardName)
                .OrderByDescending(group => group.Count())
                .First();

            var utcTime = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var result = utcTime.ToTimeZone(timezone.Key);

            var expected = TimeZoneInfo.ConvertTime(utcTime, timezone.First());
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ToTimeZone_ResolvesTimeZoneIds()
        {
            var utcTime = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);

            var result = utcTime.ToTimeZone(TimeZoneInfo.Utc.Id);

            Assert.Equal(utcTime, result);
        }
    }
}
