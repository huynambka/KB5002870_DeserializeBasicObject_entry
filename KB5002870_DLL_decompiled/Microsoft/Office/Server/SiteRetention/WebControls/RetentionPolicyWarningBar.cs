using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

[ToolboxData("<{0}:RetentionPolicyWarningBar runat=server></{0}:RetentionPolicyWarningBar>")]
public class RetentionPolicyWarningBar : WebControl, INamingContainer
{
	protected override void OnLoad(EventArgs e)
	{
		using SPPolicyStoreProxy sPPolicyStoreProxy = SPComplianceUtility.GetContextPolicyProxy();
		if (sPPolicyStoreProxy == null)
		{
			SetText(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsNoUrl;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
		else if (RetentionPolicyApplied(sPPolicyStoreProxy))
		{
			SetText(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyWarningBar;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
	}

	private static bool RetentionPolicyApplied(SPPolicyStoreProxy policyStore)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPSite val = new SPSite(SPContext.Current.Site.ID);
		try
		{
			using SPSiteComplianceItemContainer sPSiteComplianceItemContainer = new SPSiteComplianceItemContainer(val);
			if (policyStore.GetAssociationForContainerOrTemplate(sPSiteComplianceItemContainer) == null)
			{
				return false;
			}
			SPWeb val2 = val.OpenWeb(SPContext.Current.Web.ID);
			try
			{
				using SPWebComplianceItemContainer webContainer = new SPWebComplianceItemContainer(sPSiteComplianceItemContainer, val2);
				return !HasExemptBinding(policyStore, webContainer);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool HasExemptBinding(SPPolicyStoreProxy policyStore, SPWebComplianceItemContainer webContainer)
	{
		return policyStore.GetEffectiveRetentionBinding(webContainer)?.IsExempt ?? false;
	}

	private void SetText(string text)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(text))
		{
			SPPageStatusSetter val = new SPPageStatusSetter();
			val.AddStatus("", text, (SPPageStatusColor)2);
			Controls.Add((Control)(object)val);
		}
	}
}
