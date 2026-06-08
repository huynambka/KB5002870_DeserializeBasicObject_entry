using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Connector.BDC;
using Microsoft.Office.Server.Search.Connector.BDC.SPBDC;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BusinessDataContentSource : ContentSource
{
	private static string[] bdcProtocols = new string[1] { "bdc3" };

	public override ContentSourceType Type => ContentSourceType.Business;

	internal BusinessDataContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		base.AllowedProtocols = bdcProtocols;
	}

	internal BusinessDataContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = bdcProtocols;
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
	}

	internal static IEnumerable<SPServiceApplicationProxyGroup> GetBDCServiceApplicationProxyGroupNames()
	{
		SPFarm farm = SPFarm.Local;
		if (!((SPPersistedObject)(object)farm != (SPPersistedObject)null))
		{
			yield break;
		}
		SPServiceApplicationProxyGroupCollection proxyGroups = SPFarm.Local.ServiceApplicationProxyGroups;
		foreach (SPServiceApplicationProxyGroup item in (SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)proxyGroups)
		{
			yield return item;
		}
	}

	internal static List<ILobSystemInstance> GetLobSystemInstances(string bdcServiceApplicationProxyGroupName, Guid partitionId)
	{
		List<ILobSystemInstance> list = new List<ILobSystemInstance>();
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SPServiceApplicationProxyGroup val = null;
			val = ((!string.Equals(bdcServiceApplicationProxyGroupName, "Default", StringComparison.OrdinalIgnoreCase)) ? ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(bdcServiceApplicationProxyGroupName) : ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(string.Empty));
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				SPServiceContext context = SPServiceContext.GetContext(val, SPSiteSubscriptionIdentifier.Default);
				BdcService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<BdcService>(string.Empty);
				if (context != (SPServiceContext)null)
				{
					IMetadataCatalog databaseBackedMetadataCatalog = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(context);
					foreach (KeyValuePair<string, ILobSystem> item in (IEnumerable<KeyValuePair<string, ILobSystem>>)databaseBackedMetadataCatalog.GetLobSystems("*"))
					{
						foreach (KeyValuePair<string, ILobSystemInstance> item2 in (IEnumerable<KeyValuePair<string, ILobSystemInstance>>)item.Value.GetLobSystemInstances())
						{
							list.Add(item2.Value);
						}
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1702454327u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "Proxygroup " + bdcServiceApplicationProxyGroupName + " not found");
			}
		}
		return list;
	}

	public static Uri ConstructStartAddress(string bdcApplicationProxyGroupName, Guid partitionId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPBdcUri val = new SPBdcUri(bdcApplicationProxyGroupName);
		val.PartitionId = partitionId;
		return val.ToUri(true);
	}

	public static Uri ConstructStartAddress(string bdcApplicationProxyGroupName, Guid partitionId, string lobSystemName, string lobSystemInstanceName)
	{
		return InternalConstructStartAddress(bdcApplicationProxyGroupName, partitionId, lobSystemName, lobSystemInstanceName);
	}

	private static Uri InternalConstructStartAddress(string bdcApplicationProxyGroupName, Guid partitionId, string lobSystemName, string lobSystemInstanceName)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		List<ILobSystemInstance> lobSystemInstances = GetLobSystemInstances(bdcApplicationProxyGroupName, Guid.Empty);
		foreach (ILobSystemInstance item in lobSystemInstances)
		{
			if (string.Equals(lobSystemInstanceName, ((IMetadataStruct)item).Name, StringComparison.OrdinalIgnoreCase) && string.Equals(lobSystemName, ((IMetadataStruct)item.GetLobSystem()).Name, StringComparison.OrdinalIgnoreCase))
			{
				if (Util.HasProperty("ShowInSearchUI", (IMetadataObject)(object)item))
				{
					SPBdcUri val = new SPBdcUri(bdcApplicationProxyGroupName);
					val.PartitionId = partitionId;
					val.LobSystemInstance = item;
					return val.ToUri(true);
				}
				ULS.SendTraceTag(1718497587u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "LOBSystemInstance " + ((IMetadataStruct)item).Name + "does not have the property ShowInSearchUI");
			}
			else
			{
				ULS.SendTraceTag(1718497588u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "LOBSystemInstance " + ((IMetadataStruct)item).Name + "does not does not exist in the LOBSystem " + lobSystemName);
			}
		}
		return null;
	}

	public static void ParseStartAddress(Uri startAddress, out string bdcAppName, out string lobSystemName, out string lobSystemInstanceName, out Guid partitionId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPBdcUri val = new SPBdcUri(startAddress);
		bdcAppName = val.ApplicationProxyGroupName;
		partitionId = val.PartitionId;
		if (val.LobSystem != null)
		{
			lobSystemName = ((IMetadataStruct)val.LobSystem).Name;
			if (val.LobSystemInstance != null)
			{
				lobSystemInstanceName = ((IMetadataStruct)val.LobSystemInstance).Name;
			}
			else
			{
				lobSystemInstanceName = string.Empty;
			}
		}
		else
		{
			lobSystemName = (lobSystemInstanceName = string.Empty);
		}
	}

	public override void Update()
	{
		int hostDepth = 0;
		StartAddressInternal[] array = base.StartAddresses.GetStartSeeds();
		if (array.Length == 1)
		{
			try
			{
				Uri uri = new Uri(array[0].uri);
				if (string.Equals(uri.Authority, "Local", StringComparison.OrdinalIgnoreCase))
				{
					hostDepth = 2;
				}
			}
			catch (ArgumentException)
			{
			}
		}
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, hostDepth, int.MaxValue, followDirectories: true, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
