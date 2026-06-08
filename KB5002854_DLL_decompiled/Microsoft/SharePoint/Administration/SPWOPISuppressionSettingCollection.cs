using System.Security.Permissions;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPWOPISuppressionSettingCollection : SPPersistedChildCollection<SPWOPISuppressionSetting>
{
	internal SPWOPISuppressionSettingCollection(SPFileUrlRedirectManager manager)
		: base((SPPersistedObject)manager)
	{
	}

	internal static bool AddWOPISupressionSetting(string extOrProgId, string wopiAction)
	{
		if (SPFileUrlRedirectManager.Local == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(extOrProgId))
		{
			ULS.SendTraceTag(3549203u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type is empty. [Action: {0}]", wopiAction);
			return false;
		}
		if (!WopiOM.ActionMap.ContainsKey(wopiAction))
		{
			ULS.SendTraceTag(1876960u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI action {0} is invalid.", wopiAction);
			return false;
		}
		string wOPISuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(extOrProgId, wopiAction);
		if (wOPISuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
		{
			ULS.SendTraceTag(3549204u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type '{0}' is too long. [Action: {1}]", extOrProgId, wopiAction);
			return false;
		}
		if (SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wOPISuppressionSettingKey] == null)
		{
			SPWOPISuppressionSetting sPWOPISuppressionSetting = new SPWOPISuppressionSetting(extOrProgId, wopiAction, SPFileUrlRedirectManager.Local);
			sPWOPISuppressionSetting.Update();
		}
		return true;
	}

	internal static bool RemoveWOPISuppressionSetting(string extOrProgId, string wopiAction)
	{
		if (SPFileUrlRedirectManager.Local == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(extOrProgId))
		{
			ULS.SendTraceTag(3549205u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type is empty. [Action: {0}]", wopiAction);
			return false;
		}
		string wOPISuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(extOrProgId, wopiAction);
		if (wOPISuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
		{
			ULS.SendTraceTag(3549206u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type '{0}' is too long. [Action: {1}]", extOrProgId, wopiAction);
			return false;
		}
		if (SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wOPISuppressionSettingKey] == null)
		{
			return false;
		}
		SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wOPISuppressionSettingKey].Delete();
		return true;
	}

	internal static SPWOPISuppressionSetting GetWOPISuppressionSetting(string docType, string wopiAction)
	{
		if (SPFileUrlRedirectManager.Local == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(docType))
		{
			return null;
		}
		string wOPISuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(docType, wopiAction);
		if (wOPISuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
		{
			ULS.SendTraceTag(3549207u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Doc type '{0}' is too long. [Action: {1}]", docType, wopiAction);
			return null;
		}
		return SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wOPISuppressionSettingKey];
	}
}
