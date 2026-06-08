using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class AssetLibraryVideoEventReceiver : SPListEventReceiver
{
	internal static readonly string ReceiverName = typeof(AssetLibraryVideoEventReceiver).Name;

	internal static readonly int SequenceNumber = 2500;

	public override void ListAdded(SPListEventProperties properties)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		ULS.SendTraceTag(106561u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "AssetLibraryVideo EventReceiver: start.");
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		((SPListEventReceiver)this).ListAdded(properties);
		if (851 == properties.TemplateId)
		{
			ULS.SendTraceTag(317602u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "AssetLibraryVideo EventReceiver: try to remove the video rendition from the new item drop down.");
			SPWeb web = properties.Web;
			try
			{
				SPWeb val = web;
				SPList val2 = null;
				SPSite val3 = null;
				SPWeb val4 = null;
				try
				{
					val2 = properties.List;
				}
				catch (ArgumentException)
				{
					val2 = null;
				}
				try
				{
					if (val2 == null)
					{
						val3 = new SPSite(((SPEventPropertiesBase)properties).SiteId);
						val4 = val3.OpenWeb(properties.WebId);
						val2 = val4.Lists[properties.ListId];
						val = val4;
					}
					if (val2 != null)
					{
						VideoSetUtility.RemoveVideoRenditionFromNewItemDropDown(val2);
					}
					if (val != null)
					{
						VideoSetUtility.EnsureCustomUploadPage(val);
					}
				}
				finally
				{
					if (val4 != null)
					{
						val4.Close();
					}
					if (val3 != null)
					{
						val3.Close();
					}
				}
			}
			finally
			{
				((IDisposable)web)?.Dispose();
			}
			ULS.SendTraceTag(317603u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "AssetLibraryVideo EventReceiver: successfully removed the video rendition from the new item drop down.");
		}
		else
		{
			ULS.SendTraceTag(106563u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "AssetLibraryVideo EventReceiver: the current list is not asset library.");
		}
		ULS.SendTraceTag(106562u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "AssetLibraryVideo EventReceiver: end.");
	}
}
