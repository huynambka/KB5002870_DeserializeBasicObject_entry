using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationsRelationshipListEventReceiver : SPListEventReceiver
{
	internal static readonly string VariationsRelationshipListEventReceiverName = typeof(VariationsRelationshipListEventReceiver).Name;

	internal static void Register(SPEventReceiverDefinitionCollection eventReceivers)
	{
		ULS.SendTraceTag(1914256u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Registering VariationsRelationshipListEventReceiver");
		Type typeFromHandle = typeof(VariationsRelationshipListEventReceiver);
		string fullName = typeFromHandle.FullName;
		string assemblyName = typeFromHandle.Assembly.FullName.ToString();
		CommonUtilities.AddEventHandler(eventReceivers, VariationsRelationshipListEventReceiverName, assemblyName, fullName, (SPEventReceiverType)105, 667, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(eventReceivers, VariationsRelationshipListEventReceiverName, assemblyName, fullName, (SPEventReceiverType)10105, 666, (SPEventReceiverSynchronization)1);
		ULS.SendTraceTag(1914257u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Successfully registered VariationsRelationshipListEventReceiver");
	}

	public override void ListDeleting(SPListEventProperties properties)
	{
		SPList list = properties.List;
		Guid listId = properties.ListId;
		MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(list);
		HttpRuntime.Cache[listId.ToString()] = multiLingualResourceList.VariationGroupId.ToString();
	}

	public override void ListDeleted(SPListEventProperties properties)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(properties.Web);
		SPList relationshipList = RelationshipListUtility.GetRelationshipList(properties.Web.Site.RootWeb);
		VariationLabel label = publishingWeb.Label;
		string text = properties.ListId.ToString();
		Guid empty = Guid.Empty;
		if (!label.IsSource)
		{
			string text2 = HttpRuntime.Cache[text] as string;
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(1914258u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Removed target relationships list item with variation label {0} failed.  The groupID is null.", label.ItemUniqueId.ToString());
			}
			else
			{
				empty = new Guid(text2);
				SPListItem relationshipEntryWithGroupIdAndVariationLabelId = RelationshipListUtility.GetRelationshipEntryWithGroupIdAndVariationLabelId(relationshipList, empty, label.ItemUniqueId);
				if (relationshipEntryWithGroupIdAndVariationLabelId == null)
				{
					ULS.SendTraceTag(1914259u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Removed target relationships list item with groupid {0} and variation label {1} failed.  Unable to get list item.", empty.ToString(), label.ItemUniqueId.ToString());
				}
				else
				{
					((SPItem)relationshipEntryWithGroupIdAndVariationLabelId).Delete();
					ULS.SendTraceTag(1914260u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Removed target relationships list item with groupid {0} and variation label {1}", empty.ToString(), label.ItemUniqueId.ToString());
				}
			}
		}
		else
		{
			RelationshipListUtility.RemoveRelationshipListEntry(relationshipList, text);
			ULS.SendTraceTag(1914261u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Removed all relationships list items with groupid {0}", text);
		}
		HttpRuntime.Cache.Remove(text);
	}
}
