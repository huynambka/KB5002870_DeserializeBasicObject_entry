using System;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;
using Microsoft.SharePoint.Client.Utilities;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class SqlReportViewData : IDiffable
{
	public enum SqlReportViewDataServerMode
	{
		SharepointIntegrated,
		ReportCenter,
		IntegratedModeV2
	}

	public static readonly string UniqueParameterId = "SqlReportViewUniqueParameterId";

	public static readonly string ReportMode_ReportCenterUniqueParameterId = "RC";

	public static readonly string ReportMode_SharepointIntegratedUniqueParameterId = "SI";

	private SqlReportViewDataServerMode reportMode;

	private string reportName;

	private string serverAddress;

	private string reportPath;

	private string serverUrl;

	private string reportUrl;

	private bool showToolbar;

	private bool showParameters;

	private bool showDocMap;

	private string docMapId;

	private string zoom;

	private string section;

	private string format;

	[XmlAttribute]
	public string ReportName
	{
		get
		{
			return reportName;
		}
		set
		{
			reportName = value;
		}
	}

	[XmlAttribute]
	public string ServerAddress
	{
		get
		{
			return serverAddress;
		}
		set
		{
			serverAddress = value;
		}
	}

	[XmlAttribute]
	public string ServerUrl
	{
		get
		{
			return serverUrl;
		}
		set
		{
			serverUrl = value;
		}
	}

	[XmlAttribute]
	public string ReportPath
	{
		get
		{
			return reportPath;
		}
		set
		{
			reportPath = value;
		}
	}

	[XmlAttribute]
	public string ReportUrl
	{
		get
		{
			return reportUrl;
		}
		set
		{
			reportUrl = value;
		}
	}

	[XmlAttribute]
	public string ReportSite { get; set; }

	[XmlAttribute]
	public string DocumentLibrary { get; set; }

	[XmlAttribute]
	public string DocumentLibraryTitle { get; set; }

	[XmlAttribute]
	public string RdlFile { get; set; }

	[XmlAttribute]
	public SqlReportViewDataServerMode ReportMode
	{
		get
		{
			return reportMode;
		}
		set
		{
			reportMode = value;
		}
	}

	[XmlAttribute]
	public bool ShowToolbar
	{
		get
		{
			return showToolbar;
		}
		set
		{
			showToolbar = value;
		}
	}

	[XmlAttribute]
	public bool ShowParameters
	{
		get
		{
			return showParameters;
		}
		set
		{
			showParameters = value;
		}
	}

	[XmlAttribute]
	public bool ShowDocMap
	{
		get
		{
			return showDocMap;
		}
		set
		{
			showDocMap = value;
		}
	}

	[XmlAttribute]
	public string DocMapId
	{
		get
		{
			return docMapId;
		}
		set
		{
			docMapId = value;
		}
	}

	[XmlAttribute]
	public string Zoom
	{
		get
		{
			return zoom;
		}
		set
		{
			zoom = value;
		}
	}

	[XmlAttribute]
	public string Section
	{
		get
		{
			return section;
		}
		set
		{
			section = value;
		}
	}

	[XmlAttribute]
	public string Format
	{
		get
		{
			return format;
		}
		set
		{
			format = value;
		}
	}

	public SqlReportViewData()
	{
		showToolbar = true;
		zoom = null;
		format = null;
		reportMode = SqlReportViewDataServerMode.ReportCenter;
	}

	public string BuildUrl(ReportView reportView)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (ReportMode == SqlReportViewDataServerMode.ReportCenter)
		{
			if (string.IsNullOrEmpty(ServerAddress))
			{
				return null;
			}
			stringBuilder.Append(ServerAddress);
			stringBuilder.Append("?");
			stringBuilder.Append(HttpUtility.UrlKeyValueEncode(ReportPath));
			stringBuilder.Append("&rs:Command=Render");
			stringBuilder.Append("&rc:Toolbar=");
			if (ShowToolbar)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			stringBuilder.Append("&rc:Parameters=");
			if (ShowParameters)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			stringBuilder.Append("&rc:DocMap=");
			if (ShowDocMap)
			{
				stringBuilder.Append("true");
			}
			else
			{
				stringBuilder.Append("false");
			}
			if (DocMapId != null && DocMapId.Length > 0)
			{
				stringBuilder.Append("&rc:DocMapId=").Append(DocMapId);
			}
			if (Zoom != null && Zoom.Length > 0)
			{
				stringBuilder.Append("&rc:Zoom=").Append(Zoom);
			}
			if (Section != null && Section.Length > 0)
			{
				stringBuilder.Append("&rc:Section=").Append(Section);
			}
			if (Format != null && Format.Length > 0)
			{
				stringBuilder.Append("&rs:Format=").Append(Format);
			}
		}
		else
		{
			if (string.IsNullOrEmpty(ReportSite))
			{
				return null;
			}
			stringBuilder.Append(new UriBuilder(Helper.CombineUrls(ReportSite, "/_layouts/ReportServer/RSViewerPage.aspx")));
			UriBuilder uriBuilder = new UriBuilder(ReportSite);
			string left = Helper.CombineUrls(uriBuilder.Path, DocumentLibrary);
			left = Helper.CombineUrls(left, RdlFile);
			stringBuilder.Append("?rv:RelativeReportUrl=");
			stringBuilder.Append(HttpUtility.UrlKeyValueEncode(left));
			stringBuilder.Append("&rv:Toolbar=");
			stringBuilder.Append(ShowToolbar ? "Full" : "None");
			stringBuilder.Append("&rv:ParamMode=");
			stringBuilder.Append(ShowParameters ? "Displayed" : "Hidden");
			stringBuilder.Append("&rv:DocMapMode=");
			stringBuilder.Append(ShowDocMap ? "Displayed" : "Hidden");
			stringBuilder.Append("&rv:HeaderArea=None");
		}
		if (reportView != null)
		{
			string value = ((ReportMode == SqlReportViewDataServerMode.IntegratedModeV2) ? "&rp:" : "&");
			foreach (BpmProperty property in reportView.Properties)
			{
				if (IsAReportProperty(property.UniqueName, ReportMode) && property is BpmPropertyList && ((BpmPropertyList)property).ListItems[0].Value != null)
				{
					stringBuilder.Append(value).Append(HttpUtility.UrlKeyValueEncode(property.DisplayName)).Append("=")
						.Append(HttpUtility.UrlKeyValueEncode(((BpmPropertyList)property).ListItems[0].Value));
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsAReportProperty(string uniqueName, SqlReportViewDataServerMode serverMode)
	{
		if (uniqueName == null)
		{
			throw new ArgumentNullException("uniqueName");
		}
		string serverModeUniqueId = GetServerModeUniqueId(serverMode);
		if (uniqueName.StartsWith(UniqueParameterId + serverModeUniqueId, StringComparison.Ordinal))
		{
			return true;
		}
		if (serverMode == SqlReportViewDataServerMode.ReportCenter && uniqueName.StartsWith(UniqueParameterId, StringComparison.Ordinal) && !uniqueName.StartsWith(UniqueParameterId + ReportMode_SharepointIntegratedUniqueParameterId, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	public static bool IsAReportPropertyNameMatch(string uniqueName, SqlReportViewDataServerMode serverMode, int index)
	{
		if (uniqueName == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("SQLReport_UniqueName"));
		}
		string serverModeUniqueId = GetServerModeUniqueId(serverMode);
		if (uniqueName == UniqueParameterId + serverModeUniqueId + index.ToString(CultureInfo.CurrentCulture))
		{
			return true;
		}
		if (serverMode == SqlReportViewDataServerMode.ReportCenter && uniqueName.StartsWith(UniqueParameterId, StringComparison.Ordinal) && !uniqueName.StartsWith(UniqueParameterId + ReportMode_SharepointIntegratedUniqueParameterId, StringComparison.Ordinal) && uniqueName == UniqueParameterId + index.ToString(CultureInfo.CurrentCulture))
		{
			return true;
		}
		return false;
	}

	public static string GetParameterPropertyUniqueName(SqlReportViewDataServerMode serverMode, int index)
	{
		string serverModeUniqueId = GetServerModeUniqueId(serverMode);
		return UniqueParameterId + serverModeUniqueId + index.ToString(CultureInfo.CurrentCulture);
	}

	private static string GetServerModeUniqueId(SqlReportViewDataServerMode serverMode)
	{
		string result = "";
		switch (serverMode)
		{
		case SqlReportViewDataServerMode.ReportCenter:
			result = ReportMode_ReportCenterUniqueParameterId;
			break;
		case SqlReportViewDataServerMode.SharepointIntegrated:
		case SqlReportViewDataServerMode.IntegratedModeV2:
			result = ReportMode_SharepointIntegratedUniqueParameterId;
			break;
		}
		return result;
	}

	protected virtual void CopyFrom(SqlReportViewData template)
	{
		ReportMode = template.ReportMode;
		ReportName = template.ReportName;
		ServerAddress = template.ServerAddress;
		ServerUrl = template.ServerUrl;
		ReportUrl = template.ReportUrl;
		ReportPath = template.ReportPath;
		ShowToolbar = template.ShowToolbar;
		ShowParameters = template.ShowParameters;
		ShowDocMap = template.ShowDocMap;
		DocMapId = template.DocMapId;
		Zoom = template.Zoom;
		Section = template.Section;
		Format = template.Format;
		ReportSite = template.ReportSite;
		DocumentLibrary = template.DocumentLibrary;
		RdlFile = template.RdlFile;
	}

	public virtual object Clone()
	{
		SqlReportViewData sqlReportViewData = new SqlReportViewData();
		sqlReportViewData.CopyFrom(this);
		return sqlReportViewData;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is SqlReportViewData sqlReportViewData))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ReportMode_Name"), ReportMode, sqlReportViewData.ReportMode);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ReportName_Name"), ReportName, sqlReportViewData.ReportName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ServerAddress_Name"), ServerAddress, sqlReportViewData.ServerAddress);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ReportUrl_Name"), ReportUrl, sqlReportViewData.ReportUrl);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ServerUrl_Name"), ServerUrl, sqlReportViewData.ServerUrl);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ReportPath_Name"), ReportPath, sqlReportViewData.ReportPath);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_Zoom_Name"), Zoom, sqlReportViewData.Zoom);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_Section_Name"), Section, sqlReportViewData.Section);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_Format_Name"), Format, sqlReportViewData.Format);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_DocMapId_Name"), DocMapId, sqlReportViewData.DocMapId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ShowToolbar_Name"), ShowToolbar, sqlReportViewData.ShowToolbar);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ShowParameters_Name"), ShowParameters, sqlReportViewData.ShowParameters);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_ShowDocMap_Name"), ShowDocMap, sqlReportViewData.ShowDocMap);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_Site_Name"), ReportSite, sqlReportViewData.ReportSite);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_DocLibrary_Name"), DocumentLibrary, sqlReportViewData.DocumentLibrary);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("SqlReportView_RdlFile_Name"), RdlFile, sqlReportViewData.RdlFile);
		return diffCollection;
	}
}
