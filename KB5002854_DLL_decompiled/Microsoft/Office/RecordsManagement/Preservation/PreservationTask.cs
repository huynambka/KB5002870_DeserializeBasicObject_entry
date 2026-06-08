using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Preservation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PreservationTask
{
	private const int ActionTimeoutInDays = 7;

	public static void Run()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PreservationTimerJob", TaggingUtilities.ReserveTag(20740289u), TaggingUtilities.ReserveTag(20740290u), TaggingUtilities.ReserveTag(20740291u), (SPLogType)1);
		List<Guid> list = new List<Guid>();
		DateTime now = DateTime.Now;
		bool flag = false;
		ULS.SendTraceTag(124869u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Preservation Timer job has started.");
		try
		{
			SPWebServiceCollection val = new SPWebServiceCollection(SPFarm.Local);
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
			{
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
				{
					if (item2.IsAdministrationWebApplication)
					{
						continue;
					}
					SPSiteCollection sites = item2.Sites;
					if (sites == null || ((SPBaseCollection)sites).Count <= 0)
					{
						continue;
					}
					SPSite val2 = sites[0];
					try
					{
						SPServiceContext context = SPServiceContext.GetContext(val2);
						SearchServiceApplicationProxy val3 = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
						if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
						{
							ULS.SendTraceTag(124870u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Preservation Task skipping web application without search configured: {0}", ((SPPersistedObject)item2).DisplayName);
							continue;
						}
						if (list.Contains(((SPPersistedObject)val3).Id))
						{
							ULS.SendTraceTag(631048u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Preservation Task skipping web application with search application proxy that has already been processed: {0}", ((SPPersistedObject)item2).DisplayName);
							continue;
						}
						try
						{
							ProcessDiscoveryActions(item2, val3);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(124871u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation Task failed - could not process discovery actions in web application: {0}.\n Exception: {1}", ((SPPersistedObject)item2).DisplayName, ex);
						}
						try
						{
							UpdateDiscoveryConsoleStatusIfApplicable(val3);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(124872u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation Task failed - could not update discovery console status in web application: {0}.\n Exception: {1}", ((SPPersistedObject)item2).DisplayName, ex2);
						}
						try
						{
							val3.ClearOldDiscoveryActions();
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(124873u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation Task failed - could not clear old actions in web application: {0}.\n Exception: {1}", ((SPPersistedObject)item2).DisplayName, ex3);
						}
						list.Add(((SPPersistedObject)val3).Id);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			DateTime now2 = DateTime.Now;
			ULS.SendTraceTag(124874u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Preservation Service has finished.\nTime Spent: {0} ", now2.Subtract(now).ToString());
			if (now2.Subtract(now).TotalMinutes > 300.0)
			{
				flag = true;
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20740292u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation Service has failed. Exception {0} ", ex4.ToString());
			flag = true;
		}
		if (flag)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception($"Preservation timer job has failed or been running longer than the thread hold of {300} minutes"));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	private static HoldStatus ApplyAction(DiscoveryAction action, string actionWebUrl, SPSite site, out string errorMsg)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected I4, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		HoldSettings holdSettings = new HoldSettings(site);
		Guid siteSubscriptionId = ExpirationTask.GetSiteSubscriptionId(site);
		Guid caseId = action.CaseId;
		Guid holdId = action.HoldId;
		string query = action.Query;
		CultureInfo culture = null;
		errorMsg = null;
		if (action.PropertyBag.ContainsKey("Locale"))
		{
			culture = new CultureInfo(int.Parse(action.PropertyBag["Locale"], CultureInfo.InvariantCulture));
		}
		int result = 0;
		HoldPeriodType result2 = HoldPeriodType.Day;
		HoldPeriodSourceColumn result3 = HoldPeriodSourceColumn.Created;
		if (action.PropertyBag.ContainsKey("ItemHoldPeriod") && action.PropertyBag.ContainsKey("ItemHoldPeriodType") && action.PropertyBag.ContainsKey("ItemHoldPeriodUseCreated") && (!int.TryParse(action.PropertyBag["ItemHoldPeriod"], out result) || !Enum.TryParse<HoldPeriodType>(action.PropertyBag["ItemHoldPeriodType"], out result2) || !Enum.TryParse<HoldPeriodSourceColumn>(action.PropertyBag["ItemHoldPeriodUseCreated"], out result3)))
		{
			result = 0;
		}
		actionWebUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(actionWebUrl);
		DiscoveryActionType actionType = action.ActionType;
		HoldStatus holdStatus = (int)actionType switch
		{
			0 => holdSettings.AddToHold(caseId, holdId, actionWebUrl, query, culture, result, result2, result3, out var hold, out errorMsg), 
			1 => holdSettings.UpdateHold(caseId, holdId, actionWebUrl, query, culture, result, result2, result3, out hold, out errorMsg), 
			_ => holdSettings.ReleaseFromHold(caseId, holdId, actionWebUrl, query, out errorMsg), 
		};
		if (holdStatus == HoldStatus.Success)
		{
			holdStatus = HoldStatus.Failure;
			holdSettings.Update();
			holdStatus = HoldStatus.Success;
			ULS.SendTraceTag(124876u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "SiteSubscriptionId {0}: Processed {1} preservation action for site: {2}, case ID: {3}, hold ID: {4}, Action Id: {5}", siteSubscriptionId, action.ActionType, action.ContainerId, action.CaseId, action.HoldId, action.ActionId);
		}
		else
		{
			ULS.SendTraceTag(124877u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "SiteSubscriptionId {0}: Failed to process {1} preservation action for site: {2}, case ID: {3}, hold ID: {4}, Action Id: {5}", siteSubscriptionId, action.ActionType, action.ContainerId, action.CaseId, action.HoldId, action.ActionId);
		}
		return holdStatus;
	}

	public static void ProcessDiscoveryActions(SPWebApplication app, SearchServiceApplicationProxy proxy)
	{
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		DiscoveryAction[] discoveryActions = proxy.GetDiscoveryActions();
		if (discoveryActions == null || discoveryActions.Length <= 0)
		{
			return;
		}
		List<DiscoveryActionStatus> list = new List<DiscoveryActionStatus>(discoveryActions.Length);
		DiscoveryAction[] array = discoveryActions;
		foreach (DiscoveryAction action in array)
		{
			HoldStatus status = HoldStatus.Failure;
			string errorMsg = null;
			string actionWebUrl = action.ContainerId;
			CultureInfo uiCulture = null;
			if (action.PropertyBag.ContainsKey("Language"))
			{
				uiCulture = new CultureInfo(int.Parse(action.PropertyBag["Language"], CultureInfo.InvariantCulture));
			}
			try
			{
				SPSite site = new SPSite(actionWebUrl);
				try
				{
					if (((SPDatabase)site.ContentDatabase).IsReadOnly)
					{
						ULS.SendTraceTag(7422020u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skipping {0} preservation action since the content database is readonly for site: {1}, case ID: {2}, hold ID: {3}, Action Id: {4}", action.ActionType, actionWebUrl, action.CaseId, action.HoldId, action.ActionId);
						continue;
					}
					ULS.SendTraceTag(124875u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Processing {0} preservation action for site: {1}, case ID: {2}, hold ID: {3}, Action Id: {4}", action.ActionType, actionWebUrl, action.CaseId, action.HoldId, action.ActionId);
					bool flag = false;
					SPWeb val = site.OpenWeb(actionWebUrl, true);
					uint num;
					try
					{
						flag = val != null;
						num = ((uiCulture == null) ? val.Language : ((uint)uiCulture.LCID));
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					Guid rawPartitionId = GetRawPartitionId((SPServiceApplicationProxy)(object)proxy, site);
					if (!flag)
					{
						ULS.SendTraceTag(631049u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Failed {0} preservation action because it didn't exist for site: {1}, case ID: {2}, hold ID: {3}, Action Id: {4}", action.ActionType, actionWebUrl, action.CaseId, action.HoldId, action.ActionId);
						errorMsg = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySiteDoesNotExist;", (string)null, num);
					}
					else if (rawPartitionId != action.PartitionId)
					{
						ULS.SendTraceTag(1855568u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Failed {0} preservation action because PartitionId of the action did not match the PartitionId of the site: {1}, case ID: {2}, hold ID: {3}, Action Id: {4} site partitionId: {5} action partitionId: {6}", action.ActionType, actionWebUrl, action.CaseId, action.HoldId, action.ActionId, rawPartitionId, action.PartitionId);
						errorMsg = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPartitionIdDoesNotMatch;", (string)null, num);
					}
					else
					{
						CultureUtility.RunWithCultureScope(delegate
						{
							if (uiCulture != null)
							{
								Thread.CurrentThread.CurrentUICulture = uiCulture;
							}
							status = ApplyAction(action, actionWebUrl, site, out errorMsg);
						});
					}
				}
				finally
				{
					if (site != null)
					{
						((IDisposable)site).Dispose();
					}
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(124878u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skipping preservation action processing on site that is not found in this farm.");
				continue;
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(267156u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skipping preservation action processing on item because containerID is not a valid URI.");
				continue;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(124879u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to process {0} preservation action for site: {1}, case ID: {2}, hold ID: {3}. Exception: {4}", action.ActionType, action.ContainerId, action.CaseId, action.HoldId, ex3);
				CultureUtility.RunWithCultureScope(delegate
				{
					if (uiCulture != null)
					{
						Thread.CurrentThread.CurrentUICulture = uiCulture;
					}
					errorMsg = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationActionFailedErrorMsg, actionWebUrl);
				});
			}
			list.Add(InitializeActionStatus(action, status, errorMsg, action.ActionType));
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(124880u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Processed {0} preservation actions for web app {1}.", list.Count, ((SPPersistedObject)app).DisplayName);
			proxy.ReportDiscoveryActionStatus(list.ToArray());
		}
	}

	private static void UpdateDiscoveryConsoleStatusIfApplicable(SearchServiceApplicationProxy proxy)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		DiscoveryActionStatus[] allStatus = proxy.GetAllStatus();
		if (allStatus == null || allStatus.Length <= 0)
		{
			return;
		}
		Array.Sort(allStatus, DiscoveryActionStatusSortByDiscoveryConsoleAndCaseId);
		List<Guid> actionsToClear = new List<Guid>(allStatus.Length);
		SPSite site = null;
		SPWeb val = null;
		Case discoveryCase = null;
		try
		{
			DiscoveryActionStatus[] array = allStatus;
			foreach (DiscoveryActionStatus status in array)
			{
				try
				{
					if (val != null && val.ID != status.CaseId)
					{
						val.Dispose();
						val = null;
					}
					if (site != null && site.ID != status.DiscoveryConsoleId)
					{
						ClearProcessedDiscoveryActionStatuses(proxy, site, actionsToClear);
						site.Dispose();
						site = null;
					}
					if (site == null)
					{
						site = new SPSite(status.DiscoveryConsoleId);
					}
					if (val == null)
					{
						val = site.OpenWeb(status.CaseId);
						discoveryCase = new Case(val);
					}
					bool isTimeOut = false;
					CultureUtility.RunWithWebCulture(val, delegate
					{
						//IL_0044: Unknown result type (might be due to invalid IL or missing references)
						//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
						//IL_00e7: Expected I4, but got Unknown
						//IL_0104: Unknown result type (might be due to invalid IL or missing references)
						//IL_010a: Invalid comparison between Unknown and I4
						//IL_0091: Unknown result type (might be due to invalid IL or missing references)
						//IL_023f: Unknown result type (might be due to invalid IL or missing references)
						//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
						//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
						//IL_0302: Unknown result type (might be due to invalid IL or missing references)
						//IL_0309: Expected O, but got Unknown
						if (DateTime.UtcNow.Subtract(status.TimeCreated).TotalDays > 7.0)
						{
							isTimeOut = true;
							if (PendingDiscoveryStatus(status.Status))
							{
								status.Status = (DiscoveryStatus)7;
								status.ErrorMessage = string.Format(CultureInfo.InvariantCulture, Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationTimedOutErrorMsg), new object[1] { ((object)status.ActionType).ToString() });
							}
						}
						bool flag = false;
						if (discoveryCase.TryGetActionById(status.ActionId, out var item))
						{
							int num = (int)status.Status;
							bool flag2 = (bool)item[DlcFieldIds.EDiscoveryPreservationFiltered];
							if ((int)status.Status == 5 && flag2)
							{
								num = 4;
							}
							if (!Microsoft.Office.DocumentManagement.CommonUtility.TryParseInt(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out var value) || (value != num && num != 3))
							{
								ULS.SendTraceTag(124881u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Updating preservation action status (Action id: {0}) Case id: {1} Hold Id: {2} EDC: {3}. New Status: {4}", status.ActionId, status.CaseId, status.HoldId, status.DiscoveryConsoleId, num);
								item[DlcFieldIds.EDiscoveryPreservationStatus] = num;
								((SPItem)item).Update();
								int id = (int)item[DlcFieldIds.EDiscoverySourceId];
								if (discoveryCase.TryGetSourceById(id, out var source))
								{
									if (!discoveryCase.TryGetSourceGroupByHoldId(status.HoldId, out var sourceGroup))
									{
										sourceGroup = null;
									}
									source.UpdateLogAndPreservationStatus(sourceGroup, status.ActionType, (DiscoveryStatus)num, status.ErrorMessage);
									EdiscoveryHoldUpdateLog val2 = new EdiscoveryHoldUpdateLog((site.SiteSubscription != null) ? site.SiteSubscription.Id.Id : Guid.Empty, status.DiscoveryConsoleId, status.CaseId, status.HoldId, ((object)status.ActionType).ToString(), source.SourceType.ToString(), ((object)status.Status).ToString());
									SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val2);
								}
								else
								{
									ULS.SendTraceTag(124882u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Could not propagate preservation action status update (action id: {0}) for case {1} on EDC {2} to source", status.ActionId, status.CaseId, status.DiscoveryConsoleId);
								}
							}
							else
							{
								ULS.SendTraceTag(124883u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skipping status update for preservation action (action id: {0}) for case {1} on EDC {2} because the status has not changed.", status.ActionId, status.CaseId, status.DiscoveryConsoleId);
							}
							flag = !PendingDiscoveryStatus((DiscoveryStatus)num);
						}
						else
						{
							ULS.SendTraceTag(124884u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Ignoring status update for preservation action (action id: {0}) for case {1} on EDC {2} because the action can no longer be found (may have been deleted).", status.ActionId, status.CaseId, status.DiscoveryConsoleId);
							if (isTimeOut)
							{
								flag = true;
							}
						}
						if (flag)
						{
							actionsToClear.Add(status.ActionId);
							if (actionsToClear.Count == 100)
							{
								ULS.SendTraceTag(20726359u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Clearing {0} old actions for siteID {1}, siteUrl {2}", actionsToClear.Count, site.ID, site.Url);
								ClearProcessedDiscoveryActionStatuses(proxy, site, actionsToClear);
								actionsToClear.Clear();
							}
						}
					});
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(124885u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Skipping update of preservation action status on site that is not found in this farm.");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(124886u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to process update of preservation action status (action id: {0}) for case {1} on EDC {2}. Exception: {3}", status.ActionId, status.CaseId, status.DiscoveryConsoleId, ex2);
				}
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
			if (site != null)
			{
				ClearProcessedDiscoveryActionStatuses(proxy, site, actionsToClear);
				site.Dispose();
				site = null;
			}
		}
		try
		{
			DiscoveryActionStatus[] exchangeStatuses = allStatus.Where((DiscoveryActionStatus c) => !string.IsNullOrEmpty(c.HoldStatuses)).ToArray();
			ExchangeHoldSync(proxy, exchangeStatuses);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17437442u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Timer job hold retry: There is an exception when trying to fix hold mismatch between SP and EX. Exception {0}", ex3.ToString());
		}
	}

	private static void ExchangeHoldSync(SearchServiceApplicationProxy proxy, DiscoveryActionStatus[] exchangeStatuses)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected I4, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		Case obj = null;
		if (exchangeStatuses == null || exchangeStatuses.Length <= 0)
		{
			return;
		}
		ULS.SendTraceTag(17410178u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Timer job hold retry: Checking if there is any hold mismatch between SP and EX.");
		Array.Sort(exchangeStatuses, DiscoveryActionStatusSortByDiscoveryConsoleAndCaseId);
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		try
		{
			foreach (DiscoveryActionStatus val3 in exchangeStatuses)
			{
				try
				{
					if (dictionary.ContainsKey(val3.HoldId))
					{
						continue;
					}
					if (val2 != null && val2.ID != val3.CaseId)
					{
						val2.Dispose();
						val2 = null;
					}
					if (val != null && val.ID != val3.DiscoveryConsoleId)
					{
						val.Dispose();
						val = null;
					}
					if (val == null)
					{
						val = new SPSite(val3.DiscoveryConsoleId);
					}
					if (val2 == null)
					{
						val2 = val.OpenWeb(val3.CaseId);
						obj = new Case(val2);
					}
					Dictionary<string, DiscoveryStatus> sourceHoldStatuses = GetSourceHoldStatuses(obj, val3.HoldId);
					Dictionary<string, DiscoveryStatus> holdStatuses = GetHoldStatusesFromString(val3);
					ULS.SendTraceTag(17915979u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "There are {0} in SP and {1} in Exchange in HoldId: {2}, CaseId: {3}, EdiscoverId: {4}, Ediscovery Url {5}.", sourceHoldStatuses.Count, holdStatuses.Count, val3.HoldId, val3.CaseId, val3.DiscoveryConsoleId, val.Url);
					if (sourceHoldStatuses.Any((KeyValuePair<string, DiscoveryStatus> h) => ((int)h.Value == 5 || (int)h.Value == 4) && !holdStatuses.ContainsKey(h.Key)))
					{
						ULS.SendTraceTag(17410179u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "There is a mismatch between number of holds in SP and EX in HoldId: {0}, CaseId: {1}, EdiscoverId: {2}, Ediscovery Url {3}.", val3.HoldId, val3.CaseId, val3.DiscoveryConsoleId, val.Url);
						Dictionary<Guid, KeyValuePair<SPListItem, KeyValuePair<Source, DiscoveryAction>>> dictionary2 = new Dictionary<Guid, KeyValuePair<SPListItem, KeyValuePair<Source, DiscoveryAction>>>();
						if (obj.TryGetSourceGroupByHoldId(val3.HoldId, out var sourceGroup))
						{
							List<DiscoveryAction> list = new List<DiscoveryAction>();
							foreach (Source item2 in sourceGroup.Sources.Where((Source s) => s.IsMailbox))
							{
								SPListItem item;
								DiscoveryAction discoveryAction = sourceGroup.GetDiscoveryAction((DiscoveryActionType)0, item2, out item);
								dictionary2.Add(discoveryAction.ActionId, new KeyValuePair<SPListItem, KeyValuePair<Source, DiscoveryAction>>(item, new KeyValuePair<Source, DiscoveryAction>(item2, discoveryAction)));
								list.Add(discoveryAction);
							}
							DiscoveryActionStatus[] array = proxy.InvokeDiscoveryActions(val, list.ToArray());
							DiscoveryActionStatus[] array2 = array;
							foreach (DiscoveryActionStatus val4 in array2)
							{
								SPListItem key = dictionary2[val4.ActionId].Key;
								key[DlcFieldIds.EDiscoveryPreservationStatus] = (int)val4.Status;
								((SPItem)key).Update();
							}
						}
						else
						{
							ULS.SendTraceTag(17410180u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Timer job hold retry: Unable to find Source Group for HoldId: {0}", val3.HoldId);
						}
					}
					dictionary[val3.HoldId] = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17410181u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Timer job hold retry: Fail to process hold {0}. Exception {1}", val3.HoldId, ex);
				}
			}
		}
		finally
		{
			if (val2 != null)
			{
				val2.Dispose();
				val2 = null;
			}
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
		}
	}

	private static Dictionary<string, DiscoveryStatus> GetSourceHoldStatuses(Case ediscoveryCase, Guid holdId)
	{
		Dictionary<string, DiscoveryStatus> result = new Dictionary<string, DiscoveryStatus>();
		SourceGroup sgHold = null;
		ediscoveryCase.TryGetSourceGroupByHoldId(holdId, out sgHold);
		if (sgHold != null)
		{
			Dictionary<string, DiscoveryStatus> holdStatuses = new Dictionary<string, DiscoveryStatus>(StringComparer.InvariantCultureIgnoreCase);
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(ediscoveryCase.SourceInstanceList, GetHoldQuery(holdId), delegate(SPListItem item)
			{
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				int id = (int)item[DlcFieldIds.EDiscoverySourceId];
				if (ediscoveryCase.TryGetSourceById(id, out var source) && sgHold.Sources.Contains(source) && source.IsMailbox && !holdStatuses.ContainsKey(source.ContainerId) && Enum.TryParse<DiscoveryStatus>(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out DiscoveryStatus result2))
				{
					holdStatuses.Add(source.ContainerId, result2);
				}
			}, null);
			result = holdStatuses.Where((KeyValuePair<string, DiscoveryStatus> h) => (int)h.Value == 5 || (int)h.Value == 4).ToDictionary((KeyValuePair<string, DiscoveryStatus> c) => c.Key, (KeyValuePair<string, DiscoveryStatus> c) => c.Value);
		}
		return result;
	}

	private static Dictionary<string, DiscoveryStatus> GetHoldStatusesFromString(DiscoveryActionStatus actionStatus)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, DiscoveryStatus> dictionary = new Dictionary<string, DiscoveryStatus>(StringComparer.InvariantCultureIgnoreCase);
		if (actionStatus.HoldStatuses != null)
		{
			string[] array = actionStatus.HoldStatuses.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(new string[1] { "==" }, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length == 2)
				{
					dictionary.Add(array3[0], (DiscoveryStatus)Enum.Parse(typeof(DiscoveryStatus), array3[1], ignoreCase: true));
				}
			}
		}
		return dictionary;
	}

	private static SPQuery GetHoldQuery(Guid holdId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where><Eq><FieldRef ID=\"");
		stringBuilder.Append(DlcFieldIds.EDiscoveryHoldId);
		stringBuilder.Append("\"></FieldRef><Value Type=\"Guid\">");
		stringBuilder.Append(holdId);
		stringBuilder.Append("</Value></Eq></Where>");
		stringBuilder.Append(ContentIterator.ItemEnumerationOrderByIDDesc);
		stringBuilder.Append("</Query></View>");
		val.ViewXml = stringBuilder.ToString();
		return val;
	}

	private static bool PendingDiscoveryStatus(DiscoveryStatus status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)status != 2)
		{
			return (int)status == 3;
		}
		return true;
	}

	private static void ClearProcessedDiscoveryActionStatuses(SearchServiceApplicationProxy proxy, SPSite site, List<Guid> actionsToClear)
	{
		if (actionsToClear != null && actionsToClear.Count > 0)
		{
			ULS.SendTraceTag(124887u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Processed {0} preservation action status updates for EDC {1}.", actionsToClear.Count, site.ID);
			proxy.ClearDiscoveryActions(site, actionsToClear.ToArray());
			actionsToClear.Clear();
		}
	}

	private static DiscoveryActionStatus InitializeActionStatus(DiscoveryAction action, HoldStatus status, string errorMsg, DiscoveryActionType actionType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return DiscoveryActionStatus.FromDiscoveryAction((IDiscoveryAction)(object)action, (DiscoveryStatus)((status == HoldStatus.Failure) ? 7 : ((int)GetDiscoveryActionStatusForSuccessfulHoldSuccess(actionType))), errorMsg);
	}

	private static DiscoveryStatus GetDiscoveryActionStatusForSuccessfulHoldSuccess(DiscoveryActionType actionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		return (DiscoveryStatus)((int)actionType switch
		{
			0 => 5, 
			1 => 5, 
			_ => 1, 
		});
	}

	private static int DiscoveryActionStatusSortByDiscoveryConsoleAndCaseId(DiscoveryActionStatus status1, DiscoveryActionStatus status2)
	{
		if (status1 == null)
		{
			throw new ArgumentNullException("status1");
		}
		if (status2 == null)
		{
			throw new ArgumentNullException("status2");
		}
		int num = status1.DiscoveryConsoleId.CompareTo(status2.DiscoveryConsoleId);
		if (num == 0)
		{
			num = status1.CaseId.CompareTo(status2.CaseId);
		}
		return num;
	}

	private static Guid GetRawPartitionId(SPServiceApplicationProxy proxy, SPSite site)
	{
		Guid siteSubscriptionId = Guid.Empty;
		if (site.SiteSubscription != null)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id);
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId(proxy, siteSubscriptionId);
	}
}
