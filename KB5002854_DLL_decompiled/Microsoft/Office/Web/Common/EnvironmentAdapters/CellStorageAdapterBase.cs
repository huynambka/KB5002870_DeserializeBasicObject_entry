using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CellStorageAdapterBase : ICellStorageAdapter
{
	public virtual bool SupportsCellStorage()
	{
		throw new NotImplementedException();
	}

	public virtual bool HostServicesAllowed()
	{
		throw new NotImplementedException();
	}

	public virtual bool FolderHasContents(BaseDocument folder)
	{
		throw new NotImplementedException();
	}

	public virtual List<FolderItem> EnumerateFolderContents(BaseDocument folder)
	{
		throw new NotImplementedException();
	}

	public virtual List<FolderItem> EnumerateFolderContents(BaseDocument folder, string targetPath)
	{
		throw new NotImplementedException();
	}
}
