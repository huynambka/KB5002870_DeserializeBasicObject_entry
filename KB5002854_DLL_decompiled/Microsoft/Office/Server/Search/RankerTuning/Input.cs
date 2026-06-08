using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class Input
{
	protected string mName;

	protected int mSrcID;

	protected bool mPinned;

	internal Dictionary<string, string> mOptionalKVPs;

	protected bool mComputedNormalization;

	protected bool mNormalizing;

	protected NormalizationMap mNormMap;

	protected int Num;

	protected double Mean;

	protected double StdDev;

	protected double Min;

	protected double Max;

	internal double NormalizingGradient;

	protected double mXAcc;

	protected double mX2Acc;

	protected double mMinAcc;

	protected double mMaxAcc;

	internal string Name => mName;

	internal abstract bool Observed { get; }

	internal int ID
	{
		get
		{
			return mSrcID;
		}
		set
		{
			mSrcID = value;
		}
	}

	internal bool Pinned => mPinned;

	internal abstract double RawX { get; }

	internal bool NeedsNormalization => mNormMap != NormalizationMap.None;

	internal double X
	{
		get
		{
			double rawX = RawX;
			if (!mComputedNormalization || mNormMap == NormalizationMap.None)
			{
				return rawX;
			}
			return Normalize(rawX);
		}
	}

	internal abstract XElement Xml { get; }

	internal Input(string name, int outputID, string normString, XElement xe)
	{
		mName = name;
		mNormMap = ToNormEnum(normString);
		mSrcID = outputID;
		if (mNormMap == NormalizationMap.Normal)
		{
			if (xe.Attribute("mean") != null && xe.Attribute("stdDev") != null)
			{
				Mean = double.Parse(xe.Attribute("mean").Value);
				StdDev = double.Parse(xe.Attribute("stdDev").Value);
				mComputedNormalization = true;
			}
		}
		else if (mNormMap == NormalizationMap.MinMax && xe.Attribute("min") != null && xe.Attribute("max") != null)
		{
			Min = double.Parse(xe.Attribute("min").Value);
			Max = double.Parse(xe.Attribute("max").Value);
			mComputedNormalization = true;
		}
		mPinned = false;
		if (xe.Attribute("pinned") != null)
		{
			mPinned = xe.Attribute("pinned").Value.Trim().ToLower() == "true";
		}
		InitOptionalAttributes(xe);
	}

	protected virtual void InitOptionalAttributes(XElement xe)
	{
		mOptionalKVPs = new Dictionary<string, string>();
		foreach (XAttribute item in xe.Attributes())
		{
			string localName = item.Name.LocalName;
			string value = item.Value;
			if (string.IsNullOrEmpty(localName) || string.IsNullOrEmpty(value))
			{
				continue;
			}
			switch (localName)
			{
			case "feature":
			case "pid":
			case "type":
			case "default":
			case "fireOnCategory":
			case "categoryName":
			case "pinned":
			case "normalization":
			case "layer":
			case "output":
			case "min":
			case "max":
				continue;
			}
			if (!mOptionalKVPs.ContainsKey(localName))
			{
				mOptionalKVPs.Add(localName, value);
			}
		}
	}

	protected List<XAttribute> GetOptionalAttributes()
	{
		if (mOptionalKVPs.Count == 0)
		{
			return null;
		}
		List<XAttribute> list = new List<XAttribute>();
		foreach (KeyValuePair<string, string> mOptionalKVP in mOptionalKVPs)
		{
			list.Add(new XAttribute(mOptionalKVP.Key, mOptionalKVP.Value));
		}
		return list;
	}

	internal static Input FromXml(XElement xi, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		string text = XmlUtils.GetStringFromOptionalAttribute(xi.Attribute("normalization"));
		if (text == null)
		{
			text = "None";
		}
		string text2 = null;
		string text3 = null;
		if (xi.Attribute("feature") != null)
		{
			text2 = xi.Attribute("feature").Value;
			int outputID = cfd.ExtFeatures.OffsetByName(text2);
			string stringFromOptionalAttribute = XmlUtils.GetStringFromOptionalAttribute(xi.Attribute("type"));
			if (stringFromOptionalAttribute == "Categorical")
			{
				int fireOnValue = int.Parse(xi.Attribute("fireOnCategory").Value);
				return new CategoricalInput(text2, outputID, fireOnValue, text, xi);
			}
			return new ObservedInput(text2, outputID, text, xi);
		}
		text2 = xi.Attribute("layer").Value;
		text3 = xi.Attribute("output").Value;
		ILayer layer = layersByName[text2];
		int outputIDByName = layer.GetOutputIDByName(text3);
		return new HiddenInput(layer, outputIDByName, text, xi);
	}

	internal virtual void StartNormalizingRawInputValues()
	{
		Num = 0;
		mXAcc = (mX2Acc = 0.0);
		mMinAcc = double.MaxValue;
		mMaxAcc = double.MinValue;
		mNormalizing = true;
		mComputedNormalization = false;
	}

	internal virtual void PushRawInputValue()
	{
		double rawX = RawX;
		mXAcc += rawX;
		mX2Acc += rawX * rawX;
		if (rawX < mMinAcc)
		{
			mMinAcc = rawX;
		}
		if (rawX > mMaxAcc)
		{
			mMaxAcc = rawX;
		}
		Num++;
	}

	internal virtual void EndNormalizingRawInputValues()
	{
		if (!mPinned)
		{
			Mean = mXAcc / (double)Num;
			StdDev = Math.Sqrt(mX2Acc / (double)Num - Mean * Mean);
			if (StdDev == 0.0)
			{
				StdDev = 1.0;
			}
			if (mMinAcc == mMaxAcc)
			{
				Min = mMinAcc - 1.0;
				Max = mMaxAcc + 1.0;
			}
			else
			{
				Min = mMinAcc;
				Max = mMaxAcc;
			}
			mXAcc = (mX2Acc = (mMinAcc = (mMaxAcc = 0.0)));
		}
		mComputedNormalization = true;
	}

	internal double Normalize(double x)
	{
		double result = 0.0;
		double num = 3.0;
		switch (mNormMap)
		{
		case NormalizationMap.None:
			result = x;
			break;
		case NormalizationMap.Normal:
			result = num * (x - Mean) / (3.0 * StdDev);
			NormalizingGradient = num / (3.0 * StdDev);
			throw new NotImplementedException();
		case NormalizationMap.MinMax:
		{
			NormalizingGradient = 2.0 * num / (Max - Min);
			double num2 = (0.0 - num) * (Max + Min) / (Max - Min);
			result = NormalizingGradient * x + num2;
			break;
		}
		}
		return result;
	}

	protected List<XAttribute> GetNormalizationAttributes()
	{
		List<XAttribute> list = new List<XAttribute>();
		list.Add(new XAttribute("normalization", FromNormEnum(mNormMap)));
		_ = mNormMap;
		if (mNormMap == NormalizationMap.Normal)
		{
			list.Add(new XAttribute("mean", Mean));
			list.Add(new XAttribute("stdDev", StdDev));
		}
		else if (mNormMap == NormalizationMap.MinMax)
		{
			list.Add(new XAttribute("min", Min));
			list.Add(new XAttribute("max", Max));
		}
		return list;
	}

	internal static NormalizationMap ToNormEnum(string normStr)
	{
		NormalizationMap result = NormalizationMap.None;
		switch (normStr)
		{
		case null:
		case "None":
			result = NormalizationMap.None;
			break;
		case "Normal":
			result = NormalizationMap.Normal;
			break;
		case "MinMax":
			result = NormalizationMap.MinMax;
			break;
		}
		return result;
	}

	internal static string FromNormEnum(NormalizationMap ns)
	{
		string result = null;
		switch (ns)
		{
		case NormalizationMap.None:
			result = "None";
			break;
		case NormalizationMap.Normal:
			result = "Normal";
			break;
		case NormalizationMap.MinMax:
			result = "MinMax";
			break;
		}
		return result;
	}
}
