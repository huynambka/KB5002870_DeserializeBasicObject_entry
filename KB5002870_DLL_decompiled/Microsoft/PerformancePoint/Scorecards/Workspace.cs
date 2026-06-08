using System;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Workspace
{
	private string fileName = "";

	private string server = "";

	private bool refreshOnStartup = true;

	private DateTime lastModified = DateTime.Now;

	private KpiCollection kpis = new KpiCollection();

	private DataSourceCollection dataSources = new DataSourceCollection();

	private ScorecardCollection scorecards = new ScorecardCollection();

	private IndicatorCollection indicators = new IndicatorCollection();

	private ReportViewCollection reportViews = new ReportViewCollection();

	[XmlAttribute]
	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			if (fileName == null)
			{
				throw new ArgumentException(ClientResources.GetString("FileName"));
			}
			fileName = value;
		}
	}

	[XmlAttribute]
	public string Server
	{
		get
		{
			return server;
		}
		set
		{
			if (server == null)
			{
				throw new ArgumentException(ClientResources.GetString("Server"));
			}
			server = value;
		}
	}

	[XmlAttribute]
	public bool RefreshOnStartup
	{
		get
		{
			return refreshOnStartup;
		}
		set
		{
			refreshOnStartup = value;
		}
	}

	[XmlAttribute]
	public DateTime LastModified
	{
		get
		{
			return lastModified;
		}
		set
		{
			lastModified = value;
		}
	}

	[XmlArray]
	public KpiCollection Kpis => kpis;

	[XmlArray]
	public DataSourceCollection DataSources => dataSources;

	[XmlArray]
	public ScorecardCollection Scorecards => scorecards;

	[XmlArray]
	public IndicatorCollection Indicators => indicators;

	[XmlArray]
	public ReportViewCollection ReportViews => reportViews;

	public string GetName()
	{
		if (fileName != null)
		{
			int num = fileName.LastIndexOf("\\", StringComparison.Ordinal);
			if (num + 1 >= 0)
			{
				return fileName.Substring(num + 1);
			}
			return fileName;
		}
		return "";
	}
}
