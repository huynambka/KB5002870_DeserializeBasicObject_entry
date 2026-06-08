using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Mobile;

internal sealed class DeviceChannelEventReceiver : SPItemEventReceiver
{
	private const string DeviceChannelEventReceiverName = "DeviceChannelEventReceiverName";

	internal static void RegisterIfNeeded(SPList deviceChannels)
	{
		CommonUtilities.ConfirmNotNull(deviceChannels, "deviceChannels");
		ULS.SendTraceTag(104030u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start DeviceChannelEventReceiver.RegisterEventsIfNeeded()");
		SPEventReceiverDefinitionCollection eventReceivers = deviceChannels.EventReceivers;
		Type typeFromHandle = typeof(DeviceChannelEventReceiver);
		string fullName = typeFromHandle.FullName;
		string assemblyName = typeFromHandle.Assembly.FullName.ToString();
		CommonUtilities.AddEventHandler(eventReceivers, "DeviceChannelEventReceiverName", assemblyName, fullName, (SPEventReceiverType)2, 100, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(eventReceivers, "DeviceChannelEventReceiverName", assemblyName, fullName, (SPEventReceiverType)3, 101, (SPEventReceiverSynchronization)1);
		CommonUtilities.AddEventHandler(eventReceivers, "DeviceChannelEventReceiverName", assemblyName, fullName, (SPEventReceiverType)1, 102, (SPEventReceiverSynchronization)1);
		ULS.SendTraceTag(104031u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End DeviceChannelEventReceiver.RegisterEventsIfNeeded()");
	}

	internal static void Unregister(SPList deviceChannels, string siteUrl)
	{
		ULS.SendTraceTag(104032u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start DeviceChannelEventReceiver.Unregister()");
		if (deviceChannels != null)
		{
			SPEventReceiverDefinitionCollection eventReceivers = deviceChannels.EventReceivers;
			CommonUtilities.RemoveEventHandler(eventReceivers, "DeviceChannelEventReceiverName", (SPEventReceiverType)2);
			CommonUtilities.RemoveEventHandler(eventReceivers, "DeviceChannelEventReceiverName", (SPEventReceiverType)3);
			CommonUtilities.RemoveEventHandler(eventReceivers, "DeviceChannelEventReceiverName", (SPEventReceiverType)1);
		}
		else
		{
			ULS.SendTraceTag(1880260u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Error in DeviceChannelEventReceiver.Unregister() on site '{0}': Device Channels list not found.", siteUrl);
		}
		ULS.SendTraceTag(104033u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End DeviceChannelEventReceiver.Unregister()");
	}

	private static bool IsDeviceChannelsLocked(SPItemEventProperties properties)
	{
		if (CommonUtilities.GetBooleanProperty(properties.Site.RootWeb.AllProperties, "__LockDeviceChannels", defaultValue: false))
		{
			string text = Resources.GetString("ErrorMobileDeviceChannelsLocked");
			ULS.SendTraceTag(1360280u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Error in DeviceChannelEventReceiver on site '{0}': {1}", properties.Site.Url, text);
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = text;
			return true;
		}
		return false;
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Site, "properties.Site");
		ULS.SendTraceTag(1061408u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Start DeviceChannelEventReceiver.ItemAdding: adding device channel to site '{0}'", properties.Site.Url);
		if (!IsDeviceChannelsLocked(properties))
		{
			ICacheManager manager = CacheManagerFactory.GetManager(properties.Site);
			SPList mobileChannelsListAsSuperUser = Utilities.GetMobileChannelsListAsSuperUser(manager);
			if (mobileChannelsListAsSuperUser.ItemCount >= Constants.MaximumNumberOfDeviceChannels)
			{
				string formattedString = Resources.GetFormattedString("ErrorMobileCanNotAddNewChannel", Constants.MaximumNumberOfDeviceChannels);
				ULS.SendTraceTag(1061409u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Error in DeviceChannelEventReceiver.ItemAdding on site '{0}': {1}", properties.Site.Url, formattedString);
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = formattedString;
			}
			else
			{
				ULS.SendTraceTag(1061410u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "End DeviceChannelEventReceiver.ItemAdding: adding device channel to site '{0}'", properties.Site.Url);
			}
		}
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Site, "properties.Site");
		if (!IsDeviceChannelsLocked(properties))
		{
			ConfirmNotDefaultChannel(properties, "ItemUpdating");
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Site, "properties.Site");
		if (!IsDeviceChannelsLocked(properties))
		{
			ConfirmNotDefaultChannel(properties, "ItemDeleting");
		}
	}

	private static void ConfirmNotDefaultChannel(SPItemEventProperties properties, string eventReceiverType)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(104034u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "DeviceChannelEventReceiver:{0}: before deleting {1}", eventReceiverType, properties.WebUrl);
		if (properties.ListItemId == Utilities.DefaultChannelListItemId)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorMobileCanNotDeleteDefaultChannel");
		}
		ULS.SendTraceTag(104035u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "DeviceChannelEventReceiver:{0}: function ends {1}", eventReceiverType, properties.WebUrl);
	}
}
