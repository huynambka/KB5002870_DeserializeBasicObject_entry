namespace Microsoft.AnalysisServices;

public static class MiningStructureColumnDiscretizationMethods
{
	public const string Automatic = "Automatic";

	public const string EqualAreas = "EqualAreas";

	public const string Clusters = "Clusters";

	public const string Thresholds = "Thresholds";

	public const string EqualRanges = "EqualRanges";

	public static string[] AllValues => new string[5] { "Automatic", "EqualAreas", "Clusters", "Thresholds", "EqualRanges" };
}
