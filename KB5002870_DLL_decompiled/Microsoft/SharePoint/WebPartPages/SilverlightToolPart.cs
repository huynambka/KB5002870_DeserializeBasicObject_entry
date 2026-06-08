using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SilverlightToolPart : EditorPart
{
	private HiddenField m_hidUrl;

	private HiddenField m_hidAppXml;

	private Button m_linkConfig;

	private CheckBox m_isWindowlessMode;

	private Label m_lblMinRuntimeVersion;

	private TextBox m_minRuntimeVersion;

	private bool m_errorOccured;

	private string m_errorMessage;

	private SPExternalApplicationRegistrationInformation m_regInfo;

	private SPExternalApplicationRegistrationInformation RegistrationInfo
	{
		get
		{
			if (m_regInfo == null)
			{
				m_regInfo = SPExternalApplicationProvider.Provider.GetRegistrationInformation(SPContext.Current.Web);
			}
			return m_regInfo;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs args)
	{
		base.OnInit(args);
		Title = SPResource.GetString("SilverlightToolPartCaption");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		m_hidUrl = new HiddenField();
		m_hidUrl.ID = "HidUrl";
		m_hidAppXml = new HiddenField();
		m_hidAppXml.ID = "HidAppXml";
		m_linkConfig = new Button();
		m_linkConfig.ID = "LnkConfig";
		m_linkConfig.CssClass = "UserButton";
		m_linkConfig.Text = RegistrationInfo.HyperlinkText;
		Controls.Add(m_hidUrl);
		Controls.Add(m_hidAppXml);
		Controls.Add(m_linkConfig);
		if (Utility.CheckForCustomToolpane(Page))
		{
			m_isWindowlessMode = new CheckBox();
			m_isWindowlessMode.ID = "ChkWindowlessMode";
			m_isWindowlessMode.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartWindowlessMode"));
			m_isWindowlessMode.CssClass = "UserInput";
			Controls.Add(m_isWindowlessMode);
			m_lblMinRuntimeVersion = new Label();
			m_lblMinRuntimeVersion.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartMinRuntimeVersion"));
			m_lblMinRuntimeVersion.CssClass = "UserInput";
			Controls.Add(m_lblMinRuntimeVersion);
			m_minRuntimeVersion = new TextBox();
			m_minRuntimeVersion.ID = "TxtMinRuntimeVersion";
			m_minRuntimeVersion.ToolTip = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartMinRuntimeVersion"));
			m_minRuntimeVersion.CssClass = "UserInput";
			Controls.Add(m_minRuntimeVersion);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(this, Page, "core.js", SPUtility.ContextCompatibilityLevel < 15, defer: true);
		ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
		m_linkConfig.OnClientClick = string.Format(CultureInfo.InvariantCulture, "_ConfigSilverlightWebpart('{0}', '{1}', '{2}', {3}, {4}); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(m_hidUrl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(m_hidAppXml.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(RegistrationInfo.HyperlinkUrl), RegistrationInfo.DialogWidth, RegistrationInfo.DialogHeight);
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(RegistrationInfo.Description));
		writer.RenderEndTag();
		writer.WriteBreak();
		m_hidUrl.RenderControl(writer);
		m_hidAppXml.RenderControl(writer);
		writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		m_linkConfig.RenderControl(writer);
		writer.RenderEndTag();
		if (m_errorOccured && !string.IsNullOrEmpty(m_errorMessage))
		{
			writer.WriteBreak();
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorDescription")), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneError ms-ToolPaneBorder", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "ApplyChangesErrorMessagesDiv");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
			writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(m_errorMessage));
			writer.RenderEndTag();
		}
		if (Utility.CheckForCustomToolpane(Page))
		{
			writer.WriteBreak();
			m_isWindowlessMode.RenderControl(writer);
			writer.WriteBreak();
			m_lblMinRuntimeVersion.RenderControl(writer);
			writer.WriteBreak();
			m_minRuntimeVersion.RenderControl(writer);
			writer.WriteBreak();
		}
		writer.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void SyncChanges()
	{
		EnsureChildControls();
		if (base.WebPartToEdit is SilverlightWebPart silverlightWebPart)
		{
			m_hidUrl.Value = ((silverlightWebPart.Url == null) ? string.Empty : silverlightWebPart.Url);
			m_hidAppXml.Value = ((silverlightWebPart.ApplicationXml == null) ? string.Empty : silverlightWebPart.ApplicationXml);
			if (Utility.CheckForCustomToolpane(Page))
			{
				m_isWindowlessMode.Checked = silverlightWebPart.WindowlessMode;
				m_minRuntimeVersion.Text = silverlightWebPart.MinRuntimeVersion;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ApplyChanges()
	{
		EnsureChildControls();
		if (base.WebPartToEdit is SilverlightWebPart silverlightWebPart)
		{
			silverlightWebPart.Url = m_hidUrl.Value;
			if (!string.IsNullOrEmpty(m_hidAppXml.Value))
			{
				try
				{
					SPExternalApplication.ParseFromXml(m_hidAppXml.Value);
				}
				catch (SPExternalApplicationRegistrationException ex)
				{
					m_errorOccured = true;
					m_errorMessage = string.Format(CultureInfo.InvariantCulture, (string)HttpContext.GetGlobalResourceObject("wss", "newslwp_invalidappxmladditionaldetails", CultureInfo.CurrentUICulture), new object[1] { ex.Message });
					return false;
				}
				catch (SPException)
				{
					m_errorOccured = true;
					m_errorMessage = (string)HttpContext.GetGlobalResourceObject("wss", "newslwp_invalidappxml");
					return false;
				}
			}
			silverlightWebPart.ApplicationXml = m_hidAppXml.Value;
			if (Utility.CheckForCustomToolpane(Page))
			{
				silverlightWebPart.WindowlessMode = m_isWindowlessMode.Checked;
				silverlightWebPart.MinRuntimeVersion = m_minRuntimeVersion.Text;
			}
			return true;
		}
		return false;
	}
}
