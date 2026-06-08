using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TitleUnitData
{
	internal const int OFFICETITLE_PERCEPTRON_NODES = 2696;

	internal string unitText;

	internal int UnitID;

	internal int BaseID;

	internal bool Bold;

	internal bool Center;

	internal int FontSize;

	internal int WordNum;

	internal int ParagraphID;

	internal bool EndWithMark;

	internal bool PosWordsFeatureA;

	internal bool PosWordsFeatureB;

	internal bool PosWordsFeatureC;

	internal bool NegWordsFeatureA;

	internal bool NegWordsFeatureB;

	internal bool NegWordsFeatureC;

	internal List<bool> NewFeature;

	internal TitleUnitData()
	{
		NewFeature = new List<bool>(2696);
		for (int i = 0; i < 2696; i++)
		{
			NewFeature.Add(item: false);
		}
	}

	internal XElement getFeatureXml()
	{
		XElement xElement = new XElement("UnitData");
		xElement.SetAttributeValue("num", UnitID);
		XElement xElement2 = new XElement("unitText");
		xElement2.Add(new XElement("Length", unitText.Length));
		xElement2.Add(new XElement("Text", new XCData(TextContent.FilterString(unitText))));
		xElement.Add(xElement2);
		xElement.Add(new XElement("UnitID", UnitID));
		xElement.Add(new XElement("ParagraphID", ParagraphID));
		xElement.Add(new XElement("FontSize", FontSize));
		xElement.Add(new XElement("Alignment", Center ? 1 : 0));
		xElement.Add(new XElement("BoldFace", Bold ? 1 : 0));
		xElement.Add(new XElement("WordNum", WordNum));
		xElement.Add(new XElement("EndWithMark", EndWithMark ? 1 : 0));
		xElement.Add(new XElement("PosWordsFeatureA", PosWordsFeatureA ? 1 : 0));
		xElement.Add(new XElement("NegWordsFeatureA", NegWordsFeatureA ? 1 : 0));
		xElement.Add(new XElement("PosWordsFeatureB", PosWordsFeatureB ? 1 : 0));
		xElement.Add(new XElement("NegWordsFeatureB", NegWordsFeatureB ? 1 : 0));
		xElement.Add(new XElement("PosWordsFeatureC", PosWordsFeatureC ? 1 : 0));
		xElement.Add(new XElement("NegWordsFeatureC", NegWordsFeatureC ? 1 : 0));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (bool item in NewFeature)
		{
			stringBuilder.Append(item ? "1 " : "0 ");
		}
		xElement.Add(new XElement("NewFeatures", stringBuilder.ToString()));
		XElement xElement3 = new XElement("NF");
		for (int i = 0; i < NewFeature.Count; i++)
		{
			if (NewFeature[i])
			{
				xElement3.Add(new XElement("i", i));
			}
		}
		xElement.Add(xElement3);
		return xElement;
	}

	internal XElement getPUnitXml()
	{
		XElement xElement = new XElement("ProcessingUnit");
		xElement.SetAttributeValue("num", BaseID);
		return xElement;
	}
}
