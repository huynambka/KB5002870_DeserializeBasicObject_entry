using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Ranker
{
	protected CoffinLiteData mCoffinData;

	protected Objective mRkMetricSrc;

	protected string mModelDir;

	protected List<ILayer> mLayers;

	protected Dictionary<string, ILayer> mLayersByName;

	protected List<Layer> mOutputLayers;

	protected List<int> mOutputLayerIndices;

	protected long mTraceQid = -1L;

	protected long mTraceDid = -1L;

	protected int mTraceEpoch = -1;

	protected RankerTraceLevel mTraceLevel;

	protected int mSeed;

	internal List<ILayer> Layers => mLayers;

	internal int NumOutputs => mOutputLayers.Count;

	internal virtual double Y => mOutputLayers[0].Y[0];

	internal Ranker(CoffinLiteData cfd, Objective rms, int seed)
	{
		mRkMetricSrc = rms;
		mOutputLayers = new List<Layer>();
		mOutputLayerIndices = new List<int>();
		mLayersByName = new Dictionary<string, ILayer>();
		mLayers = new List<ILayer>();
		mCoffinData = cfd;
		mTraceLevel = RankerTraceLevel.Epoch;
		mSeed = seed;
	}

	internal Ranker(CoffinLiteData cfd, Objective rms, XElement xel, int seed)
		: this(cfd, rms, seed)
	{
		LoadFromXml(xel);
	}

	internal void SetTrace(RankerTraceLevel tl)
	{
		SetTrace(tl, -1, -1L, -1L);
	}

	internal void SetTrace(RankerTraceLevel tl, int epoch, long qid, long did)
	{
		mTraceLevel = tl;
		foreach (Layer mLayer in mLayers)
		{
			mLayer.TraceLevel = tl;
		}
		mTraceQid = qid;
		mTraceDid = did;
		mTraceEpoch = epoch;
	}

	internal void AddLayer(Layer layer)
	{
		mLayersByName.Add(layer.Name, layer);
		mLayers.Add(layer);
		foreach (Output output in layer.Outputs)
		{
			if (output.Observed)
			{
				mOutputLayers.Add(layer);
				mOutputLayerIndices.Add(output.ID);
			}
		}
	}

	internal RankerResults EvaluateQueries(List<QueryDataFeatures> qfs)
	{
		RankerResults rankerResults = new RankerResults();
		for (int i = 0; i < qfs.Count; i++)
		{
			EvaluateQuery(qfs[i], rankerResults);
		}
		return rankerResults;
	}

	internal virtual void EvaluateQuery(QueryDataFeatures qdf, RankerResults rr)
	{
		int count = qdf.QDocData.Count;
		double[] array = new double[count];
		int[] array2 = new int[count];
		for (int i = 0; i < count; i++)
		{
			QueryDocData queryDocData = qdf.QDocData[i];
			array[i] = FProp(qdf, queryDocData);
			array2[i] = (int)qdf.JudgementsByDocID[qdf.QDocData[i].DocID];
			rr.AddScores(qdf.QType.QueryId, queryDocData.DocID, array[i]);
		}
		double[] value = mRkMetricSrc.Reward(array, array2);
		rr.Metrics.Add(qdf.QType.QueryId, value);
	}

	protected bool TraceThisQDoc(long qid, long did)
	{
		if (qid == mTraceQid)
		{
			if (did != mTraceDid)
			{
				return mTraceDid < 0;
			}
			return true;
		}
		return false;
	}

	internal virtual double FProp(QueryData q, QueryDocData d)
	{
		int count = mLayers.Count;
		for (int i = 0; i < count; i++)
		{
			ILayer layer = mLayers[i];
			layer.SetObservablesFromCoffin(q, d);
		}
		FProp();
		return Y;
	}

	internal virtual void FProp()
	{
		int count = mLayers.Count;
		for (int i = 0; i < count; i++)
		{
			ILayer layer = mLayers[i];
			layer.FProp();
		}
	}

	internal virtual void DecoratingFProp(XElement xe, QueryData q, QueryDocData d)
	{
		foreach (ILayer mLayer in mLayers)
		{
			mLayer.SetObservablesFromCoffin(q, d);
		}
		XElement[] array = xe.Element("Layers").Elements("Layer").ToArray();
		for (int i = 0; i < mLayers.Count; i++)
		{
			mLayers[i].DecoratingFProp(array[i]);
		}
		_ = Y;
	}

	protected virtual void LoadFromXml(XElement xel)
	{
		XElement xElement = xel.Element("Layers");
		foreach (XElement item in xElement.Elements("Layer"))
		{
			Layer layer = Layer.Create(item, mLayersByName, mCoffinData);
			if (layer != null)
			{
				AddLayer(layer);
			}
		}
		foreach (ILayer mLayer in mLayers)
		{
			mLayer.CheckForDanglingOutputs();
		}
	}

	internal XElement ToXml()
	{
		XElement xElement = new XElement("Ranker");
		XElement xElement2 = new XElement("Layers");
		foreach (Layer mLayer in mLayers)
		{
			xElement2.Add(mLayer.ToXml(mCoffinData));
		}
		xElement.Add(xElement2);
		return xElement;
	}

	internal virtual string PrintParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ILayer mLayer in mLayers)
		{
			stringBuilder.AppendLine(mLayer.PrintParameters());
		}
		return stringBuilder.ToString();
	}

	protected int[] ShuffleIndices(int length, bool noOp)
	{
		Random random = new Random(mSeed);
		int[] array = new int[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = i;
		}
		if (noOp)
		{
			return array;
		}
		double[] array2 = new double[length];
		for (int j = 0; j < length; j++)
		{
			array2[j] = random.NextDouble();
		}
		Array.Sort(array2, array);
		return array;
	}
}
