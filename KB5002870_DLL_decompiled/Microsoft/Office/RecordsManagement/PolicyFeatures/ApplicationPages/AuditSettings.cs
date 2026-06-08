using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AuditSettings : CustomSettingsControl
{
	protected Label LabelAuditView;

	protected CheckBox CheckBoxAuditView;

	protected CheckBox CheckBoxAuditUpdate;

	protected CheckBox CheckBoxAuditCheckInOut;

	protected CheckBox CheckBoxAuditMoveCopy;

	protected CheckBox CheckBoxAuditDeleteRestore;

	private SPList list;

	private SPContentType ct;

	private PolicyAudit.Configuration configSaved;

	public override string CustomData
	{
		get
		{
			return PolicyAudit.PolicyFromConfiguration(GetCurrentConfiguration());
		}
		set
		{
			configSaved = PolicyAudit.ConfigurationFromPolicy(value);
			SetToConfiguration(configSaved);
		}
	}

	public override SPList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public override SPContentType ContentType
	{
		get
		{
			return ct;
		}
		set
		{
			ct = value;
		}
	}

	public event EventHandler DataChanged;

	public static string GetWarnings(HttpContext context, bool fSiteSettings)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		if (contextWeb == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (contextWeb.Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous)
		{
			stringBuilder.Append("<P>");
			stringBuilder.Append(SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_AnonWarning)));
			stringBuilder.Append("</P>");
		}
		if (!fSiteSettings && (int)contextWeb.Site.Audit.AuditFlags != 0)
		{
			stringBuilder.Append("<P>");
			stringBuilder.Append(SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.AuditShared_GlobalAuditFlagsWarning)));
			stringBuilder.Append("</P>");
		}
		if (!fSiteSettings && contextWeb.Site.TrimAuditLog)
		{
			stringBuilder.Append("<P>");
			stringBuilder.Append(SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.AuditShared_GlobalAuditTrimmingWarning)));
			stringBuilder.Append("</P>");
		}
		if (!fSiteSettings && !contextWeb.CurrentUser.IsSiteAdmin)
		{
			stringBuilder.Append("<P>");
			stringBuilder.Append(SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.AuditShared_NonAdminWarning)));
			stringBuilder.Append("</P>");
		}
		return stringBuilder.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Utility.GetSPGlobalIsSPO() && !IsViewAuditFlight())
		{
			CheckBoxAuditView.Enabled = false;
			CheckBoxAuditView.Visible = false;
			LabelAuditView.Enabled = false;
			LabelAuditView.Visible = false;
		}
		if (!base.IsPostBack)
		{
			SetToConfiguration(configSaved);
		}
	}

	private PolicyAudit.Configuration GetCurrentConfiguration()
	{
		PolicyAudit.Configuration configuration = new PolicyAudit.Configuration();
		if (CheckBoxAuditView.Checked)
		{
			configuration.afView = true;
		}
		if (CheckBoxAuditUpdate.Checked)
		{
			configuration.afUpdate = true;
		}
		if (CheckBoxAuditCheckInOut.Checked)
		{
			configuration.afCheckInOut = true;
		}
		if (CheckBoxAuditMoveCopy.Checked)
		{
			configuration.afMoveCopy = true;
		}
		if (CheckBoxAuditDeleteRestore.Checked)
		{
			configuration.afDeleteRestore = true;
		}
		return configuration;
	}

	private void SetToConfiguration(PolicyAudit.Configuration config)
	{
		if (config != null)
		{
			CheckBoxAuditView.Checked = config.afView;
			CheckBoxAuditUpdate.Checked = config.afUpdate;
			CheckBoxAuditCheckInOut.Checked = config.afCheckInOut;
			CheckBoxAuditMoveCopy.Checked = config.afMoveCopy;
			CheckBoxAuditDeleteRestore.Checked = config.afDeleteRestore;
		}
	}

	public override bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		if (string.IsNullOrEmpty(postDataKey))
		{
			throw new ArgumentNullException("postDataKey");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		string customData = CustomData;
		string text = values[postDataKey];
		if (customData != text)
		{
			CustomData = text;
			return true;
		}
		return false;
	}

	public override void RaisePostDataChangedEvent()
	{
		OnDataChanged(EventArgs.Empty);
	}

	protected virtual void OnDataChanged(EventArgs e)
	{
		if (this.DataChanged != null)
		{
			this.DataChanged(this, e);
		}
	}

	private static bool IsViewAuditFlight()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPViewAudit);
	}
}
