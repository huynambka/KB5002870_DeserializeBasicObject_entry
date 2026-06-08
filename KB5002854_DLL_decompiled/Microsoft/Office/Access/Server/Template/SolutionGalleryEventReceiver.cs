using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server.Template;

[CLSCompliant(false)]
public sealed class SolutionGalleryEventReceiver : SPItemEventReceiver
{
	private const string AccessTemplateFileExtension = ".accdt";

	private const string SolutionFileExtension = ".wsp";

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				string afterUrl = properties.AfterUrl;
				if (!HasAccessTemplateExtension(afterUrl))
				{
					ULS.SendTraceTag(1680945761u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "SolutionGalleryEventReceiver.ItemAdding: Ignoring non-Access template: {0}", afterUrl);
					return;
				}
				string directoryName = Path.GetDirectoryName(afterUrl);
				string text = Path.GetFileNameWithoutExtension(afterUrl) + ".wsp";
				SPFolder folder = properties.Web.GetFolder(directoryName);
				if (folder.TryGetFile(text, out var _))
				{
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = SPResource.GetString("ErrorMessageCannotModifyActiveSolution", new object[0]);
					ULS.SendTraceTag(1680945762u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "SolutionGalleryEventReceiver.ItemAdding: File '{0}' already exists in the Solution Gallery.", text);
				}
				else
				{
					ULS.SendTraceTag(1680945763u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "SolutionGalleryEventReceiver.ItemAdding: Access template file '{0}' is being uploaded to the Solution Gallery", Path.GetFileName(afterUrl));
				}
			}
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendTraceTag(1681092146u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionGalleryEventReceiver.ItemAdding: Unexpected exception: {0}", ex);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		using (new AutoThreadCulture(properties.Web))
		{
			SPListItem listItem = properties.ListItem;
			SPFile file = listItem.File;
			if (file == null)
			{
				ULS.SendTraceTag(1647654756u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionGalleryEventReceiver.ItemAdded: File property was null.");
				return;
			}
			string name = file.Name;
			if (!HasAccessTemplateExtension(name))
			{
				ULS.SendTraceTag(1680945764u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "SolutionGalleryEventReceiver.ItemAdded: Ignoring non-Access template: {0}", name);
				return;
			}
			try
			{
				if (SolutionPackager.CreatePackage(file))
				{
					((SPItem)listItem).Delete();
					ULS.SendTraceTag(1680945765u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "SolutionGalleryEventReceiver.ItemAdded: Succeeded converting Access template to WSP: {0}", name);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647654757u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionGalleryEventReceiver.ItemAdded: Unhandled exception converting Access template '{0}' to WSP: {1}", name, ex);
				throw;
			}
		}
	}

	private static bool HasAccessTemplateExtension(string pathOrUrl)
	{
		return string.Equals(Path.GetExtension(pathOrUrl), ".accdt", StringComparison.OrdinalIgnoreCase);
	}
}
