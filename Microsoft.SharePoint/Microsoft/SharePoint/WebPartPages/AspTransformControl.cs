using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D1C RID: 11548
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class AspTransformControl : Control
	{
		// Token: 0x0601BF0D RID: 114445 RVA: 0x0097D6F0 File Offset: 0x0097B8F0
		public AspTransformControl()
		{
			base.Load += this.AspTransformLoad;
			base.Unload += this.AspTransformUnload;
		}

		// Token: 0x0601BF0E RID: 114446 RVA: 0x0097D7C1 File Offset: 0x0097B9C1
		private void AspTransformLoad(object sender, EventArgs eventArgs)
		{
			ScriptLink.Register(this, this.Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
			this.EnsureChildControls();
		}

		// Token: 0x0601BF0F RID: 114447 RVA: 0x0097D7E3 File Offset: 0x0097B9E3
		private void AspTransformUnload(object sender, EventArgs eventArgs)
		{
			if (this.m_limitedManager != null)
			{
				this.m_limitedManager.Dispose();
			}
			if (this.m_web != null)
			{
				this.m_web.Dispose();
			}
			if (this.m_site != null)
			{
				this.m_site.Dispose();
			}
		}

		// Token: 0x0601BF10 RID: 114448 RVA: 0x0097D820 File Offset: 0x0097BA20
		private void ParseUrlParams()
		{
			if (!SPRequestParameterUtility.IsNotNull(this.Page.Request))
			{
				return;
			}
			this.m_pageUrl = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "pageUrl");
			this.m_sWpId = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "sWpId");
			this.m_sGroupId = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "sGroupId");
			this.m_tWpId = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "tWpId");
			this.m_tGroupId = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "tGroupId");
			this.m_xFormType = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "xFormType");
			this.m_xFormInfo = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "xFormInfo");
			this.m_isMultiGroup = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "isMultiGroup");
			this.m_isConnected = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "isConnected");
		}

		// Token: 0x0601BF11 RID: 114449 RVA: 0x0097D934 File Offset: 0x0097BB34
		private Control GetConfigurationControl(WebPartTransformer transformer)
		{
			Control control = transformer.CreateConfigurationControl();
			if (control == null)
			{
				this.m_errorMessage = WebPartPageResource.GetString("CommunicationErrorCannotFindTransformerConfigurationControl", new object[] { transformer.GetType().ToString() });
				throw new InvalidOperationException(WebPartPageResource.GetString(this.m_errorMessage));
			}
			if (!(control is ITransformerConfigurationControl))
			{
				this.m_errorMessage = WebPartPageResource.GetString("CommunicationErrorMustImplementITransformerConfigurationControl", new object[] { control.GetType().ToString() });
				throw new InvalidOperationException(WebPartPageResource.GetString(this.m_errorMessage));
			}
			return control;
		}

		// Token: 0x0601BF12 RID: 114450 RVA: 0x0097D9C4 File Offset: 0x0097BBC4
		private void SetTransformerConfigurationControlProperties()
		{
			if (this.m_manager.IsV2Interface(this.m_pendingProvider, this.m_pendingProviderConnectionPointID) && this.m_manager.IsV2Interface(this.m_pendingConsumer, this.m_pendingConsumerConnectionPointID))
			{
				return;
			}
			if (this.m_manager.IsV2Interface(this.m_pendingProvider, this.m_pendingProviderConnectionPointID) && this.m_manager.IsAspInterface(this.m_pendingConsumer, this.m_pendingConsumerConnectionPointID))
			{
				this.m_pendingProviderControl = ((WebPart)this.m_pendingProvider).GetConnectionAgentByInterfaceName(this.m_pendingProviderConnectionPointID);
				this.m_pendingConsumerControl = SPWebPartManager.ToControl(this.m_pendingConsumer);
				this.ActivateAspConnection(this.m_pendingProviderControl, this.m_pendingProviderConnectionPoint, this.m_pendingConsumerControl, this.m_pendingConsumerConnectionPoint, this.m_pendingTransformer);
				WebPart spwebPart = ((ConnectionAgent)this.m_pendingProviderControl).SPWebPart;
				if (this.m_pendingProviderControl is RowProviderConnectionAgent)
				{
					RowProviderInitEventArgs e = (RowProviderInitEventArgs)spwebPart.GetInitEventArgs(this.m_pendingProviderConnectionPointID);
					if (e != null)
					{
						((RowProviderConnectionAgent)this.m_pendingProviderControl).RowProviderInit(this.m_pendingProvider, e);
						return;
					}
					this.m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", new object[] { spwebPart.Title });
					return;
				}
			}
			else if (this.m_manager.IsAspInterface(this.m_pendingProvider, this.m_pendingProviderConnectionPointID) && this.m_manager.IsV2Interface(this.m_pendingConsumer, this.m_pendingConsumerConnectionPointID))
			{
				this.m_pendingProviderControl = SPWebPartManager.ToControl(this.m_pendingProvider);
				this.m_pendingConsumerControl = ((WebPart)this.m_pendingConsumer).GetConnectionAgentByInterfaceName(this.m_pendingConsumerConnectionPointID);
				this.ActivateAspConnection(this.m_pendingProviderControl, this.m_pendingProviderConnectionPoint, this.m_pendingConsumerControl, this.m_pendingConsumerConnectionPoint, this.m_pendingTransformer);
				WebPart spwebPart2 = ((ConnectionAgent)this.m_pendingConsumerControl).SPWebPart;
				if (this.m_pendingConsumerControl is CellConsumerConnectionAgent)
				{
					CellConsumerInitEventArgs e2 = (CellConsumerInitEventArgs)spwebPart2.GetInitEventArgs(this.m_pendingConsumerConnectionPointID);
					if (e2 != null)
					{
						((CellConsumerConnectionAgent)this.m_pendingConsumerControl).CellConsumerInit(this.m_pendingConsumer, e2);
						return;
					}
					this.m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", new object[] { spwebPart2.Title });
					return;
				}
				else if (this.m_pendingConsumerControl is FilterConsumerConnectionAgent)
				{
					FilterConsumerInitEventArgs e3 = (FilterConsumerInitEventArgs)spwebPart2.GetInitEventArgs(this.m_pendingConsumerConnectionPointID);
					if (e3 != null)
					{
						((FilterConsumerConnectionAgent)this.m_pendingConsumerControl).FilterConsumerInit(this.m_pendingConsumer, e3);
						return;
					}
					this.m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", new object[] { spwebPart2.Title });
					return;
				}
				else if (this.m_pendingConsumerControl is ParametersInConsumerConnectionAgent)
				{
					ParametersInConsumerInitEventArgs e4 = (ParametersInConsumerInitEventArgs)spwebPart2.GetInitEventArgs(this.m_pendingConsumerConnectionPointID);
					if (e4 != null)
					{
						((ParametersInConsumerConnectionAgent)this.m_pendingConsumerControl).ParametersInConsumerInit(this.m_pendingConsumer, e4);
						return;
					}
					this.m_errorMessage = WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", new object[] { spwebPart2.Title });
					return;
				}
			}
			else if (this.m_manager.IsAspInterface(this.m_pendingProvider, this.m_pendingProviderConnectionPointID) && this.m_manager.IsAspInterface(this.m_pendingConsumer, this.m_pendingConsumerConnectionPointID))
			{
				this.m_pendingProviderControl = SPWebPartManager.ToControl(this.m_pendingProvider);
				this.m_pendingConsumerControl = SPWebPartManager.ToControl(this.m_pendingConsumer);
				this.ActivateAspConnection(this.m_pendingProviderControl, this.m_pendingProviderConnectionPoint, this.m_pendingConsumerControl, this.m_pendingConsumerConnectionPoint, this.m_pendingTransformer);
			}
		}

		// Token: 0x0601BF13 RID: 114451 RVA: 0x0097DD38 File Offset: 0x0097BF38
		private void ActivateAspConnection(Control providerControl, ProviderConnectionPoint providerConnectionPoint, Control consumerControl, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			object @object = providerConnectionPoint.GetObject(providerControl);
			object obj = transformer.Transform(@object);
			consumerConnectionPoint.SetObject(consumerControl, obj);
		}

		// Token: 0x0601BF14 RID: 114452 RVA: 0x0097DD5F File Offset: 0x0097BF5F
		private void OnConfigurationControlCancelled(object sender, EventArgs e)
		{
			this.m_isCancelled = "True";
		}

		// Token: 0x0601BF15 RID: 114453 RVA: 0x0097DD6C File Offset: 0x0097BF6C
		private void OnConfigurationControlSucceeded(object sender, EventArgs e)
		{
			this.m_xFormInfo = this.m_manager.GetSerializedConfig(this.m_pendingTransformer);
			this.m_isSucceeded = "True";
		}

		// Token: 0x0601BF16 RID: 114454 RVA: 0x0097DD90 File Offset: 0x0097BF90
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
				this.ParseUrlParams();
				Uri uri = new Uri(this.m_pageUrl);
				string absoluteUri = uri.AbsoluteUri;
				string urlKeyValue = SPUtility.GetUrlKeyValue(this.m_pageUrl, "PageView");
				PageView pageView = PageView.Default;
				if (SPUtility.StsCompareStrings(urlKeyValue, "Shared"))
				{
					pageView = PageView.Shared;
				}
				else if (SPUtility.StsCompareStrings(urlKeyValue, "Personal"))
				{
					pageView = PageView.Personal;
				}
				this.m_site = new SPSite(absoluteUri);
				this.m_web = this.m_site.OpenWeb();
				this.m_limitedManager = this.m_web.GetLimitedWebPartManagerInternal(uri, pageView, true, false);
				this.m_manager = this.m_limitedManager.WebPartManager;
				WebPart webPart = this.m_limitedManager.WebParts[this.m_sWpId];
				WebPart webPart2 = this.m_limitedManager.WebParts[this.m_tWpId];
				this.m_pendingProviderConnectionPoint = this.m_manager.GetProviderConnectionPoints(webPart)[this.m_sGroupId];
				if (this.m_pendingProviderConnectionPoint != null)
				{
					this.m_pendingProvider = webPart;
					this.m_pendingConsumer = webPart2;
					this.m_pendingProviderConnectionPointID = this.m_sGroupId;
					this.m_pendingConsumerConnectionPointID = this.m_tGroupId;
					this.m_pendingConsumerConnectionPoint = this.m_manager.GetConsumerConnectionPoints(this.m_pendingConsumer)[this.m_pendingConsumerConnectionPointID];
				}
				else
				{
					this.m_pendingProvider = webPart2;
					this.m_pendingConsumer = webPart;
					this.m_pendingProviderConnectionPointID = this.m_tGroupId;
					this.m_pendingConsumerConnectionPointID = this.m_sGroupId;
					this.m_pendingProviderConnectionPoint = this.m_manager.GetProviderConnectionPoints(this.m_pendingProvider)[this.m_pendingProviderConnectionPointID];
					this.m_pendingConsumerConnectionPoint = this.m_manager.GetConsumerConnectionPoints(this.m_pendingConsumer)[this.m_pendingConsumerConnectionPointID];
				}
				this.m_pendingTransformer = this.m_manager.GetTransformer(this.m_xFormType, this.m_xFormInfo);
				if (this.m_pendingTransformer == null)
				{
					this.m_errorMessage = WebPartPageResource.GetString("CommunicationErrorCannotFindTransformerControl", new object[] { this.m_xFormType });
					throw new InvalidOperationException(this.m_errorMessage);
				}
				this.m_pendingTransformerConfigurationControl = this.GetConfigurationControl(this.m_pendingTransformer);
				if (this.m_pendingTransformerConfigurationControl != null)
				{
					((ITransformerConfigurationControl)this.m_pendingTransformerConfigurationControl).Cancelled += this.OnConfigurationControlCancelled;
					((ITransformerConfigurationControl)this.m_pendingTransformerConfigurationControl).Succeeded += this.OnConfigurationControlSucceeded;
				}
				this.SetTransformerConfigurationControlProperties();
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
				tableCell3.Controls.Add(new LiteralControl(string.Concat(new string[]
				{
					"\r\n<a href=\"javascript:HelpWindowKey('WSSEndUser_ConnectionDB');\" \r\n    onclick=\"javascript:HelpWindowKey('WSSEndUser_ConnectionDB'); return false;\" \r\n    tabindex=\"0\">\r\n    <img style=\"cursor:pointer;\" \r\n        title=\"",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")),
					"\" \r\n        alt=\"",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HelpToolTip")),
					"\" \r\n        border=\"0\" \r\n        style=\"display: inline\" \r\n        src=\"/",
					SPUtility.ContextLayoutsFolder,
					"/images/tphelp.gif\"></img></a>&#160;"
				})));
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
				tableCell6.Controls.Add(this.m_pendingTransformerConfigurationControl);
				tableCell6.Attributes["align"] = "center";
				tableCell6.Height = new Unit(100.0, UnitType.Percentage);
				tableRow6.Controls.Add(tableCell6);
				table.Controls.Add(tableRow6);
			}
			catch
			{
			}
			this.Controls.Add(table);
		}

		// Token: 0x0601BF17 RID: 114455 RVA: 0x0097E450 File Offset: 0x0097C650
		private void RenderHiddenValues(HtmlTextWriter writer)
		{
			SPHttpUtility.NoEncode("<input id='MS_XFORMINFO' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_xFormInfo) + "'></input>", writer);
			SPHttpUtility.NoEncode("<input id='MS_ISMULTIGROUP' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_isMultiGroup) + "'></input>", writer);
			SPHttpUtility.NoEncode("<input id='MS_ISCONNECTED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_isConnected) + "'></input>", writer);
			SPHttpUtility.NoEncode("<input id='MS_ISCANCELLED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_isCancelled) + "'></input>", writer);
			SPHttpUtility.NoEncode("<input id='MS_ISSUCCEEDED' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_isSucceeded) + "'></input>", writer);
			SPHttpUtility.NoEncode("<input id='MS_ERRORMESSAGE' type=\"hidden\" value='" + SPHttpUtility.HtmlEncode(this.m_errorMessage) + "'></input>", writer);
		}

		// Token: 0x0601BF18 RID: 114456 RVA: 0x0097E51D File Offset: 0x0097C71D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderChildren(writer);
			this.RenderHiddenValues(writer);
		}

		// Token: 0x040175B3 RID: 95667
		private const string m_removeEventHandler = "MSOConn_RemoveHandler";

		// Token: 0x040175B4 RID: 95668
		private const string m_chooseEventHandler = "MSOConn_ChooseHandler";

		// Token: 0x040175B5 RID: 95669
		private const string m_closeEventHandler = "MSOConn_CloseHandler";

		// Token: 0x040175B6 RID: 95670
		private const string m_tableId = "MS_Table";

		// Token: 0x040175B7 RID: 95671
		private const string m_errorId = "MS_ErrorDiv";

		// Token: 0x040175B8 RID: 95672
		private string m_pageUrl = string.Empty;

		// Token: 0x040175B9 RID: 95673
		private string m_sWpId = string.Empty;

		// Token: 0x040175BA RID: 95674
		private string m_sGroupId = string.Empty;

		// Token: 0x040175BB RID: 95675
		private string m_tWpId = string.Empty;

		// Token: 0x040175BC RID: 95676
		private string m_tGroupId = string.Empty;

		// Token: 0x040175BD RID: 95677
		private string m_xFormType = string.Empty;

		// Token: 0x040175BE RID: 95678
		private string m_xFormInfo = string.Empty;

		// Token: 0x040175BF RID: 95679
		private string m_isMultiGroup = string.Empty;

		// Token: 0x040175C0 RID: 95680
		private string m_isConnected = string.Empty;

		// Token: 0x040175C1 RID: 95681
		private SPSite m_site;

		// Token: 0x040175C2 RID: 95682
		private SPWeb m_web;

		// Token: 0x040175C3 RID: 95683
		private SPLimitedWebPartManager m_limitedManager;

		// Token: 0x040175C4 RID: 95684
		private SPWebPartManager m_manager;

		// Token: 0x040175C5 RID: 95685
		private string m_errorMessage = string.Empty;

		// Token: 0x040175C6 RID: 95686
		private string m_isCancelled = "False";

		// Token: 0x040175C7 RID: 95687
		private string m_isSucceeded = "False";

		// Token: 0x040175C8 RID: 95688
		private WebPart m_pendingProvider;

		// Token: 0x040175C9 RID: 95689
		private Control m_pendingProviderControl;

		// Token: 0x040175CA RID: 95690
		private string m_pendingProviderConnectionPointID = string.Empty;

		// Token: 0x040175CB RID: 95691
		private ProviderConnectionPoint m_pendingProviderConnectionPoint;

		// Token: 0x040175CC RID: 95692
		private WebPart m_pendingConsumer;

		// Token: 0x040175CD RID: 95693
		private Control m_pendingConsumerControl;

		// Token: 0x040175CE RID: 95694
		private string m_pendingConsumerConnectionPointID = string.Empty;

		// Token: 0x040175CF RID: 95695
		private ConsumerConnectionPoint m_pendingConsumerConnectionPoint;

		// Token: 0x040175D0 RID: 95696
		private WebPartTransformer m_pendingTransformer;

		// Token: 0x040175D1 RID: 95697
		private Control m_pendingTransformerConfigurationControl;
	}
}
