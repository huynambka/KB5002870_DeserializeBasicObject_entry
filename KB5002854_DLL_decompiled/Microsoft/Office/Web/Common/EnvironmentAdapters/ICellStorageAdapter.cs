using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface ICellStorageAdapter
{
	bool SupportsCellStorage();

	bool HostServicesAllowed();

	bool FolderHasContents(BaseDocument folder);

	List<FolderItem> EnumerateFolderContents(BaseDocument folder);

	List<FolderItem> EnumerateFolderContents(BaseDocument folder, string targetPath);
}
