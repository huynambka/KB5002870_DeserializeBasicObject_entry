using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class HelpLibraryEventReceiver : SPItemEventReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ValidateItemInHierarchy(properties);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ValidateItemInHierarchy(properties);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private void ValidateItemInHierarchy(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		bool eventFiringEnabled = base.EventFiringEnabled;
		base.EventFiringEnabled = false;
		try
		{
			string id = properties.AfterProperties["ContentTypeId"] as string;
			SPContentTypeId id2 = new SPContentTypeId(id);
			SPWeb web = properties.Web;
			SPList sPList = web.Lists[properties.ListId];
			SPContentTypeCollection contentTypes = sPList.ContentTypes;
			SPContentTypeId id3 = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
			SPContentType sPContentType = contentTypes[id3];
			SPContentType sPContentType2 = contentTypes[id2];
			string name = sPContentType.Name;
			string name2 = sPContentType2.Name;
			string title = sPList.Title;
			string text = properties.AfterProperties.Properties["Title"] as string;
			string afterUrl = properties.AfterUrl;
			afterUrl = afterUrl.TrimStart('/');
			string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(sPList.RootFolderUrl);
			webRelativeUrlFromUrl = webRelativeUrlFromUrl.TrimStart('/');
			string text2 = null;
			int num = -1;
			if (!string.IsNullOrEmpty(afterUrl))
			{
				text2 = afterUrl.Replace(webRelativeUrlFromUrl, string.Empty);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = text2.TrimEnd('/');
					text2 = text2.TrimStart('/');
					num = text2.IndexOf('/');
				}
			}
			if (num > 0 && string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				if (id2.IsChildOf(id3))
				{
					string text3 = SPResource.GetString("HelpErrorHcOnlyValidAtLibraryRoot", text, name2, title, name);
					ULS.SendTraceTag(1630629689u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "An error occured when adding or updating the item: {0}", new object[1] { text3 }));
					throw new SPException(text3);
				}
			}
			else if (!id2.IsChildOf(id3))
			{
				string text4 = SPResource.GetString("HelpErrorOnlyHcValidAtLibraryRoot", text, name2, title, name);
				ULS.SendTraceTag(1630629729u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "An error occured when adding or updating the item: {0}", new object[1] { text4 }));
				throw new SPException(text4);
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}
		catch (SPException ex)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = ex.Message;
		}
		finally
		{
			base.EventFiringEnabled = eventFiringEnabled;
		}
	}
}
