using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Remove", "SPSecureStoreSystemAccount", SupportsShouldProcess = true)]
[SPCmdlet(RequireLocalFarmExist = true, RequireUserFarmAdmin = true)]
internal sealed class SPRemoveSecureStoreSystemAccount : SPRemoveCmdletBase<SPSecureStoreSystemAccount>
{
	private List<string> accountList = new List<string>();

	private SPSecureStoreSystemAccountPipeBind m_Identity;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPSecureStoreSystemAccountPipeBind Identity
	{
		get
		{
			return m_Identity;
		}
		set
		{
			m_Identity = value;
		}
	}

	protected override string ConfirmationMessage => ((SPCmdletPipeBind<SPSecureStoreSystemAccount>)Identity).Read().AccountName;

	protected override void InternalValidate()
	{
		accountList.AddRange(SPSecureStoreSystemAccount.ReadAccountList());
		if (!accountList.Contains(((SPCmdletPipeBind<SPSecureStoreSystemAccount>)Identity).Read().AccountName, StringComparer.OrdinalIgnoreCase))
		{
			throw new ArgumentException(string.Format(Resources.ResourceManager.GetString("Sss_SystemAccountNotFound"), ((SPCmdletPipeBind<SPSecureStoreSystemAccount>)Identity).Read().AccountName));
		}
	}

	protected override void DeleteDataObject()
	{
		accountList.RemoveAll((string account) => string.Compare(((SPCmdletPipeBind<SPSecureStoreSystemAccount>)Identity).Read().AccountName, account, StringComparison.OrdinalIgnoreCase) == 0);
		SPSecureStoreSystemAccount.SaveAccountList(accountList);
	}
}
