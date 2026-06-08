using System;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

[ServiceImplementation(typeof(IMoveCopyHelper), Name = "SynchronousMoveCopyHelper")]
internal class SynchronousMoveCopyHelper : IMoveCopyHelper
{
	internal const string SelmaKey = "SynchronousMoveCopyHelper";

	public void Cancel(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		throw new InvalidOperationException("Cannot cancel a synchronous move/copy");
	}

	public MoveCopyJobId Copy(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)sourceItem, "sourceItem");
		ObjectExtensions.ThrowIfArgumentNull((object)targetDriveKey, "targetDriveKey");
		ObjectExtensions.ThrowIfArgumentNull((object)targetPath, "targetPath");
		if (sourceItem.IsFolder)
		{
			SPMoveCopyUtil.CopyFolder(SPResourcePath.FromUri(new Uri(sourceItem.WebDavUrl)), SPWrapperBase<SPResourcePath>.Unwrap(targetPath), (SPMoveCopyOptions)null);
		}
		else
		{
			SPMoveCopyUtil.CopyFile(SPResourcePath.FromUri(new Uri(sourceItem.WebDavUrl)), SPWrapperBase<SPResourcePath>.Unwrap(targetPath), overwrite, (SPMoveCopyOptions)null);
		}
		return null;
	}

	public MoveCopyJobProgress GetProgress(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		throw new InvalidOperationException("Progress should not be queried for synchronous move/copy");
	}

	public MoveCopyJobId Move(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)sourceItem, "sourceItem");
		ObjectExtensions.ThrowIfArgumentNull((object)targetDriveKey, "targetDriveKey");
		ObjectExtensions.ThrowIfArgumentNull((object)targetPath, "targetPath");
		if (sourceItem.IsFolder)
		{
			SPMoveCopyUtil.MoveFolder(SPResourcePath.FromUri(new Uri(sourceItem.WebDavUrl)), SPWrapperBase<SPResourcePath>.Unwrap(targetPath), (SPMoveCopyOptions)null);
		}
		else
		{
			SPMoveCopyUtil.MoveFile(SPResourcePath.FromUri(new Uri(sourceItem.WebDavUrl)), SPWrapperBase<SPResourcePath>.Unwrap(targetPath), overwrite, (SPMoveCopyOptions)null);
		}
		return null;
	}
}
