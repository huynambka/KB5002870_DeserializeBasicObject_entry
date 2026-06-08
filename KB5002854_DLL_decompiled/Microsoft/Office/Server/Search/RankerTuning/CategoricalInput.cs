using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CategoricalInput : ObservedInput
{
	protected int mFireOnValue;

	protected string mCategoryName;

	internal override bool Observed => true;

	internal override double RawX
	{
		get
		{
			int num = (int)mFtrVector[mSrcID];
			if (num == mFireOnValue)
			{
				return 1.0;
			}
			return 0.0;
		}
	}

	internal override XElement Xml
	{
		get
		{
			List<XAttribute> list = new List<XAttribute>();
			list.Add(new XAttribute("feature", mName));
			list.Add(new XAttribute("pid", mPID));
			list.Add(new XAttribute("default", mDefault));
			list.Add(new XAttribute("type", "Categorical"));
			list.Add(new XAttribute("fireOnCategory", mFireOnValue));
			list.Add(new XAttribute("categoryName", mCategoryName));
			list.AddRange(GetNormalizationAttributes());
			List<XAttribute> optionalAttributes = GetOptionalAttributes();
			if (optionalAttributes != null)
			{
				list.AddRange(optionalAttributes);
			}
			return new XElement("Input", list);
		}
	}

	internal CategoricalInput(string name, int outputID, int fireOnValue, string normString, XElement xe)
		: base(name, outputID, normString, xe)
	{
		mFireOnValue = fireOnValue;
		mCategoryName = xe.Attribute("categoryName").Value;
	}
}
