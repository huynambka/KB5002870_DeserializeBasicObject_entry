using System;
using System.Collections.Generic;
using System.Threading;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankerTrainer : Ranker
{
	protected EpochManager mEpochManager;

	protected string mTemplateFName;

	private bool mStopRequested;

	protected DateTime mTStart;

	internal int EpochNum
	{
		get
		{
			if (mEpochManager != null)
			{
				return mEpochManager.EpochNum;
			}
			return -1;
		}
	}

	internal RankerTrainer(CoffinLiteData cfd, Objective rm, int seed, XElement rankerXML)
		: base(cfd, rm, seed)
	{
		LoadFromXml(rankerXML);
	}

	internal void RequestStop()
	{
		mStopRequested = true;
	}

	internal void Train(RunParameters rps, int foldID, List<QueryDataFeatures> trainQs, List<QueryDataFeatures> validationQs, Objective ro, int traceLevel = 0)
	{
		if (rps.SweepParameter != null)
		{
			Sweep(rps, foldID, trainQs, validationQs, ro);
			return;
		}
		mStopRequested = false;
		Uniform u = new Uniform((0.0 - rps.WeightRestartNoiseVariance) / 2.0, rps.WeightRestartNoiseVariance / 2.0, mSeed);
		mEpochManager = new EpochManager(rps);
		ResetParameters(u);
		NormalizeFeatures(trainQs);
		mTStart = DateTime.Now;
		if (traceLevel > 0)
		{
			string value = EvaluateModel(rps, foldID, trainQs, validationQs);
			Console.WriteLine(value);
		}
		while (mEpochManager.MoveNext() && !mStopRequested)
		{
			try
			{
				if (mEpochManager.Restart)
				{
					Console.WriteLine("Restart");
					ResetParameters(u);
				}
				if (ro is PointwiseObjective)
				{
					TrainGradientDescentPointwise(trainQs, (PointwiseObjective)ro, mEpochManager.Rate);
				}
				else
				{
					TrainGradientDescentListwise(trainQs, (RankObjective)ro, mEpochManager.Rate);
				}
				if (traceLevel > 0)
				{
					string value = EvaluateModel(rps, foldID, trainQs, validationQs);
					Console.WriteLine(value);
				}
				NormalizeFeatures(trainQs);
			}
			catch (ThreadAbortException)
			{
				Thread.ResetAbort();
			}
		}
	}

	protected string EvaluateModel(RunParameters rps, int foldID, List<QueryDataFeatures> trainQs, List<QueryDataFeatures> validationQs)
	{
		RankerResults rankerResults = EvaluateQueries(trainQs);
		AggregateRankMetrics aggregateRankMetrics = rankerResults.AggregateMetrics();
		TimeSpan timeSpan = DateTime.Now - mTStart;
		mTStart = DateTime.Now;
		mEpochManager.UpdateLearningRate(aggregateRankMetrics.SampleMeans[(int)rps.TrainRankMetric]);
		string result = $"{mEpochManager.EpochNumString()}\t{aggregateRankMetrics.PrintResultVector()}\t{mEpochManager.Rate:E3}\t{timeSpan.TotalMilliseconds / 1000.0:F1}s";
		if (validationQs.Count != 0)
		{
			EvaluateQueries(validationQs);
		}
		return result;
	}

	internal virtual void NormalizeFeatures(List<QueryDataFeatures> qdfs)
	{
		new List<Input>();
		foreach (Layer mLayer in mLayers)
		{
			mLayer.StartNormalizingInputs();
		}
		foreach (QueryDataFeatures qdf in qdfs)
		{
			foreach (QueryDocData qDocDatum in qdf.QDocData)
			{
				foreach (ILayer mLayer2 in mLayers)
				{
					mLayer2.SetObservablesFromCoffin(qdf, qDocDatum);
					mLayer2.FProp();
					mLayer2.PushRawInputValue();
				}
			}
		}
		foreach (Layer mLayer3 in mLayers)
		{
			mLayer3.EndNormalizingInputs();
		}
	}

	protected virtual void SetGrad_yE(double grad_yE)
	{
		for (int i = 0; i < mOutputLayers.Count; i++)
		{
			mOutputLayers[i].SetGrad_yE(grad_yE, mOutputLayerIndices[i]);
		}
	}

	protected virtual void BProp()
	{
		for (int num = mLayers.Count - 1; num >= 0; num--)
		{
			mLayers[num].BProp();
		}
	}

	internal virtual void ResetParameters(Uniform u)
	{
		foreach (ILayer mLayer in mLayers)
		{
			mLayer.ResetParameters(u);
		}
	}

	internal virtual void RegrTestResetParameters(Uniform u)
	{
		foreach (ILayer mLayer in mLayers)
		{
			if (mLayer is LinearLayer)
			{
				mLayer.ResetParameters(new Uniform(1.0, 1.0, mSeed));
			}
			else
			{
				mLayer.ResetParameters(u);
			}
		}
	}

	internal virtual void TrainGradientDescentPointwise(List<QueryDataFeatures> qs, PointwiseObjective ro, double stepSize)
	{
		stepSize = Math.Abs(stepSize);
		int[] array = ShuffleIndices(qs.Count, noOp: false);
		foreach (int index in array)
		{
			QueryDataFeatures queryDataFeatures = qs[index];
			foreach (QueryDocData qDocDatum in queryDataFeatures.QDocData)
			{
				double score = FProp(queryDataFeatures, qDocDatum);
				int num = (int)queryDataFeatures.JudgementsByDocID[qDocDatum.DocID];
				SetGrad_yE(ro.Gradient(score, mRkMetricSrc.LabelMap[num]));
				BProp();
			}
			FlushGradientAccumulators(stepSize);
		}
	}

	internal virtual void TrainGradientDescentListwise(List<QueryDataFeatures> qs, RankObjective ro, double stepSize)
	{
		stepSize = Math.Abs(stepSize);
		int[] array = ShuffleIndices(qs.Count, noOp: false);
		int[] array2 = array;
		foreach (int index in array2)
		{
			QueryDataFeatures queryDataFeatures = qs[index];
			double[] array3 = new double[queryDataFeatures.QDocData.Count];
			int[] array4 = new int[queryDataFeatures.QDocData.Count];
			for (int j = 0; j < queryDataFeatures.QDocData.Count; j++)
			{
				QueryDocData queryDocData = queryDataFeatures.QDocData[j];
				array3[j] = FProp(queryDataFeatures, queryDocData);
				array4[j] = mRkMetricSrc.LabelMap[(int)queryDataFeatures.JudgementsByDocID[queryDocData.DocID]];
			}
			double[] array5 = ro.Gradient(array3, array4);
			for (int k = 0; k < queryDataFeatures.QDocData.Count; k++)
			{
				QueryDocData d = queryDataFeatures.QDocData[k];
				FProp(queryDataFeatures, d);
				SetGrad_yE(array5[k]);
				BProp();
			}
			FlushGradientAccumulators(stepSize);
		}
	}

	protected virtual void FlushGradientAccumulators(double stepSize)
	{
		foreach (ILayer mLayer in mLayers)
		{
			mLayer.FlushGradientAccumulators(stepSize);
		}
	}

	internal double DitherTest(QueryDataFeatures qd, double dw)
	{
		double num = 0.0;
		for (int i = 0; i < qd.QDocData.Count; i++)
		{
			num += DitherTest(qd, qd.QDocData[i], dw);
		}
		return num / (double)qd.QDocData.Count;
	}

	internal double DitherTest(QueryDataFeatures qd, QueryDocData qdd, double dw)
	{
		FlushGradientAccumulators(0.0);
		FProp(qd, qdd);
		List<double> list = new List<double>();
		list.Add(Y);
		double y = Y;
		MoveParams(dw);
		FProp(qd, qdd);
		List<double> list2 = new List<double>();
		list2.Add(Y);
		double y2 = Y;
		double num = y2 - y;
		MoveParams(0.0 - dw);
		FProp(qd, qdd);
		List<double> list3 = new List<double>();
		list3.Add(Y);
		SetGrad_yE(1.0);
		BProp();
		double num2 = DeltaEFromGradient(dw);
		return Math.Abs(num - num2) / dw;
	}

	internal virtual void MoveParams(double dw)
	{
		foreach (ILayer mLayer in mLayers)
		{
			mLayer.MoveParams(dw);
		}
	}

	internal virtual double DeltaEFromGradient(double dw)
	{
		double num = 0.0;
		foreach (ILayer mLayer in mLayers)
		{
			double num2 = mLayer.DeltaEFromGradient(dw);
			num += num2;
		}
		return num;
	}

	internal static double RMSError(List<double> v1, List<double> v2)
	{
		double num = 0.0;
		int count = v1.Count;
		for (int i = 0; i < count; i++)
		{
			double num2 = v2[i] - v1[i];
			num += num2 * num2;
		}
		return Math.Sqrt(num);
	}

	internal void Sweep(RunParameters rps, int foldID, List<QueryDataFeatures> trainQs, List<QueryDataFeatures> validationQs, Objective ro)
	{
		Uniform u = new Uniform((0.0 - rps.WeightRestartNoiseVariance) / 2.0, rps.WeightRestartNoiseVariance / 2.0, mSeed);
		rps.MinRestartPeriod = int.MaxValue;
		mEpochManager = new EpochManager(rps);
		ResetParameters(u);
		string[] array = rps.SweepRange.Split(':');
		double num = double.Parse(array[0]);
		double num2 = double.Parse(array[1]);
		double num3 = double.Parse(array[2]);
		for (double num4 = num; num4 <= num3; num4 += num2)
		{
			SetParameter(rps.SweepLayer, rps.SweepParameter, num4);
			NormalizeFeatures(trainQs);
			EvaluateModel(rps, foldID, trainQs, validationQs);
			mEpochManager.EpochNum++;
		}
	}

	protected void SetParameter(string layerName, string paramName, double val)
	{
		foreach (ILayer mLayer in mLayers)
		{
			if (mLayer.Name == layerName)
			{
				mLayer.SetParameter(mCoffinData, paramName, val);
			}
		}
	}
}
