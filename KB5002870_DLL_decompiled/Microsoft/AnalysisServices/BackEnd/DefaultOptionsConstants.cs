namespace Microsoft.AnalysisServices.BackEnd;

internal static class DefaultOptionsConstants
{
	internal const bool DefaultAllowBooleanColumn = false;

	internal const bool DefaultDataTypeMustBeTheSame = false;

	internal const bool DefaultTrustBigNumberCandidates = true;

	internal const long DefaultBigNumberThreshold = 100000000L;

	internal const double DefaultScoreBiasWhenDataContainmentIsSufficient = 0.3;

	internal const double DefaultScorePenaltyForReversedEdge = 0.2;

	internal const double DefaultMinNameSimilarityForIntegerColumn = 0.7;

	internal const double CandidateLocalScoreThresholdLow = 0.5;

	internal const double CandidateLocalScoreThresholdHigh = 0.7;

	internal const double DefaultFromColumnNameToColumnNameWeight = 0.35;

	internal const double DefaultFromColumnNameToTableNameWeight = 0.35;

	internal const double DefaultFromColumnNameToCombinedNameWeight = 0.1;

	internal const double DefaultMutualContainmentWeight = 0.2;

	internal const double DefaultKeyKeyJoinWeight = -0.2;

	internal const bool DefaultEnableSampleProbingVerification = true;

	internal const bool DefaultEnableMinHashVerification = false;

	internal const bool DefaultEnableFullJoinVerification = true;

	internal const int DefaultNumOfProbes = 10;

	internal const int DefaultNumOfSignatures = 100;

	internal const double DefaultMaxScoreDiffForParallelEdges = 0.1;

	internal const double DefaultMaxScoreDiffForCycle = 0.2;

	internal const double DefaultMaxScoreDiffForMultiPaths = 0.2;

	internal const ConflictCasePruningAction DefaultPruneParallelEdge = ConflictCasePruningAction.PruneWhenScoreIsMuchLower;

	internal const ConflictCasePruningAction DefaultPruneCycle = ConflictCasePruningAction.PruneWhenScoreIsMuchLower;

	internal const ConflictCasePruningAction DefaultPruneMultiPath = ConflictCasePruningAction.DoNotPrune;

	internal const ConflictCasePruningAction DefaultPruneDuplicateForeignKey = ConflictCasePruningAction.PruneAlways;

	internal static string[] DefaultColumnNameBlacklist = new string[0];

	internal static long[] DefaultStepsForApproximateRelationship = new long[4] { 100L, 200L, 500L, 1000L };

	internal static double[] DefaultRatiosForApproximateRelationship = new double[5] { 0.05, 0.04, 0.03, 0.02, 0.01 };
}
