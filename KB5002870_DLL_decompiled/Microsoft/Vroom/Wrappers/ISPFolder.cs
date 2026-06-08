using Microsoft.SharePoint;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPFolder : ISPFileOrFolder, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	ISPFileCollection Files { get; }

	ISPListItem Item { get; }

	int ItemCount { get; }

	ISPList ParentList { get; set; }

	string ServerRelativeUrl { get; }

	SPStorageMetrics StorageMetrics { get; }

	ISPFolderCollection SubFolders { get; }

	string Url { get; }

	ISPResourcePath WebRelativePath { get; }

	bool CheckPermissions(SPBasePermissions mask);

	string GetUniqueFileName(string name);

	void UpdateFolder(SPFolderUpdateInformation parameters = null);
}
