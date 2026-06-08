using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationsItemPropagator : SPItemEventReceiver
{
	private const string VariationsItemPropagatroName = "VariationsItemPropagator";

	internal static void Register(SPList list)
	{
		ULS.SendTraceTag(1406744u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Registering variations item propagator event receiver on '{0}'", list.RootFolder.ServerRelativeUrl);
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		Type typeFromHandle = typeof(VariationsItemPropagator);
		string fullName = typeFromHandle.FullName;
		string assemblyName = typeFromHandle.Assembly.FullName.ToString();
		CommonUtilities.AddEventHandler(eventReceivers, "VariationsItemPropagator", assemblyName, fullName, (SPEventReceiverType)10002, 10, (SPEventReceiverSynchronization)1);
		ULS.SendTraceTag(1406745u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Successfully registered variations group id generator event receiver on '{0}'", list.RootFolder.ServerRelativeUrl);
	}

	internal static bool ListItemApprovedOrScheduled(SPItemEventProperties eventProperties)
	{
		SPItemEventDataCollection afterProperties = eventProperties.AfterProperties;
		object obj = afterProperties["_ModerationStatus"];
		if (obj != null)
		{
			int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			if (num == 0 || 4 == num)
			{
				return true;
			}
		}
		return false;
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		bool flag = false;
		if (((int)properties.List.BaseType != 1) ? ListItemApprovedOrScheduled(properties) : PagesListCPVEventReceiver.IsApproveOrScheduled(properties))
		{
			List<Guid> list = new List<Guid>(1);
			list.Add(properties.ListItem.UniqueId);
			PropagateListItemWorkItem.CreateAndEnqueueWorkItem(properties.Site.ID, properties.Web.ID, properties.List.ID, list);
		}
	}
}
