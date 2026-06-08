using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Output
{
	protected List<ILayer> mSinkLayers;

	protected List<int> mSinkLayerIDs;

	protected bool mHasBias;

	protected bool mObserved;

	protected string mName;

	protected int mID;

	internal int ID => mID;

	internal string Name => mName;

	internal bool HasBias => mHasBias;

	internal bool Observed => mObserved;

	internal double Grad_xE
	{
		get
		{
			double num = 0.0;
			for (int i = 0; i < mSinkLayers.Count; i++)
			{
				num += mSinkLayers[i].Grad_xE[mSinkLayerIDs[i]];
			}
			return num;
		}
	}

	internal XElement Xml => new XElement("Output", new XAttribute("name", Name), new XAttribute("bias", HasBias ? "true" : "false"), new XAttribute("observed", Observed ? "true" : "false"));

	internal bool IsDangling()
	{
		if (Observed)
		{
			return false;
		}
		if (mSinkLayers.Count > 0)
		{
			return false;
		}
		return true;
	}

	internal Output(bool observed, bool hasBias, int id, string name)
	{
		mObserved = observed;
		mHasBias = hasBias;
		mName = name;
		mID = id;
		mSinkLayerIDs = new List<int>();
		mSinkLayers = new List<ILayer>();
	}

	internal void AddSink(ILayer layer, int index)
	{
		mSinkLayers.Add(layer);
		mSinkLayerIDs.Add(index);
	}
}
