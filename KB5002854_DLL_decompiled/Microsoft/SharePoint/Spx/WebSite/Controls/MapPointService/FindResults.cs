using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindResults
{
	private int numberFoundField;

	private int startIndexField;

	private FindResult[] resultsField;

	private double topScoreField;

	public int NumberFound
	{
		get
		{
			return numberFoundField;
		}
		set
		{
			numberFoundField = value;
		}
	}

	public int StartIndex
	{
		get
		{
			return startIndexField;
		}
		set
		{
			startIndexField = value;
		}
	}

	public FindResult[] Results
	{
		get
		{
			return resultsField;
		}
		set
		{
			resultsField = value;
		}
	}

	public double TopScore
	{
		get
		{
			return topScoreField;
		}
		set
		{
			topScoreField = value;
		}
	}
}
