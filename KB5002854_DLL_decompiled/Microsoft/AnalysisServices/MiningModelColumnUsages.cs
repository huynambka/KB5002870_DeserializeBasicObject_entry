namespace Microsoft.AnalysisServices;

public static class MiningModelColumnUsages
{
	public const string Key = "Key";

	public const string Input = "Input";

	public const string Predict = "Predict";

	public const string PredictOnly = "PredictOnly";

	public static string[] AllValues => new string[4] { "Key", "Input", "Predict", "PredictOnly" };
}
