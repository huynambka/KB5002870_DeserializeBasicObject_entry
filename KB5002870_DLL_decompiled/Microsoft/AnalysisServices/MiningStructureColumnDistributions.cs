namespace Microsoft.AnalysisServices;

public static class MiningStructureColumnDistributions
{
	public const string Normal = "Normal";

	public const string Uniform = "Uniform";

	public static string[] AllValues => new string[2] { "Normal", "Uniform" };
}
