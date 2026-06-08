using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

public sealed class SPSecureStoreSystemAccountPipeBind : SPCmdletPipeBind<SPSecureStoreSystemAccount>
{
	private string m_AccountName;

	public SPSecureStoreSystemAccountPipeBind(SPSecureStoreSystemAccount systemAccount)
		: base(systemAccount)
	{
	}

	public SPSecureStoreSystemAccountPipeBind(string inputString)
	{
		if (!string.IsNullOrEmpty(inputString))
		{
			m_AccountName = inputString;
		}
	}

	protected override void Discover(SPSecureStoreSystemAccount instance)
	{
		m_AccountName = instance.AccountName;
	}

	public override SPSecureStoreSystemAccount Read()
	{
		return new SPSecureStoreSystemAccount(m_AccountName);
	}
}
