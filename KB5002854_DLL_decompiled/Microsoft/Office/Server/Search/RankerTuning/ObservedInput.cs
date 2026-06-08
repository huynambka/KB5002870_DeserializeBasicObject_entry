using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class ObservedInput : Input
{
	protected double[] mFtrVector;

	protected int mPID;

	protected double mDefault;

	internal override bool Observed => true;

	internal override double RawX => mFtrVector[mSrcID];

	internal override XElement Xml
	{
		get
		{
			List<XAttribute> list = new List<XAttribute>();
			list.Add(new XAttribute("feature", mName));
			list.Add(new XAttribute("pid", mPID));
			list.Add(new XAttribute("default", mDefault));
			list.Add(new XAttribute("type", "Real"));
			list.AddRange(GetNormalizationAttributes());
			List<XAttribute> optionalAttributes = GetOptionalAttributes();
			if (optionalAttributes != null)
			{
				list.AddRange(optionalAttributes);
			}
			return new XElement("Input", list);
		}
	}

	internal ObservedInput(string name, int outputID, string normString, XElement xe)
		: base(name, outputID, normString, xe)
	{
		mPID = int.Parse(xe.Attribute("pid").Value);
		mDefault = double.Parse(xe.Attribute("default").Value);
	}

	internal void SetCoffinFeatureVector(double[] featureVector)
	{
		mFtrVector = featureVector;
	}

	public override string ToString()
	{
		return $"Observed input {mSrcID} {mName} Normalization:{Input.FromNormEnum(mNormMap)}";
	}
}
