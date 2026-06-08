using System;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.TranslationServices;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class TranslationServiceApplicationBackupAttribute : ConversionServiceApplicationBackupAttribute
{
	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (!base.OnPostRestore(sender, args))
		{
			return false;
		}
		TranslationServiceApplication translationServiceApplication = (TranslationServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		if ((SPPersistedObject)(object)TranslationServiceProxy.FindProxy(((SPPersistedObject)translationServiceApplication).Farm, ((SPPersistedObject)translationServiceApplication).Name) != (SPPersistedObject)null)
		{
			Log.TraceTag(1061578u, Log.Category.BackupRestore, Log.Level.Info, "{0:T}: Proxy of same name already exists; new proxy will not be created", translationServiceApplication);
			return true;
		}
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)translationServiceApplication).Farm.ServiceProxies).GetValue<TranslationServiceProxy>();
		Log.TraceTag(1061579u, Log.Category.BackupRestore, Log.Level.Info, "{0:T}: Creating the {1}", translationServiceApplication, "Proxy");
		TranslationServiceApplicationProxy translationServiceApplicationProxy = ConversionServiceApplicationProxy.Create(((SPPersistedObject)translationServiceApplication).Name, value, ((SPIisWebServiceApplication)translationServiceApplication).Uri);
		translationServiceApplicationProxy.SetPartitionOptions(SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)translationServiceApplication));
		Log.TraceTag(1061580u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Updating the {1:T} in config db", translationServiceApplication, translationServiceApplicationProxy);
		((SPPersistedObject)translationServiceApplicationProxy).Update(true);
		Log.TraceTag(1061581u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Provisioning {1:T}", translationServiceApplication, translationServiceApplicationProxy);
		((SPPersistedObject)translationServiceApplicationProxy).Provision();
		return true;
	}
}
