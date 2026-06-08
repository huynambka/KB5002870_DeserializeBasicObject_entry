using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions;

internal class LobiServerUtils
{
	internal static bool IsFeatureEnabled(SPWeb web, Guid featureGuid)
	{
		SPFeature val = web.Features[featureGuid];
		if (val == null)
		{
			return false;
		}
		return true;
	}

	internal static void CheckTimeBomb()
	{
		if (Licensing.HasExpired)
		{
			throw new ProductExpiredException(Resources.ResourceManager.GetString("TrialExpired"));
		}
	}

	internal static bool CheckMossInstallation()
	{
		return SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium);
	}

	public static bool IsMultiTargetAppTypeDisabledInSSS()
	{
		string key = "DisableMultiTargetAppTypeInSSS";
		bool? flag = ((SPPersistedObject)SPFarm.Local).Properties[key] as bool?;
		if (!flag.HasValue)
		{
			flag = false;
		}
		return flag.Value;
	}

	public static bool IsCustomPageForCredDisabledInSSS()
	{
		bool? flag = ((SPPersistedObject)SPFarm.Local).Properties["DisableCustomPageForCredInputInSSS"] as bool?;
		if (!flag.HasValue)
		{
			flag = false;
		}
		return flag.Value;
	}

	public static void RegisterPageDefaultControl(Page page, Type type, string defaultControlName)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered(page, "SubmitScript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(page, type, "SubmitScript", "\r\n                function RegisterEventTarget(controlName)\r\n                {\r\n                    var eventTarget = document.forms[0].__EVENTTARGET;\r\n                    if ((eventTarget != null) &&((eventTarget.value == null)||(eventTarget.value == '')))\r\n                    {\r\n                        document.forms[0].__EVENTTARGET.value=controlName;\r\n                    }\r\n                }\r\n            ");
		}
		if (!string.IsNullOrEmpty(defaultControlName) && !SPPageContentManager.IsOnSubmitStatementRegistered(page, "SubmitScriptCall"))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "RegisterEventTarget('{0}');", new object[1] { defaultControlName });
			SPPageContentManager.RegisterOnSubmitStatement(page, type, "SubmitScriptCall", text);
		}
	}
}
