using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindOptions
{
	private FindRange rangeField;

	private int searchContextField;

	private FindResultMask resultMaskField;

	private double thresholdScoreField;

	public FindRange Range
	{
		get
		{
			return rangeField;
		}
		set
		{
			rangeField = value;
		}
	}

	public int SearchContext
	{
		get
		{
			return searchContextField;
		}
		set
		{
			searchContextField = value;
		}
	}

	public FindResultMask ResultMask
	{
		get
		{
			return resultMaskField;
		}
		set
		{
			resultMaskField = value;
		}
	}

	[DefaultValue(0.85)]
	public double ThresholdScore
	{
		get
		{
			return thresholdScoreField;
		}
		set
		{
			thresholdScoreField = value;
		}
	}

	public FindOptions()
	{
		thresholdScoreField = 0.85;
	}
}
