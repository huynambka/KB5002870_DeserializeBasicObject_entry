using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

public sealed class SPSecureStoreSystemAccount
{
	private string m_AccountName;

	public string AccountName
	{
		get
		{
			return m_AccountName;
		}
		set
		{
			m_AccountName = value;
		}
	}

	internal static IList<string> ReadAccountList()
	{
		SPFarm local = SPFarm.Local;
		object obj = ((SPPersistedObject)local).Properties["SystemAccountName"];
		List<string> list = new List<string>();
		if (obj != null)
		{
			list.AddRange(obj.ToString().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries));
		}
		return list;
	}

	internal static void SaveAccountList(IList<string> accountList)
	{
		SPFarm local = SPFarm.Local;
		string text = string.Empty;
		if (accountList.Count > 0)
		{
			text = string.Join(";", accountList);
		}
		if (!string.Equals((string)((SPPersistedObject)local).Properties["SystemAccountName"], text, StringComparison.OrdinalIgnoreCase))
		{
			((SPPersistedObject)local).Properties["SystemAccountName"] = text;
			((SPPersistedObject)local).Update();
		}
	}

	public SPSecureStoreSystemAccount(string accountName)
	{
		m_AccountName = accountName;
	}
}
