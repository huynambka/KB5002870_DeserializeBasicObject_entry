using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.PowerPoint.Administration;

internal sealed class PowerPointConversionServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		PowerPointConversionServiceApplicationProxy obj = ((IisWebServiceApplicationProxyBackupBehaviorAttribute)this).ServiceApplicationProxy as PowerPointConversionServiceApplicationProxy;
		if ((SPPersistedObject)(object)obj == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Invalid object while trying to restore the PowerPointConversionServiceApplicationProxy");
		}
		obj.ResetLoadBalancer();
		return ((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, args);
	}
}
