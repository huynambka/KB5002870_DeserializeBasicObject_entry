using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010BD RID: 4285
	internal static class SPClientSideCustomActions
	{
		// Token: 0x0600AC94 RID: 44180 RVA: 0x00456E50 File Offset: 0x00455050
		internal static string GetPageCustomActionsAsJson()
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore,
				NullValueHandling = NullValueHandling.Ignore
			};
			List<SPClientSideCustomActionElement> pageCustomActions = SPClientSideCustomActions.GetPageCustomActions();
			if (pageCustomActions != null)
			{
				return JsonConvert.SerializeObject(pageCustomActions, Formatting.None, jsonSerializerSettings);
			}
			return "[]";
		}

		// Token: 0x0600AC95 RID: 44181 RVA: 0x00456E8C File Offset: 0x0045508C
		internal static List<SPClientSideCustomActionElement> GetPageCustomActions()
		{
			List<SPClientSideCustomActionElement> list;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideCustomActions.GetPageCustomActions", TaggingUtilities.ReserveTag(22946641U), TaggingUtilities.ReserveTag(22946642U), TaggingUtilities.ReserveTag(22946643U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPClientSideCustomActions.GetPageCustomActions", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					try
					{
						if (SPContext.Current == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946644U), "SPContext.Current is null", null);
							list = null;
						}
						else
						{
							SPWeb web = SPContext.Current.Web;
							if (web == null)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946645U), "SPContext.Current.Web is null", null);
								list = null;
							}
							else
							{
								SPList list2 = SPContext.Current.List;
								SPListItem listItem = SPContext.Current.ListItem;
								SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
								if (availableProvider != null)
								{
									List<SPCustomActionElement> list3 = availableProvider.QueryForCustomActions(web, list2, null, "ClientSideExtension.ApplicationCustomizer", null);
									if (list3 != null && list3.Count > 0)
									{
										List<SPClientSideCustomActionElement> list4 = new List<SPClientSideCustomActionElement>(list3.Count);
										foreach (SPCustomActionElement spcustomActionElement in list3)
										{
											if (spcustomActionElement.ClientSideComponentId != Guid.Empty)
											{
												list4.Add(new SPClientSideCustomActionElement(spcustomActionElement));
											}
										}
										spreliabilityMonitor.Success(null);
										return list4;
									}
								}
								spreliabilityMonitor.Success(null);
								list = null;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22946646U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPClientSideCustomActions::GetPageCustomActions] encountered exception: {0}.", new object[] { ex });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22946647U), ex, null);
						list = null;
					}
				}
			}
			return list;
		}
	}
}
