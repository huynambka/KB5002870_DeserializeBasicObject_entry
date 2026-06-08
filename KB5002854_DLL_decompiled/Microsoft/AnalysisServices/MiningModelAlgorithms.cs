namespace Microsoft.AnalysisServices;

public static class MiningModelAlgorithms
{
	public const string MicrosoftAssociationRules = "Microsoft_Association_Rules";

	public const string MicrosoftDecisionTrees = "Microsoft_Decision_Trees";

	public const string MicrosoftClustering = "Microsoft_Clustering";

	public const string MicrosoftSequenceClustering = "Microsoft_Sequence_Clustering";

	public const string MicrosoftTimeSeries = "Microsoft_Time_Series";

	public const string MicrosoftNaiveBayes = "Microsoft_Naive_Bayes";

	public const string MicrosoftNeuralNetwork = "Microsoft_Neural_Network";

	public const string MicrosoftLinearRegression = "Microsoft_Linear_Regression";

	public const string MicrosoftLogisticRegression = "Microsoft_Logistic_Regression";

	public static string[] AllValues => new string[9] { "Microsoft_Association_Rules", "Microsoft_Decision_Trees", "Microsoft_Clustering", "Microsoft_Sequence_Clustering", "Microsoft_Time_Series", "Microsoft_Naive_Bayes", "Microsoft_Neural_Network", "Microsoft_Linear_Regression", "Microsoft_Logistic_Regression" };

	public static bool IsStandardMicrosoftAlgorithm(string algorithm)
	{
		string[] allValues = AllValues;
		for (int i = 0; i < allValues.Length; i++)
		{
			if (algorithm == allValues[i])
			{
				return true;
			}
		}
		return false;
	}
}
