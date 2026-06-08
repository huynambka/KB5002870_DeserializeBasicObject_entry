using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Administration;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class VisioGraphicsServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		ULS.SendTraceTag(2429468u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplicationProxyBackupBehaviorAttribute.OnPostRestore starting.");
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = ((IisWebServiceApplicationProxyBackupBehaviorAttribute)this).ServiceApplicationProxy as VisioGraphicsServiceApplicationProxy;
		if ((SPPersistedObject)(object)visioGraphicsServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("VisioGraphicsServiceApplicationProxyBackupBehaviorAttribute.OnPostRestore: VisioGraphicsServiceApplicationProxy object reference is null.");
		}
		bool result;
		try
		{
			visioGraphicsServiceApplicationProxy.ResetLoadBalancer();
			result = ((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, args);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2429469u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplicationProxyBackupBehaviorAttribute.OnPostRestore failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2429470u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplicationProxyBackupBehaviorAttribute.OnPostRestore complete.");
		return result;
	}
}
