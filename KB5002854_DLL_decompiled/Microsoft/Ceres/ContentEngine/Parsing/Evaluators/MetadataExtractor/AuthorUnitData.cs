using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class AuthorUnitData
{
	internal const int OFFICEAUTHOR_PERCEPTRON_NODES = 489;

	internal string unitText;

	internal List<string> names;

	internal List<bool> features;

	internal int fullCharLength;

	internal int nPosLevel;

	internal int nNegLevel;

	internal int nCharCount;

	internal int nAverageWordCount;

	internal int iWordCount;

	internal int iCapWordCount;

	internal double dWordLenRatio;

	internal double dCharLenRatio;

	internal int iAbsoluteLineNum;

	internal int iCharCount;

	internal int iWordNumber;

	internal int iTokenNumber;

	internal double dAvgWordInToken;

	internal AuthorUnitData()
	{
		names = new List<string>();
		features = new List<bool>(489);
		for (int i = 0; i < 489; i++)
		{
			features.Add(item: false);
		}
	}

	internal XElement getPUnitXml(int index)
	{
		XElement xElement = new XElement("ProcessingUnit");
		xElement.SetAttributeValue("num", index);
		xElement.Add(new XElement("nPosLevel", nPosLevel));
		xElement.Add(new XElement("nNegLevel", nNegLevel));
		xElement.Add(new XElement("nCharCount", nCharCount));
		xElement.Add(new XElement("nAverageWordCount", nAverageWordCount));
		xElement.Add(new XElement("iWordCount", iWordCount));
		xElement.Add(new XElement("iCapWordCount", iCapWordCount));
		xElement.Add(new XElement("dWordLenRatio", "\"" + dWordLenRatio.ToString("0.000000") + "\""));
		xElement.Add(new XElement("dCharLenRatio", "\"" + dCharLenRatio.ToString("0.000000") + "\""));
		xElement.Add(new XElement("iAbsoluteLineNum", iAbsoluteLineNum));
		xElement.Add(new XElement("iCharCount", iCharCount));
		xElement.Add(new XElement("iWordNumber", iWordNumber));
		xElement.Add(new XElement("iTokenNumber", iTokenNumber));
		xElement.Add(new XElement("dAvgWordInToken", "\"" + dAvgWordInToken.ToString("0.000000") + "\""));
		return xElement;
	}

	internal XElement getFeatureXml(int index)
	{
		XElement xElement = new XElement("UnitData");
		xElement.SetAttributeValue("num", index);
		XElement xElement2 = new XElement("unitText");
		xElement2.Add(new XElement("Length", unitText.Length));
		xElement2.Add(new XElement("Text", new XCData(TextContent.FilterString(unitText))));
		xElement.Add(xElement2);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (bool feature in features)
		{
			stringBuilder.Append(feature ? "1 " : "0 ");
		}
		xElement.Add(new XElement("features", stringBuilder.ToString().TrimEnd()));
		XElement xElement3 = new XElement("NF");
		for (int i = 0; i < features.Count; i++)
		{
			if (features[i])
			{
				xElement3.Add(new XElement("i", i));
			}
		}
		xElement.Add(xElement3);
		xElement.Add(new XElement("fullCharLength", fullCharLength));
		XElement xElement4 = new XElement("arrayOfPerson");
		foreach (string name in names)
		{
			XElement xElement5 = new XElement("arrayOfPersonItem");
			xElement5.Add("Length", name.Length);
			xElement5.Add("Text", new XCData(TextContent.FilterString(name)));
			xElement4.Add(xElement5);
		}
		xElement.Add(xElement4);
		xElement.Add(new XElement("arrayOfAlias"));
		xElement.Add(new XElement("nameInfo"));
		xElement.Add(new XElement("aliasInfo"));
		return xElement;
	}
}
