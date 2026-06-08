using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Search.ClickPredict.Collections;
using Microsoft.Office.Server.Search.ClickPredict.Features;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class ProbitModel<TData>
{
	private class Predictor : IPredictor<TData>
	{
		private IFeature<TData>[] features;

		private double betaSquared;

		private GaussianWithTime[] beliefCache;

		private GaussianRandomSampler sampler = new GaussianRandomSampler((int)DateTime.Now.Ticks);

		private void GetBeliefs(TData value, GaussianWithTime[] buffer)
		{
			for (int i = 0; i < features.Length; i++)
			{
				ref GaussianWithTime reference = ref buffer[i];
				reference = features[i].GetBelief(value);
			}
		}

		public Predictor(IFeature<TData>[] features, double betaSquared)
		{
			this.features = features;
			this.betaSquared = betaSquared;
			beliefCache = new GaussianWithTime[features.Length];
		}

		public double MeanPredictedProbClick(TData value)
		{
			GetBeliefs(value, beliefCache);
			return Probit.MeanPredictedProbClick(beliefCache, betaSquared);
		}

		public ClickProbabilityDistribution PredictedProbClickDistribution(TData value, double significanceLevel)
		{
			GetBeliefs(value, beliefCache);
			double mean = Probit.MeanPredictedProbClick(beliefCache, betaSquared);
			double median = Probit.MedianPredictedProbClick(beliefCache, betaSquared);
			ConfidenceInterval confidenceInterval = Probit.ConfidenceIntervalPredictedProbClick(beliefCache, betaSquared, significanceLevel);
			double totalMu = beliefCache.Sum((GaussianWithTime belief) => belief.Value.Mu);
			double totalSigmaSquared = beliefCache.Sum((GaussianWithTime belief) => belief.Value.Variance);
			return new ClickProbabilityDistribution(mean, median, confidenceInterval.Lower, confidenceInterval.Upper, significanceLevel, totalMu, totalSigmaSquared);
		}

		public ClickProbabilityDistribution PredictedProbClickDistribution(TData value)
		{
			return PredictedProbClickDistribution(value, 0.5);
		}

		public double SampleProbClick(TData value)
		{
			GetBeliefs(value, beliefCache);
			return Probit.SampleProbClick(beliefCache, betaSquared, sampler);
		}
	}

	private const int HistogramShrinkValueCountThreshold = 1000000;

	private const double HistogramShrinkBucketSize = 1E-08;

	private const int HistogramShrinkBucketCount = 10000000;

	private double betaSquared;

	private GaussianWithTime[] beliefCache;

	private GaussianRandomSampler sampler = new GaussianRandomSampler(42);

	private PredictionStatistics trainingStatistics;

	public ModelParameters Parameters { get; set; }

	public PredictionStatistics TrainingStatistics
	{
		get
		{
			return trainingStatistics ?? (trainingStatistics = new PredictionStatistics(100000));
		}
		set
		{
			trainingStatistics = value;
		}
	}

	public ModuloTimeOption LatestTime { get; set; }

	public IFeature<TData>[] Features { get; private set; }

	private void GetBeliefs(TData value, GaussianWithTime[] buffer)
	{
		for (int i = 0; i < Features.Length; i++)
		{
			ref GaussianWithTime reference = ref buffer[i];
			reference = Features[i].GetBelief(value);
		}
	}

	private void GetCachedBeliefs(TData value, GaussianWithTime[] buffer)
	{
		for (int i = 0; i < Features.Length; i++)
		{
			ref GaussianWithTime reference = ref buffer[i];
			reference = Features[i].GetCachedBelief(value);
		}
	}

	private void SetCachedBeliefs(GaussianWithTime[] beliefs)
	{
		for (int i = 0; i < Features.Length; i++)
		{
			Features[i].SetCachedBelief(beliefs[i]);
		}
	}

	private long ShrinkToSerializedSizeExact(long desiredSizeBytes, double minDistance, double maxDistance)
	{
		long num = 0L;
		long num2 = 0L;
		List<SerializedShrinkageCost> list = new List<SerializedShrinkageCost>();
		foreach (SerializedShrinkageCost item in Features.SelectMany((IFeature<TData> feature) => feature.GetSerializedShrinkageCosts()))
		{
			num += item.SerializedSize;
			if (item.ShrinkageDistance < minDistance)
			{
				num2 += item.SerializedSize;
			}
			else if (item.ShrinkageDistance < maxDistance)
			{
				list.Add(item);
			}
		}
		if (num > desiredSizeBytes)
		{
			list.Sort((SerializedShrinkageCost cost1, SerializedShrinkageCost cost2) => cost1.ShrinkageDistance.CompareTo(cost2.ShrinkageDistance));
			long num3 = num - desiredSizeBytes;
			long num4 = num2;
			double epsilon = minDistance;
			foreach (SerializedShrinkageCost item2 in list)
			{
				epsilon = item2.ShrinkageDistance;
				num4 += item2.SerializedSize;
				if (num4 > num3)
				{
					break;
				}
			}
			ForceShrink(epsilon);
			return num - num4;
		}
		return num;
	}

	public ProbitModel(ModelParameters parameters, IEnumerable<IFeature<TData>> features)
	{
		Features = features.ToArray();
		Parameters = parameters;
		beliefCache = new GaussianWithTime[Features.Length];
		betaSquared = PriorDistributions.BetaSquared(Features.Length, parameters.NoiseRatio);
		Type genericTypeDefinition = typeof(DictionaryFeature<int, int, CloneableDictionary<int, GaussianWithTime>>).GetGenericTypeDefinition();
		Type genericTypeDefinition2 = typeof(DictionaryDeltaFeature<int, int, CloneableDictionary<int, GaussianWithTime>>).GetGenericTypeDefinition();
		IFeature<TData>[] features2 = Features;
		foreach (IFeature<TData> feature in features2)
		{
			if (!(feature is BiasFeature<TData>) && !(feature is BiasDeltaFeature<TData>) && !(feature.GetType().GetGenericTypeDefinition() == genericTypeDefinition) && !(feature.GetType().GetGenericTypeDefinition() == genericTypeDefinition2))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Custom feature implementations are not allowed (feature = {0}).", new object[1] { feature.Name }), "features");
			}
		}
	}

	public double MeanPredictedProbClick(TData value)
	{
		GetBeliefs(value, beliefCache);
		return Probit.MeanPredictedProbClick(beliefCache, betaSquared);
	}

	public ClickProbabilityDistribution PredictedProbClickDistribution(TData value, double significanceLevel)
	{
		GetBeliefs(value, beliefCache);
		return Probit.PredictedProbClickDistribution(beliefCache, betaSquared, significanceLevel);
	}

	public ClickProbabilityDistribution PredictedProbClickDistribution(TData value)
	{
		return PredictedProbClickDistribution(value, 0.5);
	}

	public double SampleProbClick(TData value)
	{
		GetBeliefs(value, beliefCache);
		return Probit.SampleProbClick(beliefCache, betaSquared, sampler);
	}

	public IPredictor<TData> CreatePredictor()
	{
		return new Predictor(Features, betaSquared);
	}

	public double Train(TData value, bool click)
	{
		GetCachedBeliefs(value, beliefCache);
		double num = Probit.EPUpdate(beliefCache, betaSquared, click);
		SetCachedBeliefs(beliefCache);
		TrainingStatistics.AddResult(num, click);
		return num;
	}

	public UpdateResult TrainAndPredict(TData value, bool click)
	{
		GetCachedBeliefs(value, beliefCache);
		double num = Probit.EPUpdate(beliefCache, betaSquared, click);
		SetCachedBeliefs(beliefCache);
		TrainingStatistics.AddResult(num, click);
		double posteriorClickProbability = Probit.MeanPredictedProbClick(beliefCache, betaSquared);
		return new UpdateResult(num, posteriorClickProbability);
	}

	public double Train(TData value, ModuloTimeOption time, bool click)
	{
		if (LatestTime > time)
		{
			throw new ArgumentException("Time must not be earlier than the latest model time.", "time");
		}
		GetCachedBeliefs(value, beliefCache);
		double num = Probit.EPUpdate(beliefCache, betaSquared, click, time, Parameters.MaxTimeDifference, Parameters.TauSquared);
		SetCachedBeliefs(beliefCache);
		TrainingStatistics.AddResult(num, click);
		if (!time.Equals(LatestTime))
		{
			IFeature<TData>[] features = Features;
			foreach (IFeature<TData> feature in features)
			{
				feature.RemoveValuesByAge(time, Parameters.FeatureValueRemovalAge);
				LatestTime = time;
			}
		}
		return num;
	}

	private IEnumerable<bool> GenerateClickSequence(int clicks, int nonClicks)
	{
		if (clicks == 0)
		{
			for (int i = 0; i < nonClicks; i++)
			{
				yield return false;
			}
			yield break;
		}
		if (nonClicks == 0)
		{
			for (int j = 0; j < clicks; j++)
			{
				yield return true;
			}
			yield break;
		}
		if (nonClicks >= clicks)
		{
			int deltaE = 2 * clicks;
			int deltaNE = 2 * (clicks - nonClicks);
			int x = 0;
			int d = 2 * clicks - nonClicks;
			while (x < nonClicks)
			{
				if (d <= 0)
				{
					d += deltaE;
					x++;
					yield return false;
				}
				else
				{
					d += deltaNE;
					x++;
					yield return false;
					yield return true;
				}
			}
			yield break;
		}
		int deltaE2 = 2 * nonClicks;
		int deltaNE2 = 2 * (nonClicks - clicks);
		int y = 0;
		int d2 = 2 * nonClicks - clicks;
		while (y < clicks)
		{
			if (d2 <= 0)
			{
				d2 += deltaE2;
				y++;
				yield return true;
			}
			else
			{
				d2 += deltaNE2;
				y++;
				yield return true;
				yield return false;
			}
		}
	}

	public double TrainAggregate(TData value, int clicks, int nonClicks)
	{
		GetCachedBeliefs(value, beliefCache);
		double result = 0.0;
		bool flag = true;
		foreach (bool item in GenerateClickSequence(clicks, nonClicks))
		{
			double num = Probit.EPUpdate(beliefCache, betaSquared, item);
			if (flag)
			{
				result = num;
				flag = false;
			}
			TrainingStatistics.AddResult(num, item);
		}
		SetCachedBeliefs(beliefCache);
		return result;
	}

	public ProbitModel<TData> Clone()
	{
		IFeature<TData>[] features = Features.Select((IFeature<TData> feature) => feature.Clone()).ToArray();
		ProbitModel<TData> probitModel = new ProbitModel<TData>(Parameters, features);
		probitModel.TrainingStatistics = TrainingStatistics.Clone();
		return probitModel;
	}

	public ProbitModelDifference DifferenceFrom(ProbitModel<TData> priorModel)
	{
		Dictionary<string, IFeature<TData>> priorFeatures = priorModel.Features.ToDictionary((IFeature<TData> feature) => feature.Name);
		if ((from feature in Features
			where priorFeatures.ContainsKey(feature.Name)
			select true).Count() != Features.Length)
		{
			throw new IncompatibleModelsException("Models cannot be subtracted from each other because they contain different features.");
		}
		IFeatureDifference[] features = Features.Select((IFeature<TData> feature) => feature.DifferenceFrom(priorFeatures[feature.Name])).ToArray();
		PredictionStatistics predictionStatistics = TrainingStatistics.DifferenceFrom(priorModel.TrainingStatistics);
		return new ProbitModelDifference(features, predictionStatistics);
	}

	public void Add(ProbitModelDifference difference)
	{
		Dictionary<string, IFeatureDifference> differenceFeatures = difference.Features.ToDictionary((IFeatureDifference featureDifference) => featureDifference.Name);
		if ((from feature2 in Features
			where differenceFeatures.ContainsKey(feature2.Name)
			select true).Count() != Features.Length)
		{
			throw new IncompatibleModelsException("Model difference cannot be added because it contains different features.");
		}
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			feature.Add(differenceFeatures[feature.Name]);
		}
		TrainingStatistics.Add(difference.TrainingStatistics);
	}

	public void ForceShrink(double epsilon)
	{
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			feature.ForceShrink(epsilon);
		}
	}

	public void ForceFeatureValueExpiration(ModuloTimeOption currentTime)
	{
		LatestTime = currentTime;
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			feature.RemoveValuesByAge(currentTime, Parameters.FeatureValueRemovalAge);
		}
	}

	public void ForceFeatureValueExpiration()
	{
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			feature.RemoveValuesByAge(LatestTime, Parameters.FeatureValueRemovalAge);
		}
	}

	public long ShrinkToSerializedSize(long desiredSizeBytes)
	{
		int num = Features.Sum((IFeature<TData> feature2) => feature2.ValueCount);
		if (num < 1000000)
		{
			return ShrinkToSerializedSizeExact(desiredSizeBytes, 0.0, double.MaxValue);
		}
		double num2 = 1E-08;
		int num3 = 10000000;
		long[] array = new long[num3];
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			foreach (SerializedShrinkageCost serializedShrinkageCost in feature.GetSerializedShrinkageCosts())
			{
				int num5 = ((serializedShrinkageCost.ShrinkageDistance != 0.0) ? Math.Max(0, Math.Min(array.Length - 1, (int)Math.Ceiling(serializedShrinkageCost.ShrinkageDistance / num2) - 1)) : 0);
				array[num5] += serializedShrinkageCost.SerializedSize;
			}
		}
		long num6 = array.Sum();
		if (num6 > desiredSizeBytes)
		{
			long num7 = num6 - desiredSizeBytes;
			long num8 = 0L;
			int num9;
			for (num9 = 0; num9 < array.Length; num9++)
			{
				if (num8 >= num7)
				{
					break;
				}
				num8 += array[num9];
			}
			num9--;
			double maxDistance = (double)(num9 + 1) * num2;
			double minDistance = (double)num9 * num2;
			return ShrinkToSerializedSizeExact(desiredSizeBytes, minDistance, maxDistance);
		}
		return num6;
	}

	public SerializedFeatureKey<TData>[] GetSerializedFeatureKeys(TData data)
	{
		SerializedFeatureKey<TData>[] array = new SerializedFeatureKey<TData>[Features.Length];
		for (int i = 0; i < Features.Length; i++)
		{
			array[i] = new SerializedFeatureKey<TData>(Features[i], Features[i].GetSerializedKey(data));
		}
		return array;
	}

	public void FilterFeatureValues(Func<IFeature<TData>, SerializedFeatureValue, bool> filter)
	{
		IFeature<TData>[] features = Features;
		foreach (IFeature<TData> feature in features)
		{
			IFeature<TData> feature2 = feature;
			Func<SerializedFeatureValue, bool> filter2 = (SerializedFeatureValue value) => filter(feature, value);
			feature2.FilterValues(filter2);
		}
	}
}
