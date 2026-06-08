using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Access.Services.MossHost;

internal sealed class AccessServicesWebServiceApplicationProxyBackupAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, info);
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)((IisWebServiceApplicationProxyBackupBehaviorAttribute)this).ServiceApplicationProxy;
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Connecting proxy ({0}) with the application.", new object[1] { ((SPPersistedObject)accessServicesWebServiceApplicationProxy).Name }));
		AccessServicesWebServiceApplication applicationByName = AccessServicesWebServiceApplication.GetApplicationByName(((SPPersistedObject)accessServicesWebServiceApplicationProxy).Name);
		if ((SPPersistedObject)(object)applicationByName == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication, ((SPPersistedObject)accessServicesWebServiceApplicationProxy).Name));
		}
		accessServicesWebServiceApplicationProxy.Application = applicationByName;
		((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update(true);
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Successfully connected proxy ({0}) with the application.", new object[1] { ((SPPersistedObject)accessServicesWebServiceApplicationProxy).Name }));
		return true;
	}
}
