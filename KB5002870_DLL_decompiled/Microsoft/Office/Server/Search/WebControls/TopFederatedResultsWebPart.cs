using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:TopFederatedResultsWebPart")]
public class TopFederatedResultsWebPart : SearchResultsBaseWebPart
{
	private string _LocationPriorityList;

	private QueryManager _Qdra;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string LocationPriorityList
	{
		get
		{
			return _LocationPriorityList;
		}
		set
		{
			_LocationPriorityList = value;
		}
	}

	protected override ToolPart ToolPart => (ToolPart)(object)new TopAnswerToolPart();

	public TopFederatedResultsWebPart()
	{
		base.ResultsPerPage = 1;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnInit";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				_Qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page).QueryManager;
				base.OnInit(e);
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "TopAnswer::OnInit", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " CreateChildControls";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			base.CreateChildControls();
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "TopAnswer::CreateChildControls", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		try
		{
			if (((Control)(object)this).Page.IsCallback)
			{
				base.ShouldRender = false;
				return null;
			}
			EnsureWebpartReady();
			TopFederatedResultsDatasource topFederatedResultsDatasource = ((DataFormWebPart)this).DataSource as TopFederatedResultsDatasource;
			XPathNavigator xPathNavigator = topFederatedResultsDatasource.GetView().GetXPathNavigator(null);
			if (xPathNavigator == null)
			{
				return xPathNavigator;
			}
			RecordDataXmlAsInfo(xPathNavigator);
			if (!base.UseLocationVisualization)
			{
				return xPathNavigator;
			}
			TopFederatedResultsDatasourceView topFederatedResultsDatasourceView = topFederatedResultsDatasource.GetView() as TopFederatedResultsDatasourceView;
			LocationConfiguration locationConfiguration = null;
			if (topFederatedResultsDatasourceView == null)
			{
				ULS.SendTraceTag(1684944436u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "There is no dataview so there are no results.");
				return null;
			}
			if (topFederatedResultsDatasourceView.ResultLocation == null)
			{
				ULS.SendTraceTag(1684944437u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "No result location was returned by qdra. So returning null as navigator.");
				return null;
			}
			locationConfiguration = topFederatedResultsDatasourceView.ResultLocation.Config;
			if (locationConfiguration == null)
			{
				ULS.SendTraceTag(1684944438u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "The configuration for the results location returned qdra is null. Returning null navigator.");
				return null;
			}
			Visualization topAnswerVisualization = locationConfiguration.TopAnswerVisualization;
			if (topAnswerVisualization == null)
			{
				ULS.SendTraceTag(1684944439u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Top answer visualisation is null for the result location.");
				return null;
			}
			if (!string.Equals(((DataFormWebPart)this).Xsl, topAnswerVisualization.Xsl, StringComparison.Ordinal))
			{
				((DataFormWebPart)this).Xsl = topAnswerVisualization.Xsl;
			}
			((DataFormWebPart)this).SampleData = topAnswerVisualization.SampleData;
			base.PropertiesToRetrieve = topAnswerVisualization.Properties;
			return xPathNavigator;
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		return null;
	}

	protected override void SetQueryInfoValues()
	{
		if (base.QueryInfo == null)
		{
			ULS.SendTraceTag(1684944440u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryInfo object is null");
			base.ShouldLogQuery = false;
			return;
		}
		base.SetQueryInfoValues();
		if (!(((DataFormWebPart)this).DataSource is TopFederatedResultsDatasource topFederatedResultsDatasource))
		{
			ULS.SendTraceTag(1684944441u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TopFederatedResultsWebPart: Data source is null. Setting ShouldLogQuery to false");
			base.ShouldLogQuery = false;
		}
		else if (topFederatedResultsDatasource.GetView() is TopFederatedResultsDatasourceView { ResultLocation: not null } topFederatedResultsDatasourceView)
		{
			base.QueryInfo.Location = topFederatedResultsDatasourceView.ResultLocation.Config.InternalName;
			base.QueryInfo.QueryGuid = topFederatedResultsDatasourceView.ResultLocation.QueryInfo.QueryGuid;
		}
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new TopFederatedResultsDatasource(this);
	}

	protected override void ConfigureDataSourceProperties()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigureDataSourceProperties();
		if (!(((DataFormWebPart)this).DataSource is TopFederatedResultsDatasource topFederatedResultsDatasource))
		{
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		topFederatedResultsDatasource.LocationPriorityList = LocationPriorityList;
	}

	protected override void SetVisualization()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		string xsl = FederationUtility.LiveSearchTopAnswerXsl;
		if (!(((DataFormWebPart)this).DataSource is TopFederatedResultsDatasource topFederatedResultsDatasource))
		{
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		if (!(topFederatedResultsDatasource.GetView() is TopFederatedResultsDatasourceView topFederatedResultsDatasourceView))
		{
			ULS.SendTraceTag(1731355243u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "There is no dataview so there are no results.");
		}
		else if (topFederatedResultsDatasourceView.LocationList != null && topFederatedResultsDatasourceView.LocationList.Count > 0 && topFederatedResultsDatasourceView.LocationList[0].Config != null && topFederatedResultsDatasourceView.LocationList[0].Config.TopAnswerVisualization != null && !string.IsNullOrEmpty(topFederatedResultsDatasourceView.LocationList[0].Config.TopAnswerVisualization.Xsl))
		{
			xsl = topFederatedResultsDatasourceView.LocationList[0].Config.TopAnswerVisualization.Xsl;
		}
		if (base.UseLocationVisualization)
		{
			((DataFormWebPart)this).Xsl = xsl;
		}
		((DataFormWebPart)this).SampleData = FederationUtility.OpenSearchSampleData;
	}
}
