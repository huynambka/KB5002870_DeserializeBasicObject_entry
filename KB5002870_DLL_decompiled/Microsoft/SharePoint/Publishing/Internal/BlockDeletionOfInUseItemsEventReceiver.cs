using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class BlockDeletionOfInUseItemsEventReceiver : SPItemEventReceiver
{
	internal static void RegisterIfNeeded(SPList list)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(913323365u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0}", "Start BlockDeletionOfInUseItemsEventReceiver.RegisterEventsIfNeeded()");
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		Type typeFromHandle = typeof(BlockDeletionOfInUseItemsEventReceiver);
		string text = typeFromHandle.Assembly.FullName.ToString();
		string fullName = typeFromHandle.FullName;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Assembly == text && val.Class == fullName && (int)val.Type == 3)
			{
				return;
			}
		}
		SPEventReceiverDefinition val2 = eventReceivers.Add();
		val2.Name = "BlockDeletionOfInUseItemsEventReceiver (added via OM)";
		val2.Type = (SPEventReceiverType)3;
		val2.SequenceNumber = 1000;
		val2.Assembly = text;
		val2.Class = fullName;
		val2.Data = "";
		val2.Filter = "";
		val2.Update();
		ULS.SendTraceTag(913323366u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0}", "End BlockDeletionOfInUseItemsEventReceiver.RegisterEventsIfNeeded()");
	}

	internal static void Unregister(SPList list)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(942831990u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start BlockDeletionOfInUseItemsEventReceiver.Unregister()");
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		bool flag = false;
		Type typeFromHandle = typeof(BlockDeletionOfInUseItemsEventReceiver);
		string text = typeFromHandle.Assembly.FullName.ToString();
		string fullName = typeFromHandle.FullName;
		for (int num = checked(((SPBaseCollection)eventReceivers).Count - 1); num >= 0; num = checked(num - 1))
		{
			SPEventReceiverDefinition val = eventReceivers[num];
			if (val.Assembly == text && val.Class == fullName && (int)val.Type == 3)
			{
				ULS.SendTraceTag(942831991u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: BlockDeletionOfInUseItemsEventReceiver.Unregister : Found event receiver, deleting.  assemblyName='{0}', className='{1}'.", text, fullName);
				val.Delete();
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(942831992u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: BlockDeletionOfInUseItemsEventReceiver.Unregister : {0}", fullName);
		}
		else
		{
			ULS.SendTraceTag(942831993u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: BlockDeletionOfInUseItemsEventReceiver.Unregister : {0} skipped because event receiver was not registered", fullName);
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(913323367u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "BlockDeletionOfInUseItemsEventReceiver:ItemDeleting: before deleting {0}", properties.WebUrl);
		CommonUtilities.ConfirmNotNull(properties, "properties");
		SPListItem listItem = properties.ListItem;
		SPWeb val = properties.OpenWeb();
		try
		{
			if (listItem != null && (int)listItem.FileSystemObjectType == 1)
			{
				SPFolder folder = val.GetFolder(properties.BeforeUrl);
				string nameOfFileInUse = string.Empty;
				if (IsFolderContainsFileInUse(folder, ref nameOfFileInUse) && !val.Site.IsSmallBusinessWebsite())
				{
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetFormattedString("ErrorCanNotDeleteFolderContainsReferencedPageLayout", nameOfFileInUse);
				}
			}
			else if (listItem != null && (int)listItem.FileSystemObjectType == 0)
			{
				SPFile file = val.GetFile(listItem.Url);
				if (file != null)
				{
					SPLinkCollection backwardLinks = file.BackwardLinks;
					if (((SPBaseCollection)backwardLinks).Count > 0)
					{
						bool flag = val.Site.IsSmallBusinessWebsite();
						string currentlyAppliedPackageUrl = string.Empty;
						if (flag)
						{
							DesignPackageInfo currentlyAppliedPackage = DesignPackageUtilities.GetCurrentlyAppliedPackage(val.Site);
							currentlyAppliedPackageUrl = val.Site.GetSmallBusinessCurrentlyAppliedPackageUrl(currentlyAppliedPackage);
						}
						foreach (SPLink item in (SPBaseCollection)backwardLinks)
						{
							SPLink val2 = item;
							if (!val2.ServerRelativeUrl.StartsWith(file.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) && (!flag || DesignPackageUtilities.IsAssetPartOfCurrentPackageOrSharepointPackage(file.ServerRelativeUrl, currentlyAppliedPackageUrl)))
							{
								((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
								((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorCanNotDeleteReferencedPageLayout");
								break;
							}
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(913323368u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "BlockDeletionOfInUseItemsEventReceiver:ItemDeleting: function ends {0}", properties.WebUrl);
	}

	private static bool IsFolderContainsFileInUse(SPFolder folder, ref string nameOfFileInUse)
	{
		bool doesContain = false;
		string fileName = string.Empty;
		ContentIterator ci = new ContentIterator();
		ci.ProcessFilesInFolder(folder, fRecursive: true, delegate(SPFile file)
		{
			if (file != null && ((SPBaseCollection)file.BackwardLinks).Count > 0)
			{
				doesContain = true;
				fileName = file.Name;
				ci.Cancel = true;
			}
		}, null);
		nameOfFileInUse = fileName;
		return doesContain;
	}
}
