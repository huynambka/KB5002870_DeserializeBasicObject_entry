namespace Microsoft.AnalysisServices;

public static class MiningModelingFlags
{
	public const string ModelExistenceOnly = "MODEL_EXISTENCE_ONLY";

	public const string NotNull = "NOT NULL";

	public const string Regressor = "REGRESSOR";

	public static string[] MiningStructureColumnValues => new string[1] { "NOT NULL" };
}
