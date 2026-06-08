using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Add", "SPSecureStoreSystemAccount", SupportsShouldProcess = true)]
[SPCmdlet(RequireLocalFarmExist = true, RequireUserFarmAdmin = true)]
internal sealed class SPAddSPSecureStoreSystemAccount : SPSetCmdletBase<SPSecureStoreSystemAccount>
{
	private string accountName;

	protected override string ConfirmationMessage => AccountName;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	[ValidateNotNullOrEmpty]
	public string AccountName
	{
		get
		{
			return accountName;
		}
		set
		{
			accountName = value;
		}
	}

	protected override void UpdateDataObject()
	{
		HashSet<string> hashSet = new HashSet<string>(SPSecureStoreSystemAccount.ReadAccountList(), StringComparer.OrdinalIgnoreCase);
		if (!hashSet.Contains(AccountName))
		{
			hashSet.Add(AccountName);
			SPSecureStoreSystemAccount.SaveAccountList(hashSet.ToList());
		}
	}
}
