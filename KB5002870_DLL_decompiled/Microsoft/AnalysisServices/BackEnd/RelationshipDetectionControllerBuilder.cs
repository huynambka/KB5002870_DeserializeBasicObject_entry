using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionControllerBuilder
{
	internal static RelationshipDetectionController BuildRelationshipDetectionController(RelationshipDetectionOptions options)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		RelationshipDetectionController relationshipDetectionController = new RelationshipDetectionController();
		DefaultCandidateGenerationSimpleTests defaultCandidateGenerationSimpleTests = new DefaultCandidateGenerationSimpleTests();
		defaultCandidateGenerationSimpleTests.AllowBooleanColumn = options.AllowBooleanColumn;
		defaultCandidateGenerationSimpleTests.DataTypeMustBeTheSame = options.DataTypeMustBeTheSame;
		if (options.ColumnNameBlacklist != null)
		{
			foreach (string item5 in options.ColumnNameBlacklist)
			{
				if (!string.IsNullOrEmpty(item5))
				{
					defaultCandidateGenerationSimpleTests.AddColumnNameToBlacklist(item5);
				}
			}
		}
		relationshipDetectionController.CandidateGenerationTest = defaultCandidateGenerationSimpleTests;
		relationshipDetectionController.Tokenizer = new Tokenizer();
		LocalRanker localRanker = new LocalRanker();
		localRanker.FromColumnNameToColumnNameWeight = options.FromColumnNameToColumnNameWeightForIntegerColumn;
		localRanker.FromColumnNameToTableNameWeight = options.FromColumnNameToTableNameWeightForIntegerColumn;
		localRanker.FromColumnNameToCombinedNameWeight = options.FromColumnNameToCombinedNameWeightForIntegerColumn;
		localRanker.MutualContainmentWeight = options.MutualContainmentWeightForIntegerColumn;
		localRanker.KeyKeyJoinWeight = options.KeyKeyJoinWeightForIntegerColumn;
		localRanker.TokenSimilarityFunction = new JaroWinklerSimilarity();
		relationshipDetectionController.IntegerColumnRanker = localRanker;
		LocalRanker localRanker2 = new LocalRanker();
		localRanker2.FromColumnNameToColumnNameWeight = options.FromColumnNameToColumnNameWeightForStringColumn;
		localRanker2.FromColumnNameToTableNameWeight = options.FromColumnNameToTableNameWeightForStringColumn;
		localRanker2.FromColumnNameToCombinedNameWeight = options.FromColumnNameToCombinedNameWeightForStringColumn;
		localRanker2.MutualContainmentWeight = options.MutualContainmentWeightForStringColumn;
		localRanker2.KeyKeyJoinWeight = options.KeyKeyJoinWeightForStringColumn;
		localRanker2.TokenSimilarityFunction = new JaroWinklerSimilarity();
		relationshipDetectionController.StringColumnRanker = localRanker2;
		NameSimilarityLocalPruner nameSimilarityLocalPruner = new NameSimilarityLocalPruner();
		nameSimilarityLocalPruner.MinNameSimilarityForIntegerColumn = options.MinNameSimilarityForIntegerColumn;
		relationshipDetectionController.LocalPruner = nameSimilarityLocalPruner;
		if (options.EnableSampleProbingVerificationForIntegerColumn)
		{
			ColumnSampleContainmentVerifier columnSampleContainmentVerifier = new ColumnSampleContainmentVerifier();
			columnSampleContainmentVerifier.NumProbes = options.NumOfProbesForIntegerColumn;
			relationshipDetectionController.IntegerColumnVerifiers.Add(columnSampleContainmentVerifier);
		}
		if (options.EnableMinHashVerificationForIntegerColumn)
		{
			ColumnSignatureComparisonVerifier item = new ColumnSignatureComparisonVerifier(options.NumOfSignaturesForIntegerColumn);
			relationshipDetectionController.IntegerColumnVerifiers.Add(item);
		}
		if (options.EnableFullJoinVerificationForIntegerColumn)
		{
			ColumnExactContainmentVerifier item2 = new ColumnExactContainmentVerifier();
			relationshipDetectionController.IntegerColumnVerifiers.Add(item2);
		}
		if (options.EnableSampleProbingVerificationForStringColumn)
		{
			ColumnSampleContainmentVerifier columnSampleContainmentVerifier2 = new ColumnSampleContainmentVerifier();
			columnSampleContainmentVerifier2.NumProbes = options.NumOfProbesForStringColumn;
			relationshipDetectionController.StringColumnVerifiers.Add(columnSampleContainmentVerifier2);
		}
		if (options.EnableMinHashVerificationForStringColumn)
		{
			ColumnSignatureComparisonVerifier item3 = new ColumnSignatureComparisonVerifier(options.NumOfSignaturesForStringColumn);
			relationshipDetectionController.StringColumnVerifiers.Add(item3);
		}
		if (options.EnableFullJoinVerificationForStringColumn)
		{
			ColumnExactContainmentVerifier item4 = new ColumnExactContainmentVerifier();
			relationshipDetectionController.StringColumnVerifiers.Add(item4);
		}
		long[] stepsForIntegerColumnApproximateRelationship = options.StepsForIntegerColumnApproximateRelationship;
		double[] ratiosForIntegerColumnApproximateRelationship = options.RatiosForIntegerColumnApproximateRelationship;
		relationshipDetectionController.IntegerColumnApproxRelationshipPolicy = new ApproximateRelationshipPolicy(stepsForIntegerColumnApproximateRelationship, ratiosForIntegerColumnApproximateRelationship);
		long[] stepsForStringColumnApproximateRelationship = options.StepsForStringColumnApproximateRelationship;
		double[] ratiosForStringColumnApproximateRelationship = options.RatiosForStringColumnApproximateRelationship;
		relationshipDetectionController.StringColumnApproxRelationshipPolicy = new ApproximateRelationshipPolicy(stepsForStringColumnApproximateRelationship, ratiosForStringColumnApproximateRelationship);
		DataFactorPolicy dataFactorPolicy = new DataFactorPolicy();
		dataFactorPolicy.TrustBigNumberCandidates = options.TrustBigNumberCandidates;
		dataFactorPolicy.BigNumberThreshold = options.BigNumberThreshold;
		dataFactorPolicy.ScoreBias = options.ScoreBiasWhenDataContainmentIsSufficient;
		relationshipDetectionController.DataFactorPolicy = dataFactorPolicy;
		return relationshipDetectionController;
	}
}
