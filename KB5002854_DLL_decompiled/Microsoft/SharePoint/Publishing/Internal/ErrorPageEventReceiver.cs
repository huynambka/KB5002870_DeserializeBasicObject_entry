using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class ErrorPageEventReceiver : SPItemEventReceiver
{
	protected SPEventReceiverType receiverType;

	public ErrorPageEventReceiver()
	{
	}

	internal ErrorPageEventReceiver(SPEventReceiverType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		receiverType = type;
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(1435345u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ErrorPageDeleteEventReceiver:ItemDeleting: before deleting {0}", properties.WebUrl);
		SPSite site = properties.Site;
		CommonUtilities.ConfirmNotNull(site, "site");
		if (!string.IsNullOrWhiteSpace(site.FileNotFoundUrl))
		{
			SPListItem listItem = properties.ListItem;
			CommonUtilities.ConfirmNotNull(listItem, "listItem");
			if (!string.IsNullOrWhiteSpace(site.FileNotFoundUrl) && site.FileNotFoundUrl.Equals(new UriBuilder(new Uri(SPUtility.ConcatUrls(listItem.Web.Url, listItem.Url))).Path, StringComparison.OrdinalIgnoreCase))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetFormattedString("ErrorPageCanNotDelete", listItem.DisplayName);
			}
		}
	}

	public override void ItemFileMoving(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(1435346u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ErrorPageMoveEventReceiver:ItemDeleting: before deleting {0}", properties.WebUrl);
		SPSite site = properties.Site;
		CommonUtilities.ConfirmNotNull(site, "site");
		if (!string.IsNullOrWhiteSpace(site.FileNotFoundUrl))
		{
			SPListItem listItem = properties.ListItem;
			CommonUtilities.ConfirmNotNull(listItem, "listItem");
			if (site.FileNotFoundUrl.Equals(CommonUtilities.ConcatUrls(listItem.Web.Url, listItem.Url), StringComparison.OrdinalIgnoreCase))
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetFormattedString("ErrorPageCanNotMoveFile", listItem.DisplayName);
			}
		}
	}

	internal void RegisterIfNeeded(SPListItem itemOld, SPListItem itemNew)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Type type = ((object)this).GetType();
		ULS.SendTraceTag(1435347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start {0}.RegisterIfNeeded()", type.Name);
		if (itemNew == null)
		{
			Unregister(itemOld);
			return;
		}
		if (itemOld != null && !((object)itemOld.ParentList).Equals((object)itemNew.ParentList))
		{
			Unregister(itemOld);
		}
		SPEventReceiverDefinitionCollection eventReceivers = itemNew.ParentList.EventReceivers;
		string text = type.Assembly.FullName.ToString();
		string fullName = type.FullName;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Assembly == text && val.Class == fullName && val.Type == receiverType)
			{
				return;
			}
		}
		SPEventReceiverDefinition val2 = eventReceivers.Add();
		val2.Name = type.Name + " (added via OM)";
		val2.Type = receiverType;
		val2.SequenceNumber = 1000;
		val2.Assembly = text;
		val2.Class = fullName;
		val2.Data = "";
		val2.Filter = "";
		val2.Update();
		ULS.SendTraceTag(1435348u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End {0}.RegisterIfNeeded()", type.Name);
	}

	internal void Unregister(SPListItem item)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(item, "item");
		Type type = ((object)this).GetType();
		ULS.SendTraceTag(1435349u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start {0}.Unregister()", type.Name);
		SPEventReceiverDefinitionCollection eventReceivers = item.ParentList.EventReceivers;
		bool flag = false;
		string text = type.Assembly.FullName.ToString();
		string fullName = type.FullName;
		checked
		{
			for (int num = ((SPBaseCollection)eventReceivers).Count - 1; num >= 0; num--)
			{
				SPEventReceiverDefinition val = eventReceivers[num];
				if (val.Assembly == text && val.Class == fullName && val.Type == receiverType)
				{
					ULS.SendTraceTag(1435350u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: {0}.Unregister : Found event receiver, deleting.  assemblyName='{1}', className='{2}'.", type.Name, text, fullName);
					val.Delete();
					flag = true;
					break;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(1435351u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: {0}.Unregister : {1}", type.Name, fullName);
			}
			else
			{
				ULS.SendTraceTag(1435352u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: {0}.Unregister : {0} skipped because event receiver was not registered", type.Name, fullName);
			}
		}
	}
}
