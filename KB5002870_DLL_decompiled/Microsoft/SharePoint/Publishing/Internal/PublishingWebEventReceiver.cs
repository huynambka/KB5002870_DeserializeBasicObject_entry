using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingWebEventReceiver : SPItemEventReceiver
{
	public override void ItemFileMoving(SPItemEventProperties properties)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(913275494u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWebEventReceiver:ItemFileMoving: item {0}", properties.BeforeUrl);
		SPWeb val = properties.OpenWeb();
		try
		{
			SPListItem listItem = properties.ListItem;
			SPList val2 = ((listItem != null) ? listItem.ParentList : null);
			if (val2 != null && val2 is SPDocumentLibrary && listItem != null && (int)listItem.FileSystemObjectType == 0)
			{
				SPFile file = val.GetFile(properties.BeforeUrl);
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
				if (publishingWeb.DefaultPage != null && publishingWeb.DefaultPage.UniqueId == file.UniqueId)
				{
					publishingWeb.DefaultPageUrl = properties.AfterUrl;
					publishingWeb.Update();
					ULS.SendTraceTag(913275495u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWebEventReceiver:ItemFileMoving: auto-updated welcome page from '{0}' to new name '{1}'", properties.BeforeUrl, properties.AfterUrl);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(913275496u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWebEventReceiver:ItemDeleting: item {0}", properties.BeforeUrl);
		AbortDeleteOfDefaultPage(properties);
	}

	private static void AbortDeleteOfDefaultPage(SPItemEventProperties properties)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (SPImportContext.Current != null && SPImportContext.Current.IsRunning)
		{
			return;
		}
		SPWeb val = properties.OpenWeb();
		try
		{
			SPListItem listItem = properties.ListItem;
			SPList val2 = ((listItem != null) ? listItem.ParentList : null);
			if (val2 == null || !(val2 is SPDocumentLibrary) || listItem == null)
			{
				return;
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
			if (publishingWeb.DefaultPage == null)
			{
				return;
			}
			SPFile defaultPage = publishingWeb.DefaultPage;
			if ((int)listItem.FileSystemObjectType == 1)
			{
				SPFolder folder = val.GetFolder(properties.BeforeUrl);
				string value = CommonUtilities.EnsureEndsWithPathSeparator(folder.ServerRelativeUrl);
				if (defaultPage.ServerRelativeUrl.StartsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1635153206u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Preventing delete of the folder {0} which contains welcome page", properties.BeforeUrl);
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorCannotDeleteFolderContainsWelcomePage");
				}
			}
			else if ((int)listItem.FileSystemObjectType == 0)
			{
				SPFile file = val.GetFile(properties.BeforeUrl);
				if (defaultPage.UniqueId == file.UniqueId)
				{
					ULS.SendTraceTag(913799479u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Preventing delete of welcome page {0}", properties.BeforeUrl);
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorCannotDeleteWelcomePage");
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
