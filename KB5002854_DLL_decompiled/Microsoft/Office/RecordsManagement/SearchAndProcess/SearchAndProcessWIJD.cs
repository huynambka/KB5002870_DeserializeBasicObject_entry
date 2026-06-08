using System;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[Guid("79592ea7-9eff-4e2f-b7a0-209380e804da")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchAndProcessWIJD : SPWorkItemJobDefinition
{
	internal class SearchAndProcessWorkItemCoreState : WorkItemTimerJobState
	{
		public string EmailStyles { get; set; }

		public SearchAndProcessWorkItemCoreState()
			: base(fetchWeb: true, fetchUser: true)
		{
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				EmailStyles = null;
			}
		}

		protected override void OnWebChanged(SPWorkItem wi)
		{
			base.OnWebChanged(wi);
			EmailStyles = Utility.LoadEmailStyles(SPUtility.GetVersionedGenericSetupPath("Template\\Features\\SearchAndProcess", base.Web.Site.CompatibilityLevel) + "\\searchandprocessemailstyles.htm", "core", base.Web.Language);
		}
	}

	private class SearchAndProcessWorkItemState : SearchAndProcessWorkItemCoreState
	{
		public ISearchProvider SearchProvider { get; set; }

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				SearchProvider = null;
			}
		}

		protected override void OnSiteChanged(SPWorkItem wi)
		{
			base.OnSiteChanged(wi);
			SearchProvider = SearchAndProcessUtilities.GetSearchEngine(base.Site);
		}
	}

	internal const string JobName = "SearchAndProcess";

	private static PerfmonManager perfmonManager;

	private static object lockObject = new object();

	private SearchAndProcessWorkItemState m_timerJobState;

	public override bool EnableBackup => true;

	public static Guid SearchAndProcessWIType => new Guid("20388e34-a26f-4be3-9c95-0e0ac440a851");

	public static string SearchAndProcessJobName => "SearchAndProcess";

	internal static PerfmonManager PerfmonManager
	{
		get
		{
			if (perfmonManager == null)
			{
				lock (lockObject)
				{
					if (perfmonManager == null)
					{
						perfmonManager = new PerfmonManager(POID.DLCInstance_Obj);
					}
				}
			}
			return perfmonManager;
		}
	}

	public static string SearchAndProcessTitle => Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Title);

	public override string DisplayName => SearchAndProcessTitle;

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcessDescription);

	public SearchAndProcessWIJD()
	{
	}

	public SearchAndProcessWIJD(SPWebApplication webApplication)
		: base(SearchAndProcessJobName, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return SearchAndProcessWIType;
	}

	public override void Execute(SPJobState jobState)
	{
		DateTime now = DateTime.Now;
		ULS.SendTraceTag(943290213u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "'Search and Process' Timer Job has started", null);
		m_timerJobState = new SearchAndProcessWorkItemState();
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcHoldSrchProcFailed_s.Send(ex.ToString());
		}
		finally
		{
			m_timerJobState.Dispose();
			m_timerJobState = null;
		}
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(946745706u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "'Search and process' Timer Job has finished.\nTime Spent: {0}", now2.Subtract(now).ToString());
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem wi, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility("SearchAndProcess", jobState);
		return timerJobUtility.ProcessWorkItem(workItems, wi, m_timerJobState, delegate(SPWorkItem _wi, WorkItemTimerJobState _timerJobState)
		{
			CultureUtility.RunWithWebCulture(_timerJobState.Web, delegate
			{
				ProcessWorkItemCore(_wi, (SearchAndProcessWorkItemState)_timerJobState);
			});
		});
	}

	private static void ProcessWorkItemCore(SPWorkItem wi, SearchAndProcessWorkItemState timerJobState)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		SPSite site = timerJobState.Site;
		SPWeb web = timerJobState.Web;
		SPUser user = timerJobState.User;
		ISearchProvider searchProvider = timerJobState.SearchProvider;
		string emailStyles = timerJobState.EmailStyles;
		bool flag = false;
		string text = null;
		string text2 = null;
		int num = PerfmonManager.PerfmonInstanceCreate(site.Url, site.ID);
		try
		{
			ULS.PerfmonInstanceSet(num, PCID.DlcSearchandProcessed_Total, 0L);
			ULS.PerfmonInstanceSet(num, PCID.DlcSearchandProcessedRate_RawFraction, 0L);
			SPMonitoredScope val = new SPMonitoredScope("Search and Process Job " + site.Url);
			try
			{
				Uri siteUri = new Uri(SPUrlUtility.CombineUrl(site.Url, "/"));
				string email = user.Email;
				SearchAndProcessItem searchAndProcessItem = SearchAndProcessItem.Deserialize(wi.TextPayload);
				string strSearchAndProcessStartTime = web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString(web.Locale);
				StringBuilder stringBuilder = EmailBodyHeaderStart(searchAndProcessItem, emailStyles, web);
				SearchParameters searchParameters = new SearchParameters();
				searchParameters.KeywordQuery = searchAndProcessItem.KeywordQuery;
				searchParameters.ContextualScopeUrl = searchAndProcessItem.ContextualScopeUrl;
				if (SPComplianceUtility.IsAppAuthSearchFlightEnabled(site))
				{
					ICredentials appAuthCredentials = SPComplianceUtility.GetAppAuthCredentials(site);
					searchParameters.Credentials = appAuthCredentials;
				}
				ISearchEnumerator searchEnumerator = null;
				try
				{
					searchEnumerator = searchProvider.PerformSearch(searchParameters, web);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1718367610u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "'Search and Process': Error occured during searching for keyword {0} at web {1}. Exception: {2}. StackTrace: {3}.", searchParameters.KeywordQuery, web.Url, ex.Message, ex.StackTrace);
					flag = true;
					text = ex.Message;
					text2 = ULS.CorrelationGetVisibleID().ToString();
				}
				IProcess processingObject = GetProcessingObject(searchAndProcessItem);
				IProcessAndSendEmail processAndSendEmail = processingObject as IProcessAndSendEmail;
				try
				{
					if (processingObject == null)
					{
						EmailBodyShortFinish(stringBuilder, 0, web, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_UnableToCallMethod), strSearchAndProcessStartTime);
						Utility.EmailBodyClose(stringBuilder, web);
						Utility.SendEmail(site.WebApplication, searchAndProcessItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_EmailSubject), stringBuilder.ToString(), bIsBodyHtml: true);
						return;
					}
					if (flag)
					{
						EmailBodyShortFinish(stringBuilder, 0, web, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_SearchError, text, text2), strSearchAndProcessStartTime);
						Utility.EmailBodyClose(stringBuilder, web);
						Utility.SendEmail(site.WebApplication, searchAndProcessItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_EmailSubject), stringBuilder.ToString(), bIsBodyHtml: true);
						return;
					}
					int num2 = 0;
					int num3 = 0;
					StringBuilder stringBuilder2 = null;
					StringBuilder stringBuilder3 = null;
					StringBuilder stringBuilder4 = null;
					SPExecutionTimeCounter monitor = val.GetMonitor<SPExecutionTimeCounter>();
					if (searchEnumerator != null)
					{
						while (searchEnumerator.MoveNext())
						{
							num2++;
							if (searchEnumerator.IsNull)
							{
								continue;
							}
							string text3 = string.Empty;
							SPWeb openedWeb = null;
							try
							{
								text3 = (string)searchEnumerator.Current;
								SPListItem listItemFromUrl = GetListItemFromUrl(site, siteUri, text3, out openedWeb);
								if (listItemFromUrl != null)
								{
									string text4 = listItemFromUrl.Name;
									if (string.IsNullOrEmpty(text4))
									{
										text4 = text3;
									}
									string strItem = "<A HREF='" + text3 + "'>" + text4 + "</A>";
									string strMessage = string.Empty;
									bool flag2 = false;
									string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_OK);
									try
									{
										flag2 = processingObject.ProcessItem(listItemFromUrl, searchAndProcessItem.MethodArgs, out strMessage);
										ULS.PerfmonInstanceIncrement(num, PCID.DlcSearchandProcessed_Total, 1L);
										ULS.PerfmonInstanceIncrement(num, PCID.DlcSearchandProcessedRate_RawFraction, 1L);
										ULS.PerfmonInstanceSet(num, PCID.DlcSearchandProcessedRate_RawFractionBase, (long)(monitor.ElapsedTime.TotalSeconds * 100.0));
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(1633760609u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "'Search and process' : Call to 'ProcessItem' method failed for item {0} with Exception : {1} StackTrace {2}", text3, ex2.Message, ex2.StackTrace);
										strMessage = ex2.Message;
									}
									num3++;
									if (num3 == 1)
									{
										if (processAndSendEmail != null)
										{
											processAndSendEmail.StartEmail(stringBuilder, searchAndProcessItem.MethodArgs);
										}
										else
										{
											stringBuilder2 = EmailBodyTableStart();
											stringBuilder3 = new StringBuilder();
											stringBuilder4 = new StringBuilder();
										}
									}
									StringBuilder sbEmailBodyTable = stringBuilder4;
									if (!flag2)
									{
										resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Error);
										sbEmailBodyTable = stringBuilder3;
									}
									if (processAndSendEmail == null)
									{
										EmailBodyTableAddRow(sbEmailBodyTable, strItem, resourceString, strMessage, num3 % 2);
									}
								}
								else
								{
									ULS.SendTraceTag(1633760610u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "'Search and process' : Unable to obtain SPListItem from URL : {0}", text3);
								}
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(1633760611u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "'Search and process' : Generic failure while processing item {0} with Exception : {1} StackTrace {2}", text3, ex3.Message, ex3.StackTrace);
							}
							finally
							{
								if (openedWeb != null)
								{
									openedWeb.Close();
									openedWeb = null;
								}
							}
						}
					}
					if (num2 == 0)
					{
						EmailBodyShortFinish(stringBuilder, 0, web, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_NoItems), strSearchAndProcessStartTime);
						processAndSendEmail?.EndEmail(stringBuilder, searchAndProcessItem.MethodArgs);
						Utility.EmailBodyClose(stringBuilder, web);
						Utility.SendEmail(site.WebApplication, searchAndProcessItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_EmailSubject), stringBuilder.ToString(), bIsBodyHtml: true);
						return;
					}
					if (num3 == 0)
					{
						EmailBodyShortFinish(stringBuilder, 0, web, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_NoItems), strSearchAndProcessStartTime);
						processAndSendEmail?.EndEmail(stringBuilder, searchAndProcessItem.MethodArgs);
						Utility.EmailBodyClose(stringBuilder, web);
						Utility.SendEmail(site.WebApplication, searchAndProcessItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_EmailSubject), stringBuilder.ToString(), bIsBodyHtml: true);
						return;
					}
					if (processAndSendEmail == null)
					{
						stringBuilder2.Append(stringBuilder3);
						stringBuilder2.Append(stringBuilder4);
						EmailBodyHeaderFinish(stringBuilder, num3, web, strSearchAndProcessStartTime);
						stringBuilder.Append(stringBuilder2.ToString());
						Utility.EmailBodyFrameEnd(stringBuilder);
					}
					else
					{
						EmailBodyHeaderFinish(stringBuilder, num3, web, strSearchAndProcessStartTime);
						processAndSendEmail.EndEmail(stringBuilder, searchAndProcessItem.MethodArgs);
					}
					Utility.EmailBodyClose(stringBuilder, web);
					Utility.SendEmail(site.WebApplication, searchAndProcessItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_EmailSubject), stringBuilder.ToString(), bIsBodyHtml: true);
				}
				finally
				{
					if (processingObject != null && processingObject is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			if (num != 0)
			{
				PerfmonManager.PerfmonInstanceClose(site.ID);
			}
		}
	}

	internal static SPListItem GetListItemFromUrl(SPSite site, Uri siteUri, string strItemUrl, out SPWeb openedWeb)
	{
		SPListItem val = null;
		Uri uri = new Uri(strItemUrl.Replace("+", "%2B"));
		string text = siteUri.MakeRelativeUri(uri).ToString();
		text = SPUrlUtility.CombineUrl(site.ServerRelativeUrl, text);
		text = HttpUtility.UrlDecode(text);
		openedWeb = site.OpenWeb(text, false);
		if (openedWeb != null)
		{
			val = GetListItemByParsingUrl(openedWeb, text);
			if (val == null)
			{
				val = openedWeb.GetListItem(text);
			}
		}
		return val;
	}

	private static SPListItem GetListItemByParsingUrl(SPWeb web, string strUrl)
	{
		SPListItem result = null;
		try
		{
			strUrl = strUrl.ToUpperInvariant();
			int num = strUrl.IndexOf("ID=", StringComparison.Ordinal);
			if (num != -1)
			{
				int num2 = num + 3;
				int num3 = strUrl.IndexOf("&", num2, StringComparison.Ordinal);
				string s = ((num3 != -1) ? strUrl.Substring(num2, num3 - num2) : strUrl.Substring(num2));
				int num4 = int.Parse(s, CultureInfo.InvariantCulture);
				if (num4 > 0)
				{
					SPList listFromUrl = web.GetListFromUrl(strUrl);
					result = listFromUrl.GetItemById(num4);
				}
			}
		}
		catch (Exception ex)
		{
			result = null;
			ULS.SendTraceTag(1633760612u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Error while trying to obtain list item from the Url. Error : {0} StackTrace : {1} ", ex.Message, ex.StackTrace);
		}
		return result;
	}

	private static IProcess GetProcessingObject(SearchAndProcessItem sapi)
	{
		return Utility.CreateInstanceOfType<IProcess>(sapi.AssemblyName, sapi.ClassName, fThrowOnError: false, fCacheInstances: false);
	}

	internal static StringBuilder EmailBodyHeaderStart(SearchAndProcessItem sapi, string strStyles, SPWeb web)
	{
		StringBuilder stringBuilder = Utility.EmailBodyStart(strStyles, web);
		Utility.AddEmailTitle(stringBuilder, sapi.DisplayName);
		Utility.EmailBodyFrameStart(stringBuilder);
		Utility.EmailBodyHeaderFrameStart(stringBuilder);
		string strFieldValue = "<A HREF='" + SPHttpUtility.HtmlEncode(sapi.ContextualScopeUrl) + "'>" + SPHttpUtility.HtmlEncode(sapi.ContextualScopeUrl) + "</A>";
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Site), strFieldValue);
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_SearchQuery), SPHttpUtility.HtmlEncode(sapi.KeywordQuery));
		return stringBuilder;
	}

	internal static void EmailBodyHeaderFinish(StringBuilder sbEmailBody, int cItemsProcessed, SPWeb web, string strSearchAndProcessStartTime)
	{
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_StartedAt), strSearchAndProcessStartTime);
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_CompletedAt), web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString());
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_ItemsProcessed), cItemsProcessed.ToString(CultureInfo.CurrentCulture));
		Utility.EmailBodyHeaderFrameEnd(sbEmailBody);
	}

	internal static void EmailBodyShortFinish(StringBuilder sbEmailBody, int cItemsProcessed, SPWeb web, string strMessage, string strSearchAndProcessStartTime)
	{
		EmailBodyHeaderFinish(sbEmailBody, cItemsProcessed, web, strSearchAndProcessStartTime);
		Utility.EmailBodyErrorMsg(sbEmailBody, strMessage);
		Utility.EmailBodyFrameEnd(sbEmailBody);
	}

	internal static StringBuilder EmailBodyTableStart()
	{
		StringBuilder stringBuilder = new StringBuilder();
		EmailBodyTableAddRow(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Items), Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Result), Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Message), 2);
		return stringBuilder;
	}

	internal static void EmailBodyTableAddRow(StringBuilder sbEmailBodyTable, string strItem, string strResult, string strMessage, int styleID)
	{
		string text;
		string text2;
		switch (styleID)
		{
		case 0:
			text = "vb";
			text2 = "digestlabel";
			break;
		case 1:
			text = "altvb";
			text2 = "altdigestlabel";
			break;
		case 2:
			text = "vh";
			text2 = "vh";
			break;
		default:
			text = "vh";
			text2 = "vh";
			break;
		}
		Utility.EmailBodyTableRowStart(sbEmailBodyTable);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=noheight", "&nbsp;");
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text2 + " colSpan=2", strItem);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text, strResult);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text, strMessage);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=noheight", "&nbsp;");
		Utility.EmailBodyTableRowEnd(sbEmailBodyTable);
	}
}
