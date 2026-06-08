using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class NoOpCellStorageAdapter : ICellStorageAdapter
{
	public bool SupportsCellStorage()
	{
		throw new NotImplementedException();
	}

	public bool HostServicesAllowed()
	{
		throw new NotImplementedException();
	}

	public bool FolderHasContents(BaseDocument folder)
	{
		throw new NotImplementedException();
	}

	public List<FolderItem> EnumerateFolderContents(BaseDocument folder)
	{
		throw new NotImplementedException();
	}

	public List<FolderItem> EnumerateFolderContents(BaseDocument folder, string targetPath)
	{
		throw new NotImplementedException();
	}
}
