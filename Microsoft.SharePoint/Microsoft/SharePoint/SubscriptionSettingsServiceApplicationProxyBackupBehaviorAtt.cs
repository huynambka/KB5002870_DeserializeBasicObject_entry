using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F20 RID: 7968
	internal sealed class SubscriptionSettingsServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceApplicationProxyBackupBehaviorAttribute
	{
		// Token: 0x06013C09 RID: 80905 RVA: 0x007A99C4 File Offset: 0x007A7BC4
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
}
