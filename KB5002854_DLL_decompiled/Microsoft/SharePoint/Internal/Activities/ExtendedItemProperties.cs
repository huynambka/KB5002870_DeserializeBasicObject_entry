namespace Microsoft.SharePoint.Internal.Activities;

public struct ExtendedItemProperties
{
	internal string Title;

	internal SPContentTypeId ContentTypeId;

	internal string FileType;

	internal SPFileSystemObjectType FileSystemObjectType;

	internal SPResourcePath Path;

	internal string PermMask;

	internal DraftVisibilityType DraftVersionVisibility;
}
