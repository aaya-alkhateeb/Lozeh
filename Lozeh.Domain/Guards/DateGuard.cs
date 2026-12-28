using System;

namespace Lozeh.Domain.Guards;

public static class DateGuard
{
    public static void Validate(DateTime value)
    {
        if (value == default || value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("A valid UTC timestamp is required.");
        }
    }
}