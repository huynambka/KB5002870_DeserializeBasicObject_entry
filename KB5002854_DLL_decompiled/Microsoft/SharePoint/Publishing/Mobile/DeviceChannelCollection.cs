using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DeviceChannelCollection
{
	private const string MobileChannelViewFields = "<FieldRef Name='Created'/><FieldRef Name='ID'/><FieldRef Name='UniqueId'/><FieldRef Name='Title'/><FieldRef Name='ChannelAlias'/><FieldRef Name='ChannelDescription'/><FieldRef Name='ChannelIsActive'/><FieldRef Name='UserAgentSubstrings'/><FieldRef Name='ChannelPriority'/>";

	private SPList mobileChannelsList;

	private Dictionary<string, DeviceChannel> channelAliasToMobileChannelDictionary;

	private Dictionary<Guid, MasterPageMappingsFile> mappingsFileDictionary = new Dictionary<Guid, MasterPageMappingsFile>();

	internal DeviceChannel this[string channelAlias] => channelAliasToMobileChannelDictionary[channelAlias];

	internal List<string> Keys => channelAliasToMobileChannelDictionary.Keys.ToList();

	internal List<DeviceChannel> Values => channelAliasToMobileChannelDictionary.Values.ToList();

	internal DeviceChannelCollection(SPList list)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		mobileChannelsList = list;
		channelAliasToMobileChannelDictionary = new Dictionary<string, DeviceChannel>();
		if (mobileChannelsList == null)
		{
			return;
		}
		try
		{
			SPListItemCollection mobileChannelsAsListItems = GetMobileChannelsAsListItems(mobileChannelsList);
			foreach (SPListItem item in (SPBaseCollection)mobileChannelsAsListItems)
			{
				SPListItem val = item;
				DeviceChannel deviceChannel = new DeviceChannel(this, val);
				string alias = deviceChannel.Alias;
				if (string.IsNullOrEmpty(alias))
				{
					int num = ((val != null) ? ((SPItem)val).ID : 0);
					string text = mobileChannelsList.ParentWebUrl ?? string.Empty;
					ULS.SendTraceTag(1857161u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Empty channel aliases detected for item with id '{0}' in web '{1}'. Please navigate to ~sitecollection/DeviceChannels/ page, and assign a value to the channel alias field.", num, text);
				}
				else if (channelAliasToMobileChannelDictionary.ContainsKey(deviceChannel.Alias))
				{
					string text2 = mobileChannelsList.ParentWebUrl ?? string.Empty;
					ULS.SendTraceTag(911441u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Duplicate channel aliases detected in web '{0}'. Please navigate to ~sitecollection/DeviceChannels/ page, and update the aliases. Alias: '{1}'.", text2, alias);
				}
				else
				{
					channelAliasToMobileChannelDictionary.Add(alias, deviceChannel);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22546643u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unable to fetch DeviceChannelCollection: {0}", ex.StackTrace);
		}
	}

	internal static SPListItemCollection GetMobileChannelsAsListItems(SPList mobileChannelsList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(mobileChannelsList, "mobileChannelsList");
		SPQuery val = new SPQuery();
		val.RowLimit = Constants.MaximumNumberOfDeviceChannels;
		val.ViewFields = "<FieldRef Name='Created'/><FieldRef Name='ID'/><FieldRef Name='UniqueId'/><FieldRef Name='Title'/><FieldRef Name='ChannelAlias'/><FieldRef Name='ChannelDescription'/><FieldRef Name='ChannelIsActive'/><FieldRef Name='UserAgentSubstrings'/><FieldRef Name='ChannelPriority'/>";
		return mobileChannelsList.GetItems(val);
	}

	internal void InternalAdd(DeviceChannel mobileChannel)
	{
		channelAliasToMobileChannelDictionary.Add(mobileChannel.Alias, mobileChannel);
	}

	internal void InternalDelete(string channelAlias)
	{
		channelAliasToMobileChannelDictionary.Remove(channelAlias);
	}

	internal MasterPageMappingsFile GetMasterPageMappingsFile(SPWeb web)
	{
		MasterPageMappingsFile value = null;
		if (!mappingsFileDictionary.TryGetValue(web.ID, out value))
		{
			MasterPageMappingsFile masterPageMappingsFile = (mappingsFileDictionary[web.ID] = new MasterPageMappingsFile(web));
			value = masterPageMappingsFile;
		}
		return value;
	}

	internal DeviceChannel Add(string name, string alias, string description, string userAgentSubstrings, bool isActive)
	{
		SPListItem listItem = mobileChannelsList.AddItem();
		DeviceChannel deviceChannel = new DeviceChannel(this, listItem);
		deviceChannel.Name = name;
		deviceChannel.Alias = alias;
		deviceChannel.Description = description;
		deviceChannel.UserAgentSubstrings = userAgentSubstrings;
		deviceChannel.IsActive = isActive;
		return deviceChannel;
	}

	internal void ReorderNonDefaultChannels(string[] newOrder)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		int num = newOrder.Count();
		checked
		{
			if (channelAliasToMobileChannelDictionary.Count != num + 1)
			{
				ULS.SendTraceTag(104026u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Incorrect newOrder array size.");
				throw new SPException(Resources.GetString("ErrorMobileReorderInvalidInputSize"));
			}
			SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Reorder non-default device channels.", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				for (int i = 0; i < num; i++)
				{
					if (string.CompareOrdinal(newOrder[i], DeviceChannel.DefaultChannelAlias) == 0)
					{
						ULS.SendTraceTag(104027u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Attempt to reorder default channel.");
						throw new SPException(Resources.GetString("ErrorMobileReorderDefaultChannel"));
					}
					if (channelAliasToMobileChannelDictionary.TryGetValue(newOrder[i], out var value))
					{
						value.Priority = num - i;
						value.Update();
						continue;
					}
					ULS.SendTraceTag(104028u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Invalid device channel key provided for reordering.");
					string formattedString = Resources.GetFormattedString("ErrorMobileReorderInvalidDeviceChannel", newOrder[i]);
					throw new SPException(formattedString);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}
}
