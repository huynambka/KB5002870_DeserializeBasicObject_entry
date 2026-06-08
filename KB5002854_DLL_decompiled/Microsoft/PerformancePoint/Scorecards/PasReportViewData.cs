using System;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class PasReportViewData : ICloneable, IDiffable
{
	private static string PASUrlFormatString = "{0}/PDefaultPage.asp?topWindow=self&uiConfig={1}&page={2}";

	private string serverUrl;

	private Guid pageId;

	private string pagePath;

	private string configOptions;

	[XmlAttribute]
	public string ServerUrl
	{
		get
		{
			return serverUrl;
		}
		set
		{
			serverUrl = ((value != null) ? value.Trim() : value);
		}
	}

	[XmlAttribute]
	public Guid PageId
	{
		get
		{
			return pageId;
		}
		set
		{
			pageId = value;
		}
	}

	[XmlAttribute]
	public string PagePath
	{
		get
		{
			return pagePath;
		}
		set
		{
			pagePath = ((value != null) ? value.Trim() : value);
		}
	}

	[XmlAttribute]
	public string ConfigOptions
	{
		get
		{
			return configOptions;
		}
		set
		{
			configOptions = ((value != null) ? value.Trim() : value);
		}
	}

	public PasReportViewData()
	{
		serverUrl = string.Empty;
		pageId = Guid.Empty;
		pagePath = string.Empty;
		configOptions = string.Empty;
	}

	protected void CopyFrom(PasReportViewData template)
	{
		if (template != null)
		{
			serverUrl = template.ServerUrl;
			pageId = template.PageId;
			pagePath = template.PagePath;
			configOptions = template.ConfigOptions;
		}
	}

	public string GetFullUrl()
	{
		string text = serverUrl.Trim(' ', '/', '\\');
		if (Guid.Empty == pageId)
		{
			return serverUrl;
		}
		return string.Format(CultureInfo.InvariantCulture, PASUrlFormatString, new object[3]
		{
			text,
			configOptions,
			SPHttpUtility.UrlKeyValueEncode(pageId.ToString("B"))
		});
	}

	public object Clone()
	{
		PasReportViewData pasReportViewData = new PasReportViewData();
		pasReportViewData.CopyFrom(this);
		return pasReportViewData;
	}

	public DiffCollection Diff(object oldValue)
	{
		DiffCollection diffCollection = new DiffCollection();
		if (!(oldValue is PasReportViewData pasReportViewData))
		{
			throw new NotSupportedException();
		}
		Helper.CheckDiff(diffCollection, ClientResources.GetString("PasReportView_ServerUrl_Name"), serverUrl, pasReportViewData.ServerUrl);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("PasReportView_PageId_Name"), pageId.ToString("B"), pasReportViewData.PageId.ToString("B"));
		Helper.CheckDiff(diffCollection, ClientResources.GetString("PasReportView_PagePath_Name"), pagePath, pasReportViewData.PagePath);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("PasReportView_ConfigOptions_Name"), configOptions, pasReportViewData.ConfigOptions);
		return diffCollection;
	}
}
