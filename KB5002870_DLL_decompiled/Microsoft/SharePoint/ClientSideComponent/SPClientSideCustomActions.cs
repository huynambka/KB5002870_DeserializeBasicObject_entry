using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideCustomActions
{
	internal static string GetPageCustomActionsAsJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.DefaultValueHandling = (DefaultValueHandling)1;
		val.NullValueHandling = (NullValueHandling)1;
		JsonSerializerSettings val2 = val;
		List<SPClientSideCustomActionElement> pageCustomActions = GetPageCustomActions();
		if (pageCustomActions != null)
		{
			return JsonConvert.SerializeObject((object)pageCustomActions, (Formatting)0, val2);
		}
		return "[]";
	}

	internal static List<SPClientSideCustomActionElement> GetPageCustomActions()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideCustomActions.GetPageCustomActions", TaggingUtilities.ReserveTag(22946641u), TaggingUtilities.ReserveTag(22946642u), TaggingUtilities.ReserveTag(22946643u));
		using (new SPMonitoredScope("SPClientSideCustomActions.GetPageCustomActions", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			try
			{
				if (SPContext.Current == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946644u), "SPContext.Current is null");
					return null;
				}
				SPWeb web = SPContext.Current.Web;
				if (web == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946645u), "SPContext.Current.Web is null");
					return null;
				}
				SPList list = SPContext.Current.List;
				_ = SPContext.Current.ListItem;
				SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
				if (availableProvider != null)
				{
					List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(web, list, null, "ClientSideExtension.ApplicationCustomizer", null);
					if (list2 != null && list2.Count > 0)
					{
						List<SPClientSideCustomActionElement> list3 = new List<SPClientSideCustomActionElement>(list2.Count);
						foreach (SPCustomActionElement item in list2)
						{
							if (item.ClientSideComponentId != Guid.Empty)
							{
								list3.Add(new SPClientSideCustomActionElement(item));
							}
						}
						sPReliabilityMonitor.Success();
						return list3;
					}
				}
				sPReliabilityMonitor.Success();
				return null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22946646u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPClientSideCustomActions::GetPageCustomActions] encountered exception: {0}.", ex);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946647u), ex);
				return null;
			}
		}
	}
}
