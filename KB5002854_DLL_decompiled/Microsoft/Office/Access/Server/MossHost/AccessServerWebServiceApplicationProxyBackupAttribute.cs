using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Access.Server.MossHost;

internal sealed class AccessServerWebServiceApplicationProxyBackupAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, info);
		AccessServerWebServiceApplicationProxy accessServerWebServiceApplicationProxy = (AccessServerWebServiceApplicationProxy)(object)((IisWebServiceApplicationProxyBackupBehaviorAttribute)this).ServiceApplicationProxy;
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Connecting proxy ({0}) with the application.", new object[1] { ((SPPersistedObject)accessServerWebServiceApplicationProxy).Name }));
		AccessServerWebServiceApplication applicationByName = AccessServerWebServiceApplication.GetApplicationByName(((SPPersistedObject)accessServerWebServiceApplicationProxy).Name);
		if ((SPPersistedObject)(object)applicationByName == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication, false, StringManager.EncodingType.NoEncoding, ((SPPersistedObject)accessServerWebServiceApplicationProxy).Name));
		}
		accessServerWebServiceApplicationProxy.Application = applicationByName;
		((SPPersistedObject)accessServerWebServiceApplicationProxy).Update(true);
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Successfully connected proxy ({0}) with the application.", new object[1] { ((SPPersistedObject)accessServerWebServiceApplicationProxy).Name }));
		return true;
	}
}
