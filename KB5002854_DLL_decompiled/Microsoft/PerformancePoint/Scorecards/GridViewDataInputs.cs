using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridViewDataInputs
{
	private static readonly XmlSerializer serializer = new XmlSerializer(typeof(GridViewDataInputs));

	[XmlIgnore]
	public RepositoryLocation ScorecardLocation { get; set; }

	[XmlAttribute]
	public string ScorecardLocationString
	{
		get
		{
			if (ScorecardLocation == null)
			{
				return string.Empty;
			}
			return ScorecardLocation.ToUriString();
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				ScorecardLocation = RepositoryLocation.CreateFromUriString(value);
			}
		}
	}

	[XmlArray]
	public List<MemberTransform> MemberTransforms { get; set; }

	public MemberCollection PageFilters { get; set; }

	[XmlAttribute]
	public string TimeIntelligenceFormula { get; set; }

	[XmlAttribute]
	public string TimeIntelligenceCurrentTime { get; set; }

	public DictionaryWrapper<string, PropertyBag> GetPropertyBags()
	{
		DictionaryWrapper<string, PropertyBag> val = new DictionaryWrapper<string, PropertyBag>();
		FillPropertyBags(val);
		return val;
	}

	public void FillPropertyBags(DictionaryWrapper<string, PropertyBag> gridViewConfigProperties)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		PropertyBag val = new PropertyBag();
		val["memberTransforms"] = MemberTransforms;
		gridViewConfigProperties["MemberTransforms"] = val;
		PropertyBag val2 = new PropertyBag();
		val2["pageFilters"] = PageFilters;
		gridViewConfigProperties["AnnotationTransform"] = val2;
		PropertyBag val3 = new PropertyBag();
		val3["TIFormula"] = TimeIntelligenceFormula;
		gridViewConfigProperties["TIFormula"] = val3;
		PropertyBag val4 = new PropertyBag();
		val4["TICurrentDateTime"] = TimeIntelligenceCurrentTime;
		gridViewConfigProperties["TICurrentDateTime"] = val4;
	}

	public static GridViewDataInputs CreateFromString(string serializedValue)
	{
		if (string.IsNullOrEmpty(serializedValue))
		{
			return null;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(serializedValue));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return (GridViewDataInputs)serializer.Deserialize(xmlTextReader);
	}

	public string ToSerializedString()
	{
		return SerializeToString();
	}

	private string SerializeToString()
	{
		StringWriter stringWriter = null;
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringWriter = new StringWriter(stringBuilder, CultureInfo.CurrentCulture);
			serializer.Serialize(stringWriter, this);
			return stringBuilder.ToString();
		}
		finally
		{
			stringWriter?.Close();
		}
	}
}
