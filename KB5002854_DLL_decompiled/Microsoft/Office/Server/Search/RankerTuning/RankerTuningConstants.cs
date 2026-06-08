using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankerTuningConstants
{
	internal const int NumQueries = 100;

	internal const double WeightChangeStepSize = 0.01;

	internal const int NumResults = 10;

	internal const double DefaultWeightForFeatures = double.Epsilon;

	internal const double DefaultWeightForBM25 = 1.0;

	internal const int QLogClicksPID = 306;

	internal const int QLogSkipsPID = 307;

	internal const int QLogSiteClicksPID = 651;

	internal const int QLogSiteSkipsPID = 652;

	internal const double DefStaticValue = 0.0;

	internal const int DefBucketForBucketedStatic = 0;

	internal const int DefLangFeatureValue = 1;

	internal const int DefSocialDistFeatureValue = 1;

	internal const double DefMinSpan = 0.0;

	internal const double DefMaxMinSpan = 1.0;

	internal const double DefLengthNorm = 0.5;

	internal const int DefAParam = 1;

	internal const int DefOffsetParam = 0;

	internal const int DefSatParam = 1;

	internal const int DefBParam = 1;

	internal const int DefMaxx = 10000;

	internal const int DefMaxy = 100;

	internal const double DefFreshnessFutureValue = 0.0;

	internal const double DefFreshnessConstant = 0.2;

	internal const double DefFreshnessAgeShiftDays = 0.0;

	internal const int DefExpiredBoost = -1;

	internal const double DefBM25UnboundedW = -5.0;

	internal const double DefUseMinSpanIsExact = 1.0;

	internal const double DefUseMinSpanIsDiscounted = 1.0;

	internal const double DefDefaultFeatureValue = 0.0;

	internal const double DefAvdlValue = 1.0;

	internal const int DefDocumentsCount = 1;

	internal const int DefNumOccs = 0;

	internal const int DefStreamLength = 1;

	internal const string StaticFeatureTag = "Static";

	internal const string BucketedStaticFeatureTag = "BucketedStatic";

	internal const string BucketElementTag = "Bucket";

	internal const string BM25FFeatureTag = "BM25Main";

	internal const string MinSpanFeatureTag = "MinSpan";

	internal const string LanguageFeatureTag = "Language";

	internal const string DynamicFeatureTag = "Dynamic";

	internal const string SocialDistanceFeatureTag = "SocialDistance";

	internal const string RankingModelNNTag = "RankingModel2NN";

	internal const string HiddenNodesTag = "HiddenNodes";

	internal const string FinalLayerWeightsTag = "Layer2Weights";

	internal const string HiddenLayerWeightsTag = "Layer1Weights";

	internal const string SingleWeightTag = "Weight";

	internal const string BM25FStreamsTag = "Properties";

	internal const string BM25FSingleStreamTag = "Property";

	internal const string BucketedStaticHiddenNodeTag = "HiddenNodesAdds";

	internal const string BucketedStaticSingleHiddenNodeTag = "Add";

	internal const string ThresholdsTag = "Thresholds";

	internal const string SingleThresholdTag = "Threshold";

	internal const string NormalizationTag = "Normalize";

	internal const string NormalizationMeanAttributeName = "Mean";

	internal const string NormalizationSDevAttributeName = "SDev";

	internal const string TransformElementTag = "Transform";

	internal const string LinearTransformTag = "Linear";

	internal const string SaturatingTransformTag = "Rational";

	internal const string InvSaturatingTransformTag = "InvRational";

	internal const string LogarithmicTransformTag = "Logarithmic";

	internal const string DatetimeBoostTransformTag = "DatetimeBoost";

	internal const string FreshnessTransformTag = "Freshness";

	internal const string Transform2ElementTag = "Transform2";

	internal const string FinalLayerName = "Final";

	internal const string HiddenLayerName = "Hidden";

	internal const string SecondStageCountAttribString = "maxStageWidCount";

	internal const string SecondStageCountAttribValueString = "1000";

	internal const double InitLearningRate = 0.001;

	internal const double RateReductionFlip = 0.05;

	internal const double WeightRestartNoiseVariance = 0.001;

	internal const int NumEpochs = 128;

	internal const int MinRestartPeriod = 128;

	internal const int Seed = 0;

	internal const TrainMetrics ValidateRankMetric = TrainMetrics.Ndcg10;

	internal const TrainMetrics TrainRankMetric = TrainMetrics.Ndcg10;

	internal const int DefaultMaxNumQueries = int.MaxValue;

	internal const int DefaultMaxNumRandoms = 0;

	internal const string TrainSplitName = "Train";

	internal const int ZeroMaxDCG = 0;

	internal const string FeatureSourceType = "Microsoft.Office.Server.Search.RankerTuning.TermCountFromExtFtrsFeatureSource,Microsoft.Office.Server.Search";

	internal const double DoubleComparisonTolerance = 0.0001;

	internal const double TargetBoundForNormalisation = 3.0;

	internal const string InvSatLayerType = "Microsoft.Office.Server.Search.RankerTuning.InvSatLayer";

	internal const string SatLayerType = "Microsoft.Office.Server.Search.RankerTuning.SatLayer";

	internal const string LogLayerType = "Microsoft.Office.Server.Search.RankerTuning.LogLayer";

	internal const string LinearTransLayerType = "Microsoft.Office.Server.Search.RankerTuning.LinearTransLayer";

	internal const string LinearLayerType = "Microsoft.Office.Server.Search.RankerTuning.LinearLayer";

	internal const string BM25FLayerType = "Microsoft.Office.Server.Search.RankerTuning.BM25FLayer";

	internal const string MinSpanLayerType = "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer";

	internal const string LogisticLayerType = "Microsoft.Office.Server.Search.RankerTuning.LogisticLinearLayer";

	internal const string DateTimeBoostLayerType = "Microsoft.Office.Server.Search.RankerTuning.DateTimeBoostLayer";

	internal const string FreshnessLayerType = "Microsoft.Office.Server.Search.RankerTuning.FreshnessLayer";

	internal const string LogOddsClickLayerType = "Microsoft.Office.Server.Search.RankerTuning.LogOddsClickLayer";

	internal static bool RestrictToLinearModels = true;

	internal static int[] DefaultGainsVector = new int[6] { 0, 0, 0, 3, 7, 15 };

	internal static double[] DefaultRankCoefficients = new double[10] { 1.0, 0.630929754, 0.5, 0.430676558, 0.386852807, 0.356207187, 0.333333333, 0.315464877, 0.301029996, 0.289064826 };

	internal static Guid ExtractionModelGuid = Guid.Parse("FCB637D2-D26B-43CA-AF16-222A659532BC");

	internal static Guid DefaultTenantId = SearchObjectOwner.DefaultTenantId;

	internal static string LanguageIdQueryContextKey = "LanguageId";

	internal static string UserIdQueryContextKey = "UserId";

	internal static string ClicksOnHeadQueriesSetName = "Clicks on Head Queries";

	internal static int ClickCountThresholdForGood = 2;

	internal static int MaxNumQueryTerms = 13;

	internal static string DocCountsFeatureNamePrefix = "DocumentCounts";

	internal static string NumOccsFeatureNamePrefix = "NumberOfOccurrences";

	internal static string StreamLengthFeatureNamePrefix = "StreamLength";

	internal static string NumQueryTermsFeatureName = "NumQueryTerms";

	internal static string NumDocsFeatureName = "NumDocs";

	internal static string AVDLFeatureName = "AverageLength";

	internal static int NotApplicablePID = -1;

	internal static int BodyPID = 1;

	internal static string BodyFriendlyName = "body";

	internal static int LanguagePropertyPID = 5;

	internal static int SocialDistancePID = 2147418088;

	internal static string SocialDistanceFriendlyName = "SocialDistance";

	internal static int SocialDistanceDefaultVal = 0;

	internal static double UndefinedValue = double.NaN;

	internal static double SigmoidAbsXBound = 100.0;

	internal static int MinNumQueriesForAutoTune = 10;

	internal static int MinNumQDocsPerQueryForAutoTune = 10;

	internal static int NumFeaturesToSuggest = 10;

	internal static int CleanupJobPeriodicityInDays = 30;

	internal static bool ResetUnpinnedFeatures = true;

	internal static readonly bool DefaultTrainAll = false;

	internal static double[] RankCoefficients(int toRank)
	{
		double[] array = new double[toRank];
		double num = Math.Log(2.0);
		for (int i = 0; i < toRank; i++)
		{
			array[i] = num / Math.Log(2 + i);
		}
		return array;
	}
}
