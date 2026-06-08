using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public interface ITimeZoneConverter
{
	DateTime LocalTimeToUtc(DateTime dateTime);

	DateTime UtcToLocalTime(DateTime dateTime);
}
