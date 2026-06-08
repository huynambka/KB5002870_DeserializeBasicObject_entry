using System;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.ConversionServices.Service;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public abstract class ConversionServiceApplicationProxyBackupAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	internal ConversionServiceApplicationProxyBackupAttribute()
	{
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		ConversionServiceApplicationProxy conversionServiceApplicationProxy = ((IisWebServiceApplicationProxyBackupBehaviorAttribute)this).ServiceApplicationProxy as ConversionServiceApplicationProxy;
		if ((SPPersistedObject)(object)conversionServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.ServiceAppProxyNotFound));
		}
		conversionServiceApplicationProxy.ResetLoadBalancer();
		return ((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, args);
	}
}
