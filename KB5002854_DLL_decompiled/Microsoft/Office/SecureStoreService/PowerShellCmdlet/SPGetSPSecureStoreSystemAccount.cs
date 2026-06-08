using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Get", "SPSecureStoreSystemAccount", SupportsShouldProcess = false)]
[SPCmdlet(RequireLocalFarmExist = true, RequireUserFarmAdmin = true)]
internal sealed class SPGetSPSecureStoreSystemAccount : SPGetCmdletBase<SPSecureStoreSystemAccount>
{
	protected override IEnumerable<SPSecureStoreSystemAccount> RetrieveDataObjects()
	{
		SPSecureStoreSystemAccount[] array = null;
		IList<string> list = SPSecureStoreSystemAccount.ReadAccountList();
		if (list.Count > 0)
		{
			array = new SPSecureStoreSystemAccount[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = new SPSecureStoreSystemAccount(list[i]);
			}
		}
		return array;
	}
}
