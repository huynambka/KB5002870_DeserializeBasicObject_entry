using System.Globalization;

namespace Microsoft.AnalysisServices;

public static class MiningStructureColumnContents
{
	public const string Discrete = "Discrete";

	public const string Continuous = "Continuous";

	public const string Discretized = "Discretized";

	public const string Ordered = "Ordered";

	public const string Cyclical = "Cyclical";

	public const string Probability = "Probability";

	public const string Variance = "Variance";

	public const string StdDev = "StdDev";

	public const string ProbabilityVariance = "ProbabilityVariance";

	public const string ProbabilityStdDev = "ProbabilityStdDev";

	public const string Support = "Support";

	public const string KeySequence = "Key Sequence";

	public const string KeyTime = "Key Time";

	public const string Key = "Key";

	public static string[] KeyStandardContents => new string[3] { "Key", "Key Sequence", "Key Time" };

	public static string[] KeyHoldoutContents => new string[2] { "Key", "Key Sequence" };

	public static string[] GetStandardContents(string columnType)
	{
		if (string.Compare(columnType, "Boolean", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return new string[1] { "Discrete" };
		}
		if (string.Compare(columnType, "Text", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return new string[2] { "Discrete", "Discretized" };
		}
		if (string.Compare(columnType, "Double", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(columnType, "Long", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return new string[5] { "Discrete", "Continuous", "Discretized", "Ordered", "Cyclical" };
		}
		if (string.Compare(columnType, "Date", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return new string[3] { "Discrete", "Continuous", "Discretized" };
		}
		if (string.Compare(columnType, "Binary", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return new string[5] { "Discrete", "Continuous", "Discretized", "Ordered", "Cyclical" };
		}
		return new string[0];
	}
}
