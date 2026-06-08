using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint;

internal sealed class SubscriptionSettingsServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
{
	public override bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.Initializing)
		{
			SPBackupRestoreParameter parameterObject = args.GetParameterObject("SPName");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = null;
			}
		}
		return base.OnPreRestore(sender, args);
	}
}
