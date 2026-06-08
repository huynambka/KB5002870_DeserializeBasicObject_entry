using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DiscoveryManager
{
	private const string AutodiscoverUrl = "http://auto?autodiscover=true";

	private readonly List<FederationConfig> ssaFederationConfigs;

	private readonly SearchServiceApplication searchApplication;

	private static readonly string ExchangeSearchProviderName = SearchProvider.ExchangeSearchProviderName;

	private static readonly string AutodiscoverMarker = "autodiscover=true";

	private DiscoveryDatabase DiscoveryDatabase => new DiscoveryDatabase(searchApplication);

	public DiscoveryManager(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		this.searchApplication = searchApplication;
		ssaFederationConfigs = GetSSAFederationConfigs(this.searchApplication);
	}

	public DiscoverySource[] ValidateSources(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, string filter, Dictionary<string, string> federationSettings)
	{
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		Guid partitionId = searchApplication.GetPartitionId(rawPartitionId);
		List<DiscoverySource[]> list = new List<DiscoverySource[]>();
		int num = 0;
		bool flag = false;
		List<FederationConfig> siteCollectionFederationConfigs = GetSiteCollectionFederationConfigs(GetSiteSubscriptionId(rawPartitionId), discoveryConsoleId);
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		Guid siteSubscriptionId = GetSiteSubscriptionId(partitionId);
		bool flag2 = string.Equals(sourceType, "exchangeAll", StringComparison.OrdinalIgnoreCase);
		if (!string.Equals(sourceType, "sharepoint", StringComparison.OrdinalIgnoreCase) && (flag2 || string.Equals(sourceType, "exchange", StringComparison.OrdinalIgnoreCase)))
		{
			foreach (FederationConfig item in siteCollectionFederationConfigs)
			{
				try
				{
					IDiscoveryFederationAdapter federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
					if (federationAdapter != null)
					{
						flag = true;
						DiscoverySource[] array = null;
						try
						{
							if (flag2)
							{
								array = new DiscoverySource[1]
								{
									new DiscoverySource
									{
										FederationId = item.Id
									}
								};
							}
							else
							{
								array = federationAdapter.ValidateSources(partitionId, filter, federationSettings);
								if (array != null)
								{
									DiscoverySource[] array2 = array;
									foreach (DiscoverySource discoverySource in array2)
									{
										discoverySource.FederationId = item.Id;
									}
								}
							}
						}
						catch (ExchangeConnectionException ex)
						{
							ULS.SendTraceTag(1713094u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:ValidateSources. Encountered ExchangeConnectionException");
							if (!item.WebserviceUrl.Contains(AutodiscoverMarker))
							{
								ULS.SendTraceTag(1898054u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "DiscoveryManager:ValidateSources. Autodiscover is not enabled. Rethrowing the exception");
								throw ex;
							}
							if (!UpdateExchangeEWSUrl(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings))
							{
								ULS.SendTraceTag(1898053u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:ValidateSources. Autodiscover did not update the source. Rethrowing the exception");
								throw ex;
							}
							federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
							array = federationAdapter.ValidateSources(partitionId, filter, federationSettings);
						}
						if (array != null && array.Length != 0)
						{
							list.Add(array);
							num += array.Length;
						}
					}
					else
					{
						ULS.SendTraceTag(99661u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Unable to get Federation Adapter when calling GetDiscoverySources for FederationId {0}", item.Id.ToString());
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(99662u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetDiscoverySources for FederationId {0}: {1}", item.Id.ToString(), ex2.ToString());
					throw;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(4330755u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Error when calling GetDiscoverySources for Discovery Center Site Collection Id {0} : Exchange source not configured", discoveryConsoleId.ToString());
				throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)23, "DiscoveryFederatedSourceNotFound"));
			}
		}
		DiscoverySource[] array3 = new DiscoverySource[num];
		int num2 = 0;
		foreach (DiscoverySource[] item2 in list)
		{
			item2.CopyTo(array3, num2);
			num2 += item2.Length;
		}
		return array3;
	}

	public DiscoverySource[] GetHoldStatus(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> federationSettings)
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		Guid partitionId = searchApplication.GetPartitionId(rawPartitionId);
		List<DiscoverySource> list = new List<DiscoverySource>();
		bool flag = false;
		List<FederationConfig> siteCollectionFederationConfigs = GetSiteCollectionFederationConfigs(GetSiteSubscriptionId(rawPartitionId), discoveryConsoleId);
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		Guid siteSubscriptionId = GetSiteSubscriptionId(partitionId);
		if (!"sharepoint".Equals(sourceType, StringComparison.OrdinalIgnoreCase) && "exchange".Equals(sourceType, StringComparison.OrdinalIgnoreCase))
		{
			foreach (FederationConfig item in siteCollectionFederationConfigs)
			{
				try
				{
					IDiscoveryFederationAdapter federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
					if (federationAdapter != null)
					{
						flag = true;
						DiscoverySource[] array = null;
						try
						{
							array = federationAdapter.GetHoldStatus(partitionId, holdId, federationSettings);
							if (array != null)
							{
								DiscoverySource[] array2 = array;
								foreach (DiscoverySource discoverySource in array2)
								{
									discoverySource.FederationId = item.Id;
								}
							}
						}
						catch (ExchangeConnectionException ex)
						{
							ULS.SendTraceTag(19206362u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:ValidateSources. Encountered ExchangeConnectionException");
							if (!item.WebserviceUrl.Contains(AutodiscoverMarker))
							{
								ULS.SendTraceTag(19206364u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "DiscoveryManager:GetHoldStatus. Autodiscover is not enabled. Rethrowing the exception");
								throw ex;
							}
							if (!UpdateExchangeEWSUrl(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings))
							{
								ULS.SendTraceTag(19206363u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:GetHoldStatus. Autodiscover did not update the source. Rethrowing the exception");
								throw ex;
							}
							federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
							array = federationAdapter.GetHoldStatus(partitionId, holdId, federationSettings);
						}
						if (array != null && array.Length != 0)
						{
							list.AddRange(array);
						}
					}
					else
					{
						ULS.SendTraceTag(19206365u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Unable to get Federation Adapter when calling GetDiscoverySources for FederationId {0}", item.Id.ToString());
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19206366u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetDiscoverySources for FederationId {0}: {1}", item.Id.ToString(), ex2.ToString());
					throw;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(19206367u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Error when calling GetDiscoverySources for Discovery Center Site Collection Id {0} : Exchange source not configured", discoveryConsoleId.ToString());
				throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)23, "DiscoveryFederatedSourceNotFound"));
			}
		}
		return list.ToArray();
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated)
	{
		Guid partitionId = searchApplication.GetPartitionId(rawPartitionId);
		List<DiscoveryActionStatus[]> list = new List<DiscoveryActionStatus[]>();
		DiscoveryActionStatus[] array = null;
		if (actions == null || actions.Length == 0)
		{
			return null;
		}
		DiscoveryDatabase.InvokeDiscoveryActions(partitionId, actions);
		Dictionary<Guid, IList<DiscoveryAction>> bucketedActions = GetBucketedActions(actions);
		List<Guid> list2 = new List<Guid>();
		int num = 0;
		if (bucketedActions.ContainsKey(DiscoveryFederationConstants.LocalFederationId))
		{
			IList<DiscoveryAction> actions2 = bucketedActions[DiscoveryFederationConstants.LocalFederationId];
			array = GetActionStatus(actions2, (DiscoveryStatus)2, string.Empty);
			list2.Add(DiscoveryFederationConstants.LocalFederationId);
		}
		List<FederationConfig> siteCollectionFederationConfigs = GetSiteCollectionFederationConfigs(GetSiteSubscriptionId(partitionId), discoveryConsoleId);
		foreach (FederationConfig item in siteCollectionFederationConfigs)
		{
			ULS.SendTraceTag(20804418u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "DiscoveryManager:InvokeDiscoveryActions. Processing federationId: {0}", item.Id.ToString());
			if (!bucketedActions.ContainsKey(item.Id))
			{
				ULS.SendTraceTag(20804419u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:InvokeDiscoveryActions. Bucketed actions doesn't contain actions for federationId: {0}", item.Id.ToString());
			}
			else
			{
				if (item.IsLocalSharePoint())
				{
					continue;
				}
				IList<DiscoveryAction> list3 = bucketedActions[item.Id];
				ExchangeSettings exchangeSettings = new ExchangeSettings(list3[0].PropertyBag);
				Guid siteSubscriptionId = GetSiteSubscriptionId(partitionId);
				IDiscoveryFederationAdapter federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
				if (federationAdapter != null)
				{
					DiscoveryActionStatus[] array2 = null;
					try
					{
						array2 = federationAdapter.InvokeDiscoveryActions(partitionId, list3, userInitiated);
					}
					catch (ExchangeConnectionException ex)
					{
						ULS.SendTraceTag(1713095u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:InvokeDiscoveryActions. Encountered ExchangeConnectionException: {0}", ex.ToString());
						if (item.WebserviceUrl.Contains("autodiscover=true"))
						{
							if (UpdateExchangeEWSUrl(item, GetSiteSubscriptionId(partitionId), discoveryConsoleId, exchangeSettings))
							{
								federationAdapter = GetFederationAdapter(item, siteSubscriptionId, discoveryConsoleId, exchangeSettings);
								try
								{
									array2 = federationAdapter.InvokeDiscoveryActions(partitionId, list3, userInitiated);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(1713096u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling InvokeDiscoveryActions after EWS url update for FederationId {0}: {1}", item.Id.ToString(), ex2.ToString());
									array2 = GetActionStatus(list3, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3352));
								}
							}
							else
							{
								ULS.SendTraceTag(1898055u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:InvokeDiscoveryActions. Autodiscover did not update the source. Rethrowing the exception");
								array2 = GetActionStatus(list3, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3352));
							}
						}
						else
						{
							ULS.SendTraceTag(1898056u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "DiscoveryManager:InvokeDiscoveryActions. Autodiscover is not enabled. Rethrowing the exception");
							array2 = GetActionStatus(list3, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3352));
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(99663u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling InvokeDiscoveryActions for FederationId {0}: {1}", item.Id.ToString(), ex3.ToString());
						array2 = GetActionStatus(list3, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3352));
					}
					if (array2 != null && array2.Length != 0)
					{
						list.Add(array2);
						num += array2.Length;
					}
				}
				list2.Add(item.Id);
			}
		}
		foreach (Guid key in bucketedActions.Keys)
		{
			if (!list2.Contains(key))
			{
				ULS.SendTraceTag(20804420u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:InvokeDiscoveryActions. Actions having federationId {0} are not handled", key.ToString());
				DiscoveryActionStatus[] actionStatus = GetActionStatus(bucketedActions[key].ToArray(), (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3352));
				list.Add(actionStatus);
				num += actionStatus.Length;
			}
		}
		DiscoveryActionStatus[] array3 = new DiscoveryActionStatus[num];
		int num2 = 0;
		foreach (DiscoveryActionStatus[] item2 in list)
		{
			item2.CopyTo(array3, num2);
			num2 += item2.Length;
		}
		DiscoveryDatabase.ReportDiscoveryActionStatus(array3);
		DiscoveryActionStatus[] array4;
		if (array != null && array.Length > 0)
		{
			array4 = new DiscoveryActionStatus[num + array.Length];
			array.CopyTo(array4, 0);
			array3.CopyTo(array4, array.Length);
		}
		else
		{
			array4 = array3;
		}
		if (array4.Length != actions.Length)
		{
			ULS.SendTraceTag(99664u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager::InvokeDiscoveryActions--Status not received for all invoked actions. No of actions invoked:{0} No of status:{1}", actions.Length.ToString(), array4.Length.ToString());
		}
		return array4;
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid rawPartitionId)
	{
		Guid empty = Guid.Empty;
		List<DiscoveryActionStatus[]> list = new List<DiscoveryActionStatus[]>();
		List<DiscoveryActionStatus> list2 = new List<DiscoveryActionStatus>();
		DiscoveryAction[] allPendingDiscoveryActions = DiscoveryDatabase.GetAllPendingDiscoveryActions();
		if (allPendingDiscoveryActions != null && allPendingDiscoveryActions.Length > 0)
		{
			Dictionary<Guid, Dictionary<Guid, IList<DiscoveryAction>>> bucketedActionsBySiteId = GetBucketedActionsBySiteId(allPendingDiscoveryActions);
			int num = 0;
			foreach (Guid key in bucketedActionsBySiteId.Keys)
			{
				try
				{
					Dictionary<Guid, IList<DiscoveryAction>> dictionary = bucketedActionsBySiteId[key];
					Guid partitionId = dictionary.ElementAt(0).Value[0].PartitionId;
					List<FederationConfig> siteCollectionFederationConfigs = GetSiteCollectionFederationConfigs(GetSiteSubscriptionId(partitionId), key);
					foreach (FederationConfig item in siteCollectionFederationConfigs)
					{
						if (!dictionary.ContainsKey(item.Id) || item.IsLocalSharePoint())
						{
							continue;
						}
						IList<DiscoveryAction> list3 = dictionary[item.Id];
						ExchangeSettings exchangeSettings = new ExchangeSettings(list3[0].PropertyBag);
						Guid siteSubscriptionId = GetSiteSubscriptionId(empty);
						IDiscoveryFederationAdapter federationAdapter = GetFederationAdapter(item, siteSubscriptionId, key, exchangeSettings);
						if (federationAdapter == null)
						{
							continue;
						}
						DiscoveryActionStatus[] array = null;
						try
						{
							array = federationAdapter.GetAllStatus(partitionId, list3);
						}
						catch (ExchangeConnectionException ex)
						{
							ULS.SendTraceTag(1713097u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:GetAllStatus. Encountered ExchangeConnectionException");
							if (!item.WebserviceUrl.Contains(AutodiscoverMarker))
							{
								ULS.SendTraceTag(1898058u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "DiscoveryManager:GetAllStatus. Autodiscover is not enabled. Rethrowing the exception");
								throw ex;
							}
							if (!UpdateExchangeEWSUrl(item, siteSubscriptionId, key, exchangeSettings))
							{
								ULS.SendTraceTag(1898057u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager:GetAllStatus. Autodiscover did not update the source. Rethrowing the exception");
								throw ex;
							}
							federationAdapter = GetFederationAdapter(item, siteSubscriptionId, key, exchangeSettings);
							try
							{
								array = federationAdapter.GetAllStatus(partitionId, list3);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(1713098u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetAllStatus after EWS url update for SiteCollectionId : {0} FederationId : {1} Exception : {2}", key, item.Id.ToString(), ex2.ToString());
							}
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(99665u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetAllStatus for SiteCollectionId : {0} , FederationId : {1} Exception : {2}", key, item.Id.ToString(), ex3.ToString());
						}
						if (array != null && array.Length != 0)
						{
							list.Add(array);
							num += array.Length;
						}
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1859590u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetAllStatus for Site Collection Id {0}: {1}", key, ex4.ToString());
				}
			}
			foreach (DiscoveryActionStatus[] item2 in list)
			{
				list2.AddRange(item2);
			}
			DiscoveryDatabase.ReportDiscoveryActionStatus(list2.ToArray());
		}
		DiscoveryActionStatus[] discoveryActionStatus = DiscoveryDatabase.GetDiscoveryActionStatus();
		foreach (DiscoveryActionStatus status in list2)
		{
			if (status.HoldStatuses != string.Empty)
			{
				DiscoveryActionStatus discoveryActionStatus2 = discoveryActionStatus.FirstOrDefault((DiscoveryActionStatus r) => r.ActionId == status.ActionId);
				if (discoveryActionStatus2 != null)
				{
					discoveryActionStatus2.HoldStatuses = status.HoldStatuses;
				}
			}
		}
		return discoveryActionStatus;
	}

	public void ClearDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds)
	{
		Guid partitionId = searchApplication.GetPartitionId(rawPartitionId);
		if (actionIds != null && actionIds.Length != 0)
		{
			DiscoveryAction[] discoveryActionsByIds = DiscoveryDatabase.GetDiscoveryActionsByIds(actionIds);
			if (discoveryActionsByIds == null || discoveryActionsByIds.Length == 0)
			{
				ULS.SendTraceTag(99666u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager::ClearDiscoveryActions--ActionIds passed are invalid, could not be read from Database");
			}
			else
			{
				DiscoveryDatabase.ClearDiscoveryActions(partitionId, actionIds);
			}
		}
	}

	public void ClearOldDiscoveryActions()
	{
		DiscoveryDatabase.ClearOldDiscoveryActions();
	}

	public DiscoveryAction[] GetDiscoveryActions(Guid rawPartitionId)
	{
		return DiscoveryDatabase.GetDiscoveryActions();
	}

	public void ReportDiscoveryActionStatus(Guid rawPartitionId, DiscoveryActionStatus[] actionStatus)
	{
		DiscoveryDatabase.ReportDiscoveryActionStatus(actionStatus);
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(Guid rawPartitionId, Guid discoveryConsoleId, string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		Guid partitionId = searchApplication.GetPartitionId(rawPartitionId);
		bool flag = false;
		List<FederationConfig> siteCollectionFederationConfigs = GetSiteCollectionFederationConfigs(GetSiteSubscriptionId(rawPartitionId), discoveryConsoleId);
		Dictionary<string, long> result = null;
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		Guid siteSubscriptionId = GetSiteSubscriptionId(partitionId);
		foreach (FederationConfig item in siteCollectionFederationConfigs)
		{
			try
			{
				IDiscoveryFederationAdapter federationAdapter = GetFederationAdapter(item, siteSubscriptionId, partitionId, exchangeSettings);
				if (federationAdapter != null)
				{
					flag = true;
					try
					{
						result = federationAdapter.GetNonIndexableItemStatistics(mailboxes, federationSettings);
					}
					catch (ExchangeConnectionException ex)
					{
						ULS.SendTraceTag(2148054u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DiscoveryManager:GetNonIndexableItemStatistics. Encountered ExchangeConnectionException");
						if (!item.WebserviceUrl.Contains("autodiscover=true"))
						{
							ULS.SendTraceTag(2148056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DiscoveryManager:GetNonIndexableItemStatistics. Autodiscover is not enabled. Rethrowing the exception");
							throw ex;
						}
						if (!UpdateExchangeEWSUrl(item, GetSiteSubscriptionId(partitionId), discoveryConsoleId, exchangeSettings))
						{
							ULS.SendTraceTag(2148055u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DiscoveryManager:GetNonIndexableItemStatistics. Autodiscover did not update the source. Rethrowing the exception");
							throw ex;
						}
						federationAdapter = GetFederationAdapter(item, siteSubscriptionId, partitionId, exchangeSettings);
						result = federationAdapter.GetNonIndexableItemStatistics(mailboxes, federationSettings);
					}
				}
				else
				{
					ULS.SendTraceTag(2148057u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Unable to get Federation Adapter when calling GetNonIndexableItemStatistics for FederationId {0}", item.Id.ToString());
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2148058u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when calling GetNonIndexableItemStatistics for FederationId {0}: {1}", item.Id.ToString(), ex2.ToString());
				throw;
			}
			if (!flag)
			{
				ULS.SendTraceTag(2148059u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::DiscoveryManager--Error when calling GetNonIndexableItemStatistics for Discovery Center Site Collection Id {0} : Exchange source not configured", discoveryConsoleId.ToString());
				throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)23, "DiscoveryFederatedSourceNotFound"));
			}
		}
		return result;
	}

	internal static List<FederationConfig> GetSSAFederationConfigs(SearchServiceApplication searchApplication)
	{
		return new List<FederationConfig>();
	}

	private List<FederationConfig> GetSiteCollectionFederationConfigs(Guid siteSubscriptionId, Guid siteCollectionId)
	{
		if (ssaFederationConfigs != null && ssaFederationConfigs.Count != 0)
		{
			return ssaFederationConfigs;
		}
		return GetFederationConfigs(searchApplication, siteSubscriptionId, siteCollectionId);
	}

	private Guid GetSiteSubscriptionId(Guid partitionId)
	{
		if (partitionId == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			return Guid.Empty;
		}
		return partitionId;
	}

	private IDiscoveryFederationAdapter GetFederationAdapter(FederationConfig config, Guid siteSubscriptionId, Guid siteCollectionId, ExchangeSettings exchangeSettings)
	{
		if (config.IsExchange())
		{
			if ("http://auto?autodiscover=true".Equals(config.WebserviceUrl))
			{
				UpdateExchangeEWSUrl(config, siteSubscriptionId, siteCollectionId, exchangeSettings);
			}
			return new ExchangeWrapper(config);
		}
		return null;
	}

	private List<FederationConfig> GetFederationConfigs(SearchServiceApplication searchApplication, Guid siteSubscriptionId, Guid siteCollectionId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		List<FederationConfig> list = new List<FederationConfig>();
		SearchObjectOwner val = new SearchObjectOwner(Guid.Empty, siteCollectionId, siteSubscriptionId, SearchObjectOwner.LocalSPFarmId);
		SearchObjectFilter val2 = new SearchObjectFilter(val);
		val2.IncludeHigherLevel = true;
		FederationManager val3 = new FederationManager(searchApplication);
		Guid guid = new Guid(SearchProvider.ExchangeSearchProviderId);
		SourceRecord val4 = null;
		foreach (SourceRecord item in val3.ListSourceRecords(val2, false, true))
		{
			if (item.ProviderId == guid)
			{
				if (val4 == null)
				{
					val4 = item;
				}
				else if (string.Compare(item.Name, val4.Name, ignoreCase: true, CultureInfo.InvariantCulture) < 0)
				{
					val4 = item;
				}
			}
		}
		if (val4 != null)
		{
			list.Add(GetFederationConfigFromSource(val4, siteSubscriptionId, siteCollectionId));
		}
		return list;
	}

	private FederationConfig GetFederationConfigFromSource(SourceRecord sourceRecord, Guid siteSubscriptionId, Guid siteCollectionId)
	{
		FederationConfig federationConfig = new FederationConfig();
		federationConfig.Id = sourceRecord.Id;
		federationConfig.Type = DiscoveryFederationConstants.ExchangeFederationType;
		federationConfig.WebserviceUrl = sourceRecord.ConnectionUrlTemplate;
		return federationConfig;
	}

	private bool UpdateExchangeEWSUrl(FederationConfig config, Guid siteSubscriptionId, Guid siteCollectionId, ExchangeSettings exchangeSettings)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		bool result = false;
		string text = null;
		Uri ewsUrl = ExchangeUtility.GetEwsUrl(exchangeSettings);
		if (ewsUrl != null)
		{
			text = ewsUrl.AbsoluteUri;
		}
		if (!string.IsNullOrEmpty(text))
		{
			CodeToRunElevated val = null;
			config.WebserviceUrl = text;
			FederationManager fedMgr = new FederationManager(searchApplication);
			SearchObjectOwner val2 = new SearchObjectOwner(Guid.Empty, siteCollectionId, siteSubscriptionId, SearchObjectOwner.LocalSPFarmId);
			SourceRecord srcRecord = fedMgr.GetSourceRecord(config.Id, val2, true);
			if (srcRecord.ConnectionUrlTemplate.Contains(AutodiscoverMarker))
			{
				text = text + "?" + AutodiscoverMarker;
				srcRecord.ConnectionUrlTemplate = text;
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						fedMgr.UpdateSource(srcRecord, true);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				ULS.SendTraceTag(1713101u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "DiscoveryManager: UpdateExchangeEWSUrl -- Updated EWS Url to {0}", srcRecord.ConnectionUrlTemplate);
				result = true;
			}
		}
		else
		{
			ULS.SendTraceTag(1898061u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Verbose, "DiscoveryManager: UpdateExchangeEWSUrl -- Endpoint was null or empty. ResultSource not updated.");
		}
		return result;
	}

	private static string GetUpn()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null || !((IIdentity)val).IsAuthenticated)
		{
			return null;
		}
		foreach (Claim claim in val.Claims)
		{
			if (SPClaimTypes.Equals(ClaimTypes.Upn, claim.ClaimType))
			{
				return claim.Value;
			}
		}
		return null;
	}

	private static Dictionary<Guid, IList<DiscoveryAction>> GetBucketedActions(DiscoveryAction[] actions)
	{
		if (actions == null || actions.Length == 0)
		{
			return null;
		}
		Dictionary<Guid, IList<DiscoveryAction>> dictionary = new Dictionary<Guid, IList<DiscoveryAction>>();
		Guid empty = Guid.Empty;
		foreach (DiscoveryAction discoveryAction in actions)
		{
			empty = ((!(discoveryAction.FederationId == DiscoveryFederationConstants.LocalFederationId) || !(discoveryAction.ExternalFederationId != DiscoveryFederationConstants.EmptyExternalFederationId)) ? discoveryAction.FederationId : discoveryAction.ExternalFederationId);
			if (!dictionary.ContainsKey(empty))
			{
				dictionary[empty] = new List<DiscoveryAction>();
			}
			dictionary[empty].Add(discoveryAction);
		}
		return dictionary;
	}

	private static Dictionary<Guid, Dictionary<Guid, IList<DiscoveryAction>>> GetBucketedActionsBySiteId(DiscoveryAction[] actions)
	{
		if (actions == null || actions.Length == 0)
		{
			return null;
		}
		Dictionary<Guid, Dictionary<Guid, IList<DiscoveryAction>>> dictionary = new Dictionary<Guid, Dictionary<Guid, IList<DiscoveryAction>>>();
		_ = Guid.Empty;
		foreach (DiscoveryAction discoveryAction in actions)
		{
			Guid discoveryConsoleId = discoveryAction.DiscoveryConsoleId;
			if (!dictionary.ContainsKey(discoveryConsoleId))
			{
				dictionary[discoveryConsoleId] = new Dictionary<Guid, IList<DiscoveryAction>>();
			}
			Dictionary<Guid, IList<DiscoveryAction>> dictionary2 = dictionary[discoveryConsoleId];
			if (!dictionary2.ContainsKey(discoveryAction.FederationId))
			{
				dictionary2[discoveryAction.FederationId] = new List<DiscoveryAction>();
			}
			dictionary2[discoveryAction.FederationId].Add(discoveryAction);
		}
		return dictionary;
	}

	private DiscoveryActionStatus[] GetActionStatus(IList<DiscoveryAction> actions, DiscoveryStatus status, string errorMessage)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		DiscoveryActionStatus[] array = new DiscoveryActionStatus[actions.Count];
		for (int i = 0; i < actions.Count; i++)
		{
			array[i] = DiscoveryActionStatus.FromDiscoveryAction((IDiscoveryAction)(object)actions[i], status, errorMessage);
		}
		return array;
	}

	private IList<Guid> GetActionIds(IList<DiscoveryAction> actions)
	{
		if (actions == null || actions.Count == 0)
		{
			return null;
		}
		Guid[] array = new Guid[actions.Count];
		for (int i = 0; i < actions.Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = actions[i].ActionId;
		}
		return array;
	}
}
