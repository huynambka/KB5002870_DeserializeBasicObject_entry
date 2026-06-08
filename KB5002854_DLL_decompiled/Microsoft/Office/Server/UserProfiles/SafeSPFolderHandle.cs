using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class SafeSPFolderHandle : IDisposable
{
	internal SPFolder Folder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SafeSPFolderHandle(SPFolder folder)
	{
	}

	public void Dispose()
	{
	}
}
