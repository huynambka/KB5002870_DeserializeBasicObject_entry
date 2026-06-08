using System;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

[ServiceImplementation(typeof(IMoveCopyHelper))]
internal class MoveCopyHelper : IMoveCopyHelper
{
	private readonly IFeatureHelper featureHelper;

	private readonly ISelma selma;

	public MoveCopyHelper(ISelma selma, IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.featureHelper = featureHelper;
		this.selma = selma;
	}

	public void Cancel(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		throw new NotImplementedException();
	}

	public MoveCopyJobId Copy(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		return GetMoveCopyHelperForOperation(sourceItem, targetDriveKey, targetPath, isCopy: true, overwrite).Copy(sourceItem, targetDriveKey, targetPath, overwrite);
	}

	public MoveCopyJobProgress GetProgress(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		throw new NotImplementedException();
	}

	public MoveCopyJobId Move(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		return GetMoveCopyHelperForOperation(sourceItem, targetDriveKey, targetPath, isCopy: false, overwrite).Move(sourceItem, targetDriveKey, targetPath, overwrite);
	}

	private IMoveCopyHelper GetMoveCopyHelperForOperation(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool isCopy, bool overwrite)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)sourceItem, "sourceItem");
		ObjectExtensions.ThrowIfArgumentNull((object)targetDriveKey, "targetDriveKey");
		ObjectExtensions.ThrowIfArgumentNull((object)targetPath, "targetPath");
		string text = null;
		if (featureHelper.IsEnabled(ExpFeatureId.FileServiceV2UsePrimeForCopyMove))
		{
			bool flag = !overwrite && targetPath.DecodedUrl.EndsWith("/" + sourceItem.Name);
			ISPWeb web = sourceItem.ParentList.Web;
			ISPSite site = web.Site;
			if (!(site.Id != targetDriveKey.SiteKey.SiteId) && !(web.Id != targetDriveKey.SiteKey.WebId))
			{
				text = ((!isCopy) ? "SynchronousMoveCopyHelper" : ((!flag) ? "SynchronousMoveCopyHelper" : "AsynchronousMoveCopyHelper"));
			}
			else if (isCopy)
			{
				if (flag)
				{
					text = "AsynchronousMoveCopyHelper";
				}
				else if (sourceItem.Size < 52428800)
				{
					text = "SynchronousMoveCopyHelper";
				}
			}
			else if (flag)
			{
				text = "AsynchronousMoveCopyHelper";
			}
			if (text == null)
			{
				throw new InvalidOperationException();
			}
		}
		else
		{
			text = "SynchronousMoveCopyHelper";
		}
		return selma.Get<IMoveCopyHelper>(text);
	}
}
