using System;
using System.Security.Permissions;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A85 RID: 2693
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPWOPISuppressionSettingCollection : SPPersistedChildCollection<SPWOPISuppressionSetting>
	{
		// Token: 0x060072EF RID: 29423 RVA: 0x0034E818 File Offset: 0x0034CA18
		internal SPWOPISuppressionSettingCollection(SPFileUrlRedirectManager manager)
			: base(manager)
		{
		}

		// Token: 0x060072F0 RID: 29424 RVA: 0x0034E824 File Offset: 0x0034CA24
		internal static bool AddWOPISupressionSetting(string extOrProgId, string wopiAction)
		{
			if (SPFileUrlRedirectManager.Local == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(extOrProgId))
			{
				ULS.SendTraceTag(3549203U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type is empty. [Action: {0}]", new object[] { wopiAction });
				return false;
			}
			if (!WopiOM.ActionMap.ContainsKey(wopiAction))
			{
				ULS.SendTraceTag(1876960U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI action {0} is invalid.", new object[] { wopiAction });
				return false;
			}
			string wopisuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(extOrProgId, wopiAction);
			if (wopisuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				ULS.SendTraceTag(3549204U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type '{0}' is too long. [Action: {1}]", new object[] { extOrProgId, wopiAction });
				return false;
			}
			if (SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wopisuppressionSettingKey] == null)
			{
				SPWOPISuppressionSetting spwopisuppressionSetting = new SPWOPISuppressionSetting(extOrProgId, wopiAction, SPFileUrlRedirectManager.Local);
				spwopisuppressionSetting.Update();
			}
			return true;
		}

		// Token: 0x060072F1 RID: 29425 RVA: 0x0034E90C File Offset: 0x0034CB0C
		internal static bool RemoveWOPISuppressionSetting(string extOrProgId, string wopiAction)
		{
			if (SPFileUrlRedirectManager.Local == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(extOrProgId))
			{
				ULS.SendTraceTag(3549205U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type is empty. [Action: {0}]", new object[] { wopiAction });
				return false;
			}
			string wopisuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(extOrProgId, wopiAction);
			if (wopisuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				ULS.SendTraceTag(3549206U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Doc type '{0}' is too long. [Action: {1}]", new object[] { extOrProgId, wopiAction });
				return false;
			}
			if (SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wopisuppressionSettingKey] == null)
			{
				return false;
			}
			SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wopisuppressionSettingKey].Delete();
			return true;
		}

		// Token: 0x060072F2 RID: 29426 RVA: 0x0034E9C4 File Offset: 0x0034CBC4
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
			string wopisuppressionSettingKey = SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(docType, wopiAction);
			if (wopisuppressionSettingKey.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				ULS.SendTraceTag(3549207U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Doc type '{0}' is too long. [Action: {1}]", new object[] { docType, wopiAction });
				return null;
			}
			return SPFileUrlRedirectManager.Local.WOPISuppressionSettings[wopisuppressionSettingKey];
		}
	}
}
