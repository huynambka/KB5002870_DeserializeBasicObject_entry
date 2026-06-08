using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class AspTransformControl : Control
{
	private const string m_removeEventHandler = "MSOConn_RemoveHandler";

	private const string m_chooseEventHandler = "MSOConn_ChooseHandler";

	private const string m_closeEventHandler = "MSOConn_CloseHandler";

	private const string m_tableId = "MS_Table";

	private const string m_errorId = "MS_ErrorDiv";

	private string m_pageUrl = string.Empty;

	private string m_sWpId = string.Empty;

	private string m_sGroupId = string.Empty;

	private string m_tWpId = string.Empty;

	private string m_tGroupId = string.Empty;

	private string m_xFormType = string.Empty;

	private string m_xFormInfo = string.Empty;

	private string m_isMultiGroup = string.Empty;

	private string m_isConnected = string.Empty;

	private SPSite m_site;

	private SPWeb m_web;

	private SPLimitedWebPartManager m_limitedManager;

	private SPWebPartManager m_manager;

	private string m_errorMessage = string.Empty;

	private string m_isCancelled = "False";

	private string m_isSucceeded = "False";

	private System.Web.UI.WebControls.WebParts.WebPart m_pendingProvider;

	private Control m_pendingProviderControl;

	private string m_pendingProviderConnectionPointID = string.Empty;

	private ProviderConnectionPoint m_pendingProviderConnectionPoint;

	private System.Web.UI.WebControls.WebParts.WebPart m_pendingConsumer;

	private Control m_pendingConsumerControl;

	private string m_pendingConsumerConnectionPointID = string.Empty;

	private ConsumerConnectionPoint m_pendingConsumerConnectionPoint;

	private WebPartTransformer m_pendingTransformer;

	private Control m_pendingTransformerConfigurationControl;

	public AspTransformControl()
	{
		base.Load += AspTransformLoad;
		base.Unload += AspTransformUnload;
	}

	private void AspTransformLoad(object sender, EventArgs eventArgs)
	{
		ScriptLink.Register(this, Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		EnsureChildControls();
	}

	private void AspTransformUnload(object sender, EventArgs eventArgs)
	{
		if (m_limitedManager != null)
		{
			m_limitedManager.Dispose();
		}
		if (m_web != null)
		{
			m_web.Dispose();
		}
		if (m_site != null)
		{
			m_site.Dispose();
		}
	}

	private void ParseUrlParams()
	{
		if (SPRequestParameterUtility.IsNotNull(Page.Request))
		{
			m_pageUrl = SPRequestParameterUtility.GetValue<string>(Page.Request, "pageUrl");
			m_sWpId = SPRequestParameterUtility.GetValue<string>(Page.Request, "sWpId");
			m_sGroupId = SPRequestParameterUtility.GetValue<string>(Page.Request, "sGroupId");
			m_tWpId = SPRequestParameterUtility.GetValue<string>(Page.Request, "tWpId");
			m_tGroupId = SPRequestParameterUtility.GetValue<string>(Page.Request, "tGroupId");
			m_xFormType = SPRequestParameterUtility.GetValue<string>(Page.Request, "xFormType");
			m_xFormInfo = SPRequestParameterUtility.GetValue<string>(Page.Request, "xFormInfo");
			m_isMultiGroup = SPRequestParameterUtility.GetValue<string>(Page.Request, "isMultiGroup");
			m_isConnected = SPRequestParameterUtility.GetValue<string>(Page.Request, "isConnected");
		}
	}

	private Control GetConfigurationControl(WebPartTransformer transformer)
	{
		Control control = null;
		control = transformer.CreateConfigurationControl();
		if (control == null)
		{
			m_errorMessage = WebPartPageResource.GetString("CommunicationErrorCannotFindTransformerConfigurationControl", transformer.GetType().ToString());
			throw new InvalidOperationException(WebPartPageResource.GetString(m_errorMessage));
		}
		if (!(control is ITransformerConfigurationControl))
		{
			m_errorMessage = WebPartPageResource.GetString("CommunicationErrorMustImplementITransformerConfigurationControl", control.GetType().ToString());
			throw new InvalidOperationException(WebPartPageResource.GetString(m_errorMessage));
		}
		return control;
	}

	private void SetTransformerConfigurationControlProperties()
	{
		if (m_manager.IsV2Interface(m_pendingProvider, m_pendingProviderConnectionPointID) && m_manager.IsV2Interface(m_pendingConsumer, m_pendingConsumerConnectionPointID))
		{
			return;
		}
		if (m_manager.IsV2Interface(m_pendingProvider, m_pendingProviderConnectionPointID) && m_manager.IsAspInterface(m_pendingConsumer, m_pendingConsumerConnectionPointID))
		{
			m_pendingProviderControl = ((WebPart)m_pendingProvider).GetConnectionAgentByInterfaceName(m_pendingProviderConnectionPointID);
			m_pendingConsumerControl = SPWebPartManager.ToControl(m_pendingConsumer);
			ActivateAspConnection(m_pendingProviderControl, m_pendingProviderConnectionPoint, m_pendingConsumerControl, m_pendingConsumerConnectionPoint, m_pendingTransformer);
			WebPart sPWebPart = ((ConnectionAgent)m_pendingProviderControl).SPWebPart;
			if (m_pendingProviderControl is RowProviderConnectionAgent)
			{
				RowProviderInitEventArgs e = (RowProviderInitEventArgs)sPWebPart.GetInitEventArgs(m_pendingProviderConnectionPointID);
				if (e != null)
				{
					((RowProviderConnectionAgent)m_pendingProviderControl).RowProviderInit(m_pendingProvider, e);
					return;
				}
				m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", sPWebPart.Title);
			}
		}
		else if (m_manager.IsAspInterface(m_pendingProvider, m_pendingProviderConnectionPointID) && m_manager.IsV2Interface(m_pendingConsumer, m_pendingConsumerConnectionPointID))
		{
			m_pendingProviderControl = SPWebPartManager.ToControl(m_pendingProvider);
			m_pendingConsumerControl = ((WebPart)m_pendingConsumer).GetConnectionAgentByInterfaceName(m_pendingConsumerConnectionPointID);
			ActivateAspConnection(m_pendingProviderControl, m_pendingProviderConnectionPoint, m_pendingConsumerControl, m_pendingConsumerConnectionPoint, m_pendingTransformer);
			WebPart sPWebPart2 = ((ConnectionAgent)m_pendingConsumerControl).SPWebPart;
			if (m_pendingConsumerControl is CellConsumerConnectionAgent)
			{
				CellConsumerInitEventArgs e2 = (CellConsumerInitEventArgs)sPWebPart2.GetInitEventArgs(m_pendingConsumerConnectionPointID);
				if (e2 != null)
				{
					((CellConsumerConnectionAgent)m_pendingConsumerControl).CellConsumerInit(m_pendingConsumer, e2);
					return;
				}
				m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", sPWebPart2.Title);
			}
			else if (m_pendingConsumerControl is FilterConsumerConnectionAgent)
			{
				FilterConsumerInitEventArgs e3 = (FilterConsumerInitEventArgs)sPWebPart2.GetInitEventArgs(m_pendingConsumerConnectionPointID);
				if (e3 != null)
				{
					((FilterConsumerConnectionAgent)m_pendingConsumerControl).FilterConsumerInit(m_pendingConsumer, e3);
					return;
				}
				m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", sPWebPart2.Title);
			}
			else if (m_pendingConsumerControl is ParametersInConsumerConnectionAgent)
			{
				ParametersInConsumerInitEventArgs e4 = (ParametersInConsumerInitEventArgs)sPWebPart2.GetInitEventArgs(m_pendingConsumerConnectionPointID);
				if (e4 != null)
				{
					((ParametersInConsumerConnectionAgent)m_pendingConsumerControl).ParametersInConsumerInit(m_pendingConsumer, e4);
					return;
				}
				m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", sPWebPart2.Title);
			}
		}
		else if (m_manager.IsAspInterface(m_pendingProvider, m_pendingProviderConnectionPointID) && m_manager.IsAspInterface(m_pendingConsumer, m_pendingConsumerConnectionPointID))
		{
			m_pendingProviderControl = SPWebPartManager.ToControl(m_pendingProvider);
			m_pendingConsumerControl = SPWebPartManager.ToControl(m_pendingConsumer);
			ActivateAspConnection(m_pendingProviderControl, m_pendingProviderConnectionPoint, m_pendingConsumerControl, m_pendingConsumerConnectionPoint, m_pendingTransformer);
		}
	}

	private void ActivateAspConnection(Control providerControl, ProviderConnectionPoint providerConnectionPoint, Control consumerControl, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
	{
		object providerData = providerConnectionPoint.GetObject(providerControl);
		object data = transformer.Transform(providerData);
		consumerConnectionPoint.SetObject(consumerControl, data);
	}

	private void OnConfigurationControlCancelled(object sender, EventArgs e)
	{
		m_isCancelled = "True";
	}

	private void OnConfigurationControlSucceeded(object sender, EventArgs e)
	{
		m_xFormInfo = m_manager.GetSerializedConfig(m_pendingTransformer);
		m_isSucceeded = "True";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		CssRegistration.Register(this, "WPEditModev4.css");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			CssRegistration.Register(this, "default");
		}
		Table table = new Table();
		table.Attributes["class"] = "UserButton ms-BuilderBackground";
		table.Height = Unit.Percentage(100.0);
		table.Width = Unit.Percentage(100.0);
		table.Attributes["align"] = "center";
		table.Attributes["id"] = "MS_Table";
		table.CellPadding = 2;
		table.BorderWidth = 1;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-ConnError";
		tableCell.Controls.Add(new LiteralControl("<div id='MS_ErrorDiv'></div>"));
		tableRow.Controls.Add(tableCell);
		table.Controls.Add(tableRow);
		try
		{
			ParseUrlParams();
			Uri uri = new Uri(m_pageUrl);
			string absoluteUri = uri.AbsoluteUri;
			string urlKeyValue = SPUtility.GetUrlKeyValue(m_pageUrl, "PageView");
			PageView requestedView = PageView.Default;
			if (SPUtility.StsCompareStrings(urlKeyValue, "Shared"))
			{
				requestedView = PageView.Shared;
			}
			else if (SPUtility.StsCompareStrings(urlKeyValue, "Personal"))
			{
				requestedView = PageView.Personal;
			}
			m_site = new SPSite(absoluteUri);
			m_web = m_site.OpenWeb();
			m_limitedManager = m_web.GetLimitedWebPartManagerInternal(uri, requestedView, forRender: true, includeHidden: false);
			m_manager = m_limitedManager.WebPartManager;
			System.Web.UI.WebControls.WebParts.WebPart webPart = m_limitedManager.WebParts[m_sWpId];
			System.Web.UI.WebControls.WebParts.WebPart webPart2 = m_limitedManager.WebParts[m_tWpId];
			m_pendingProviderConnectionPoint = m_manager.GetProviderConnectionPoints(webPart)[m_sGroupId];
			if (m_pendingProviderConnectionPoint != null)
			{
				m_pendingProvider = webPart;
				m_pendingConsumer = webPart2;
				m_pendingProviderConnectionPointID = m_sGroupId;
				m_pendingConsumerConnectionPointID = m_tGroupId;
				m_pendingConsumerConnectionPoint = m_manager.GetConsumerConnectionPoints(m_pendingConsumer)[m_pendingConsumerConnectionPointID];
			}
			else
			{
				m_pendingProvider = webPart2;
				m_pendingConsumer = webPart;
				m_pendingProviderConnectionPointID = m_tGroupId;
				m_pendingConsumerConnectionPointID = m_sGroupId;
				m_pendingProviderConnectionPoint = m_manager.GetProviderConnectionPoints(m_pendingProvider)[m_pendingProviderConnectionPointID];
				m_pendingConsumerConnectionPoint = m_manager.GetConsumerConnectionPoints(m_pendingConsumer)[m_pendingConsumerConnectionPointID];
			}
			m_pendingTransformer = m_manager.GetTransformer(m_xFormType, m_xFormInfo);
			if (m_pendingTransformer == null)
			{
				m_errorMessage = WebPartPageResource.GetString("CommunicationErrorCannotFindTransformerControl", m_xFormType);
				throw new InvalidOperationException(m_errorMessage);
			}
			m_pendingTransformerConfigurationControl = GetConfigurationControl(m_pendingTransformer);
			if (m_pendingTransformerConfigurationControl != null)
			{
				((ITransformerConfigurationControl)m_pendingTransformerConfigurationControl).Cancelled += OnConfigurationControlCancelled;
				((ITransformerConfigurationControl)m_pendingTransformerConfigurationControl).Succeeded += OnConfigurationControlSucceeded;
			}
			SetTransformerConfigurationControlProperties();
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			tableCell2.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			Table table2 = new Table();
			table2.CellPadding = 0;
			table2.CellSpacing = 0;
			table2.Width = new Unit(100.0, UnitType.Percentage);
			table2.CssClass = "ms-toolbar";
			TableRow tableRow3 = new TableRow();
			TableCell tableCell3 = new TableCell();
			tableCell3.VerticalAlign = VerticalAlign.Middle;
			tableCell3.Width = new Unit(50.0, UnitType.Percentage);
			tableCell3.Controls.Add(new LiteralControl("\r\n<table>\r\n    <tr>\r\n        <td>\r\n            <input id=\"MS_REMBUTTON\" \r\n                type=\"button\" \r\n                class=\"UserButton\" \r\n                style=\"display:none;\" \r\n                tabindex=\"0\" \r\n                onclick=\"javascript:MSOConn_RemoveHandler(); return false;\"\r\n                value=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RemoveConnection")) + "\" />\r\n        </td>\r\n    </tr>\r\n</table>"));
			tableRow3.Controls.Add(tableCell3);
			tableCell3 = new TableCell();
			tableCell3.Width = new Unit(50.0, UnitType.Percentage);
			tableCell3.Attributes["align"] = (Utility.IsBidiWeb() ? "left" : "right");
			tableCell3.VerticalAlign = VerticalAlign.Middle;
			tableCell3.Controls.Add(new LiteralControl("\r\n<a href=\"javascript:HelpWindowKey('WSSEndUser_ConnectionDB');\" \r\n    onclick=\"javascript:HelpWindowKey('WSSEndUser_ConnectionDB'); return false;\" \r\n    tabindex=\"0\">\r\n    <img style=\"cursor:pointer;\" \r\n        title=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")) + "\" \r\n        alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")) + "\" \r\n        border=\"0\" \r\n        style=\"display: inline\" \r\n        src=\"/" + SPUtility.ContextLayoutsFolder + "/images/tphelp.gif\"></img></a>&#160;"));
			tableRow3.Controls.Add(tableCell3);
			table2.Controls.Add(tableRow3);
			tableCell2.Controls.Add(table2);
			tableRow2.Controls.Add(tableCell2);
			table.Controls.Add(tableRow2);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			tableCell4.ID = "MS_CONNECTIONCHOOSER";
			tableCell4.Style[HtmlTextWriterStyle.Display] = "none";
			tableCell4.Controls.Add(new LiteralControl("\r\n<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">\r\n    <tr>\r\n        <td>\r\n            <nobr width=\"100%\">\r\n                <span align=\"center\" class=\"ConnectionConfigureInactiveTab\">\r\n                    <a id=\"MS_CHOOSEBUTTON\" \r\n                        class=\"ConnectionTabLink\" \r\n                        style=\"display:none\" \r\n                        tabindex=\"0\" \r\n                        href=\"javascript:MSOConn_ChooseHandler();\" \r\n                        onclick=\"javascript:MSOConn_ChooseHandler(); return false;\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ChooseConnection")) + "</a>\r\n                </span>"));
			tableCell4.Controls.Add(new LiteralControl("\r\n                <span align=\"center\" class=\"ConnectionConfigureActiveTab\" id=\"MS_CONFIGUREBUTTON\" tabindex=\"0\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ConfigureConnection")) + "</span>\r\n            </nobr>"));
			tableCell4.Controls.Add(new LiteralControl("\r\n        </td>\r\n        <td width=\"100%\">\r\n            <span width=\"100%\" class=\"UserConnectionTop\">&#160;</span>\r\n        </td>\r\n    </tr>\r\n</table>"));
			tableRow4.Controls.Add(tableCell4);
			table.Controls.Add(tableRow4);
			TableRow tableRow5 = new TableRow();
			TableCell tableCell5 = new TableCell();
			tableCell5.CssClass = "ms-connectionSettingsText";
			tableCell5.Text = SPHttpUtility.NoEncode(WebPartPageResource.GetString("ConnectionSettingsLabel"));
			tableRow5.Controls.Add(tableCell5);
			table.Controls.Add(tableRow5);
			TableRow tableRow6 = new TableRow();
			TableCell tableCell6 = new TableCell();
			tableCell6.CssClass = "ms-connectionSettingsBorder";
			tableCell6.Controls.Add(m_pendingTransformerConfigurationControl);
			tableCell6.Attributes["align"] = "center";
			tableCell6.Height = new Unit(100.0, UnitType.Percentage);
			tableRow6.Controls.Add(tableCell6);
			table.Controls.Add(tableRow6);
		}
		catch
		{
		}
		Controls.Add(table);
	}

	private void RenderHiddenValues(HtmlTextWriter writer)
	{
		SPHttpUtility.NoEncode("<input id='MS_XFORMINFO' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_xFormInfo) + "'></input>", writer);
		SPHttpUtility.NoEncode("<input id='MS_ISMULTIGROUP' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_isMultiGroup) + "'></input>", writer);
		SPHttpUtility.NoEncode("<input id='MS_ISCONNECTED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_isConnected) + "'></input>", writer);
		SPHttpUtility.NoEncode("<input id='MS_ISCANCELLED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_isCancelled) + "'></input>", writer);
		SPHttpUtility.NoEncode("<input id='MS_ISSUCCEEDED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_isSucceeded) + "'></input>", writer);
		SPHttpUtility.NoEncode("<input id='MS_ERRORMESSAGE' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(m_errorMessage) + "'></input>", writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		RenderChildren(writer);
		RenderHiddenValues(writer);
	}
}
