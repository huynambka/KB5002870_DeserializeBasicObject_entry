using System;

namespace Microsoft.AnalysisServices.Streaming;

internal static class DatabaseExtensions
{
	public static IConnection Connect(this IDatabase self)
	{
		return self.Connect(new DatabaseConnectionProperties());
	}

	public static IConnection Connect(this IDatabase self, int retries)
	{
		return self.Connect(new DatabaseConnectionProperties
		{
			Retries = retries
		});
	}

	public static IConnection Connect(this IDatabase self, TimeSpan timeout)
	{
		return self.Connect(new DatabaseConnectionProperties
		{
			Timeout = timeout
		});
	}

	public static IConnection Connect(this IDatabase self, int retries, TimeSpan timeout)
	{
		return self.Connect(new DatabaseConnectionProperties
		{
			Retries = retries,
			Timeout = timeout
		});
	}
}
