using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

public class HighConfidenceResultsDataSourceView : SearchResultsBaseDatasourceView
{
	private XmlDocument _resultsXmlDoc;

	private bool _resultsFetched;

	public XmlDocument ResultsXml
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (_resultsFetched)
			{
				return _resultsXmlDoc;
			}
			_resultsFetched = true;
			FullResultLocationList fullResultLocationList = null;
			foreach (LocationList item in base.QueryManager)
			{
				if (item is FullResultLocationList)
				{
					fullResultLocationList = (FullResultLocationList)item;
					break;
				}
			}
			if (fullResultLocationList == null)
			{
				return null;
			}
			foreach (Location item2 in fullResultLocationList)
			{
				base.QueryManager.SendRequest(fullResultLocationList, fullResultLocationList.ItemsPerPage);
				SharePointSearchRuntime sharePointSearchRuntime = null;
				FASTSearchRuntime fASTSearchRuntime = null;
				if (item2.LocationRuntime is SharePointSearchRuntime)
				{
					sharePointSearchRuntime = item2.LocationRuntime as SharePointSearchRuntime;
				}
				if (item2.LocationRuntime is FASTSearchRuntime)
				{
					fASTSearchRuntime = item2.LocationRuntime as FASTSearchRuntime;
				}
				if (sharePointSearchRuntime == null && fASTSearchRuntime == null)
				{
					continue;
				}
				XmlDocument xmlDocument = null;
				xmlDocument = ((sharePointSearchRuntime == null) ? fASTSearchRuntime.XmlHighConfDoc : sharePointSearchRuntime.XmlHighConfDoc);
				if (xmlDocument == null)
				{
					continue;
				}
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("(/All_Results/BestBetResults) | (/All_Results/HighConfidenceResults) | (/All_Results/SpecialTermInformation)");
				if (xmlNodeList == null)
				{
					continue;
				}
				_resultsXmlDoc = new XmlDocument();
				XmlElement xmlElement = _resultsXmlDoc.CreateElement("All_Results");
				foreach (XmlNode item3 in xmlNodeList)
				{
					xmlElement.AppendChild(_resultsXmlDoc.ImportNode(item3, deep: true));
				}
				_resultsXmlDoc.AppendChild(xmlElement);
				return _resultsXmlDoc;
			}
			return null;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public HighConfidenceResultsDataSourceView(HighConfidenceResultsDataSource dataSourceOwner, string viewName)
		: base(dataSourceOwner, viewName)
	{
		if (dataSourceOwner == null)
		{
			throw new ArgumentNullException("dataSourceOwner");
		}
		if (!(base.DataSourceOwner is HighConfidenceResultsDataSource highConfidenceResultsDataSource))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!(highConfidenceResultsDataSource.ParentWebpart is HighConfidenceWebPart highConfidenceWebPart))
		{
			throw new ArgumentOutOfRangeException();
		}
		base.QueryManager = SharedQueryManager.GetInstance(((Control)(object)highConfidenceWebPart).Page, highConfidenceWebPart.QueryID).QueryManager;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void SetPropertiesOnQdra()
	{
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		if (ResultsXml == null)
		{
			return null;
		}
		return ResultsXml.CreateNavigator();
	}
}
