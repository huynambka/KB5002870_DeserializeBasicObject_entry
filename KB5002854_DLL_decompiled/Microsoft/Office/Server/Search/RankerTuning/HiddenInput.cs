using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class HiddenInput : Input
{
	protected ILayer mSrcLayer;

	internal override bool Observed => false;

	internal override double RawX => mSrcLayer.Y[mSrcID];

	internal override XElement Xml
	{
		get
		{
			List<XAttribute> list = new List<XAttribute>();
			list.Add(new XAttribute("layer", mName));
			list.Add(new XAttribute("output", mSrcLayer.GetOutputNameByID(mSrcID)));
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

	internal HiddenInput(ILayer srcLayer, int outputID, string normString, XElement xi)
		: base(srcLayer.Name, outputID, normString, xi)
	{
		mSrcLayer = srcLayer;
	}

	public override string ToString()
	{
		return $"Hidden input from Layer:{base.Name}.Output{mSrcID} Normalization:{Input.FromNormEnum(mNormMap)}";
	}
}
