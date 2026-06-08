using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TenantFormsPage : LayoutsPageBase
{
	private CheckBox _enableUserSolutionActivationChoice;

	private CheckBox _enableUserSolutionRenderingChoice;

	private CheckBox _customizeExemptUsersChoice;

	private TextBox _newExemptUserAgentTextBox;

	private Button _addExemptUserAgentButton;

	private Button _removeExemptUserAgentButton;

	private ListBox _exemptUserAgentsListBox;

	private static string IpfsUri = "https://aka.ms/ipfs";

	protected CheckBox EnableUserSolutionActivationChoice
	{
		get
		{
			return _enableUserSolutionActivationChoice;
		}
		set
		{
			_enableUserSolutionActivationChoice = value;
		}
	}

	protected CheckBox EnableUserSolutionRenderingChoice
	{
		get
		{
			return _enableUserSolutionRenderingChoice;
		}
		set
		{
			_enableUserSolutionRenderingChoice = value;
		}
	}

	protected CheckBox CustomizeExemptUsersChoice
	{
		get
		{
			return _customizeExemptUsersChoice;
		}
		set
		{
			_customizeExemptUsersChoice = value;
		}
	}

	protected TextBox NewExemptUserAgentTextBox
	{
		get
		{
			return _newExemptUserAgentTextBox;
		}
		set
		{
			_newExemptUserAgentTextBox = value;
		}
	}

	protected Button AddExemptUserAgentButton
	{
		get
		{
			return _addExemptUserAgentButton;
		}
		set
		{
			_addExemptUserAgentButton = value;
		}
	}

	protected Button RemoveExemptUserAgentButton
	{
		get
		{
			return _removeExemptUserAgentButton;
		}
		set
		{
			_removeExemptUserAgentButton = value;
		}
	}

	protected ListBox ExemptUserAgentsListBox
	{
		get
		{
			return _exemptUserAgentsListBox;
		}
		set
		{
			_exemptUserAgentsListBox = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between I4 and Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPOTenantAdmin_V1_InfoPathOnLoad), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPComponentId.SPOTenantAdmin), NullableEnum.op_Implicit((Enum)SPFeatureId.SPOTenantAdmin_V1), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent(val, SPLogLevel.Information, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\xdserver\\src\\Microsoft.Office.InfoPath.Server\\WSS\\layouts\\TenantForms.FormServer.aspx.cs", 81);
		InfoPathHelper.EnsureFrameOptionsHeader(HttpContext.Current);
		FormsService local = FormsService.GetLocal();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !local.AllowUserFormBrowserEnabling && !local.AllowUserFormBrowserRendering)
		{
			throw new FileNotFoundException();
		}
		((LayoutsPageBase)this).OnLoad(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null)
		{
			throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.TenantAdminAssociationError));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NonTenantAdministrationSite));
		}
		if (SPSiteSubscriptionSettingsManager.LocalOrThrow == null)
		{
			return;
		}
		((Control)(object)this).Context.Response.CacheControl = "no-cache";
		((Control)(object)this).Context.Response.Expires = -1;
		((Control)(object)this).Context.Response.AppendHeader("Pragma", "no-cache");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!SiteSubscriptionUtils.IsTenantAdminSite(SPContext.Current.Site))
			{
				throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.TenantAdminAssociationError));
			}
			SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
			if (siteSubscription != null)
			{
				SPServiceContext current2 = SPServiceContext.Current;
				EnableUserSolutionActivationChoice.Checked = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", current2);
				EnableUserSolutionRenderingChoice.Checked = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", current2);
				CustomizeExemptUsersChoice.Checked = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_ExemptUserAgents_Customize", current2);
				EnableCustomizedExemptUserAgents(CustomizeExemptUsersChoice.Checked);
				ExemptUserAgentsListBox.SelectionMode = ListSelectionMode.Multiple;
				PopulateExemptUserAgents();
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS))
				{
					string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.WarningIpfsDeprecating), new object[1] { IpfsUri });
					text = text.Replace("\n", "\\n").Replace("\r", "\\r");
					string value = string.Format(CultureInfo.CurrentCulture, "if(document.getElementById('{0}').checked==true){{ return confirm('{1}') }}", new object[2] { EnableUserSolutionActivationChoice.ClientID, text });
					EnableUserSolutionActivationChoice.Attributes.Add("onclick", value);
					string value2 = string.Format(CultureInfo.CurrentCulture, "if(document.getElementById('{0}').checked==true){{ return confirm('{1}') }}", new object[2] { EnableUserSolutionRenderingChoice.ClientID, text });
					EnableUserSolutionRenderingChoice.Attributes.Add("onclick", value2);
				}
			}
		}
		EnsureListItemToolTips();
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		if (siteSubscription == null)
		{
			return;
		}
		SPServiceContext current = SPServiceContext.Current;
		bool booleanProperty = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", current);
		bool booleanProperty2 = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", current);
		bool booleanProperty3 = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_ExemptUserAgents_Customize", current);
		bool enabled = SPAuditLog.Enabled;
		if (EnableUserSolutionActivationChoice.Checked != booleanProperty)
		{
			SiteSubscriptionUtils.SetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", siteSubscription, EnableUserSolutionActivationChoice.Checked);
			if (enabled)
			{
				SharePointAuditRecord val = new SharePointAuditRecord();
				((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)10).ToString();
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
			}
		}
		if (EnableUserSolutionRenderingChoice.Checked != booleanProperty2)
		{
			SiteSubscriptionUtils.SetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", siteSubscription, EnableUserSolutionRenderingChoice.Checked);
			if (enabled)
			{
				SharePointAuditRecord val2 = new SharePointAuditRecord();
				((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)60).ToString();
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
			}
		}
		if (CustomizeExemptUsersChoice.Checked != booleanProperty3)
		{
			SiteSubscriptionUtils.SetBooleanProperty("InfoPath_ExemptUserAgents_Customize", siteSubscription, CustomizeExemptUsersChoice.Checked);
			if (enabled)
			{
				SharePointAuditRecord val3 = new SharePointAuditRecord();
				((BaseAuditRecord)val3).Operation = ((object)(SharePointAuditOperation)22).ToString();
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val3);
			}
		}
		if (CustomizeExemptUsersChoice.Checked)
		{
			SiteSubscriptionUtils.SetExemptUserAgents(siteSubscription, ExemptUserAgentsListBox.Items);
		}
		SiteSubscriptionUtils.SetBooleanProperty("IPFSFormsTenantAdminEnabled", siteSubscription, value: true);
		SPUtility.Redirect(SPContext.Current.Site.Url, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	protected void CustomizeExemptUsersChoice_OnClick(object sender, EventArgs e)
	{
		EnableCustomizedExemptUserAgents(CustomizeExemptUsersChoice.Checked);
		if (!CustomizeExemptUsersChoice.Checked)
		{
			PopulateExemptUserAgents();
		}
	}

	private void PopulateExemptUserAgents()
	{
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		SPServiceContext current = SPServiceContext.Current;
		if (CustomizeExemptUsersChoice.Checked && siteSubscription != null)
		{
			ExemptUserAgentsListBox.DataSource = SiteSubscriptionUtils.GetExemptUserAgents(current);
		}
		else
		{
			FormsService local = FormsService.GetLocal();
			ExemptUserAgentsListBox.DataSource = local.ExemptUserAgents;
		}
		ExemptUserAgentsListBox.DataTextField = "DisplayName";
		ExemptUserAgentsListBox.DataBind();
	}

	private void EnsureListItemToolTips()
	{
		foreach (ListItem item in ExemptUserAgentsListBox.Items)
		{
			item.Attributes.Add("Title", item.Value);
		}
	}

	protected void AddExemptUserAgentButton_OnClick(object sender, EventArgs e)
	{
		if (((Page)this).IsValid)
		{
			string text = NewExemptUserAgentTextBox.Text.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				ExemptUserAgentsListBox.Items.Add(text);
				NewExemptUserAgentTextBox.Text = string.Empty;
				EnsureListItemToolTips();
			}
		}
	}

	protected void NewExemptUserValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument));
		}
		args.IsValid = true;
		string value = NewExemptUserAgentTextBox.Text.Trim();
		if (string.IsNullOrEmpty(value))
		{
			args.IsValid = false;
			return;
		}
		foreach (ListItem item in ExemptUserAgentsListBox.Items)
		{
			if (item.Text.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				args.IsValid = false;
				break;
			}
		}
	}

	protected void RemoveExemptUserAgentButton_OnClick(object sender, EventArgs e)
	{
		while (ExemptUserAgentsListBox.SelectedItem != null)
		{
			ExemptUserAgentsListBox.Items.Remove(ExemptUserAgentsListBox.SelectedItem);
		}
	}

	private void EnableCustomizedExemptUserAgents(bool enable)
	{
		NewExemptUserAgentTextBox.Enabled = enable;
		AddExemptUserAgentButton.Enabled = enable;
		ExemptUserAgentsListBox.Enabled = enable;
		RemoveExemptUserAgentButton.Enabled = enable;
	}
}
