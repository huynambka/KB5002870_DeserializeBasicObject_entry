using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RunParameters : NamedID<int>
{
	internal Guid RankerModelID;

	internal string CrankRankerTemplateFile;

	internal bool RestrictToLinearModels;

	internal bool ResetUnpinnedFeaturesToZero;

	internal double RateReductionFlip;

	internal double InitLearningRate;

	internal double WeightRestartNoiseVariance;

	internal int MinRestartPeriod;

	internal int NumEpochs;

	internal int Seed;

	internal TrainMetrics ValidateRankMetric;

	internal TrainMetrics TrainRankMetric;

	internal string SweepLayer;

	internal string SweepParameter;

	internal string SweepRange;
}
