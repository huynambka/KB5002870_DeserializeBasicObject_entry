using System;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAntiVirusScanningJobAuditScope
{
	internal static void ApplyAuditScopes(SPFileSlim doc, Action antiVirusScanCode)
	{
		if (doc == null)
		{
			throw new ArgumentNullException("doc");
		}
		if (antiVirusScanCode == null)
		{
			throw new ArgumentNullException("antiVirusScanCode");
		}
		if (SPKillSwitch.IsActivated(new Guid("67984459-10c0-4da9-ac5b-10d65c7d6033"), "7/28/2017", "auditAVFileScanningKillSwitch"))
		{
			antiVirusScanCode();
			return;
		}
		using (SPAuditLog.AuditOverwriteUserScope.CreateAuditOverwriteUserScope("SHAREPOINT\\system", "S-1-0-0", UserType.System, string.Empty))
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(SPAuditSuppressionFlags.SkipFileAccessedAudit))
			{
				antiVirusScanCode();
			}
		}
	}
}
