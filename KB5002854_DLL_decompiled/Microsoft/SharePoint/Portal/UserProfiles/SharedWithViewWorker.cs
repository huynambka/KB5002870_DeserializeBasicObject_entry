using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

public static class SharedWithViewWorker
{
	internal delegate int ComparerDelegate(IMergeable itemOne, IMergeable itemTwo);

	internal const int recentItemsCountLimit = 50;

	private const int C_MAX_RSIROWLIMIT = 450;

	private const uint C_MAX_ROWLIMIT = 50u;

	internal static readonly Guid AddDateTimeUTCFields = new Guid("{6D337ED7-8196-43CF-AC35-C12401A86BA7}");

	internal static readonly Guid ExcludeOneNotePages = new Guid("{B0C51B23-3191-4AA2-97D0-FD3A1F8385C3}");

	private static readonly Guid SwmClickThroughIdKillSwitch = new Guid("7F062A8A-C3DB-4E15-A5B8-2F43148D2938");

	private static Dictionary<string, IComparer<SharedWithMeViewListItem>> C_SharedWithMeComparers = new Dictionary<string, IComparer<SharedWithMeViewListItem>>
	{
		{
			"LastModifiedTimeAsc",
			SharedWithMeViewListItem.SortByModifiedDateAscending
		},
		{
			"LastModifiedTimeDesc",
			SharedWithMeViewListItem.SortByModifiedDateDescending
		},
		{
			"ModifiedByAsc",
			SharedWithMeViewListItem.SortByModifiedByAscending
		},
		{
			"ModifiedByDesc",
			SharedWithMeViewListItem.SortByModifiedByDescending
		},
		{
			"TitleAsc",
			SharedWithMeViewListItem.SortByTitleAscending
		},
		{
			"TitleDesc",
			SharedWithMeViewListItem.SortByTitleDescending
		},
		{
			"FilenameAsc",
			SharedWithMeViewListItem.SortByTitleAscending
		},
		{
			"FilenameDesc",
			SharedWithMeViewListItem.SortByTitleDescending
		},
		{
			"FileExtensionAsc",
			SharedWithMeViewListItem.SortByFileExtensionAscending
		},
		{
			"FileExtensionDesc",
			SharedWithMeViewListItem.SortByFileExtensionDescending
		}
	};

	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool isHighlightsView)
	{
		return GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, loginName, isHighlightsView, excludeFolders: false, excludeDocuments: false);
	}

	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool isHighlightsView, bool excludeFolders, bool excludeDocuments, bool includeCacheData, bool includeRSIData, int searchOffset)
	{
		return GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, loginName, isHighlightsView, excludeFolders, excludeDocuments);
	}

	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool isHighlightsView, bool excludeFolders, bool excludeDocuments)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_00a5: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(3281618u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithViewWorker.GetListDataScript: Started SharedWithMe monitoring scope");
		SPMonitoredScope val = new SPMonitoredScope("SharedWithMeViewWorker.GetListDataScript");
		try
		{
			List<SharedWithMeViewListItem> listItems = null;
			string errorMessage = string.Empty;
			int totalRows;
			try
			{
				if ((long)rowLimit > 50L)
				{
					throw new SPException("SharedWithViewWorker.GetListDataScript: requested rowLimit " + rowLimit + "is larger than allowed maximum of " + 50u);
				}
				string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
				listItems = GetSharedWithResultsAsListItems(searchSortFieldName, isAscendingSort, offset, rowLimit, out totalRows, loginName, isHighlightsView, excludeFolders, excludeDocuments);
			}
			catch (SearchServiceNotFoundException ex)
			{
				SearchServiceNotFoundException ex2 = ex;
				totalRows = 0;
				errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorSearchDisabledText", (string)null, SPContext.Current.Web.Language);
				ULS.SendTraceTag(1664413u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.GetListDataScript:Search service not found for Shared With Me view: " + ((object)ex2).ToString());
			}
			catch (Exception ex3)
			{
				totalRows = 0;
				errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorText", (string)null, SPContext.Current.Web.Language);
				ULS.SendTraceTag(1664414u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.GetListDataScript:Search query failed for Shared With Me view: " + ex3.ToString());
			}
			GenerateListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, stringWriter, listItems, totalRows, errorMessage);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringWriter.ToString();
	}

	internal static string GetGroupsSharedWithUsListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool excludeFolders, bool excludeDocuments, bool allowRSI, SPReliabilityMonitor monitor)
	{
		//IL_002e: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		List<SharedWithMeViewListItem> listItems = null;
		string errorMessage = string.Empty;
		int totalRows;
		try
		{
			listItems = GetGroupsSharedWithUsItems(sortFieldName, isAscendingSort, offset, rowLimit, loginName, excludeFolders, excludeDocuments, allowRSI, out totalRows);
		}
		catch (SearchServiceNotFoundException ex)
		{
			SearchServiceNotFoundException ex2 = ex;
			totalRows = 0;
			errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorSearchDisabledText", (string)null, SPContext.Current.Web.Language);
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7886976u), (Exception)(object)ex2);
		}
		catch (Exception ex3)
		{
			totalRows = 0;
			errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorText", (string)null, SPContext.Current.Web.Language);
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886978u), ex3);
		}
		GenerateListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, stringWriter, listItems, totalRows, errorMessage);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["offset"] = offset.ToString(CultureInfo.InvariantCulture);
		dictionary["totalRows"] = totalRows.ToString(CultureInfo.InvariantCulture);
		monitor.Success(dictionary);
		return stringWriter.ToString();
	}

	internal static List<SharedWithMeViewListItem> GetGroupsSharedWithUsItems(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool excludeFolders, bool excludeDocuments, bool allowRSI, out int totalRows, bool allowExternal = false, bool allowInaccessible = false)
	{
		//IL_0069: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((long)rowLimit > 50L)
			{
				throw new SPException("SharedWithViewWorker.GetGroupsSharedWithUsListDataScript: requested rowLimit " + rowLimit + "is larger than allowed maximum of " + 50u);
			}
			string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
			return GetSharedWithResultsAsListItems(searchSortFieldName, isAscendingSort, offset, rowLimit, out totalRows, loginName, isHighlightsView: false, excludeFolders, excludeDocuments, enableDynamicGroups: true, allowRSI, allowExternal, allowInaccessible);
		}
		catch (SearchServiceNotFoundException ex)
		{
			SearchServiceNotFoundException ex2 = ex;
			ULS.SendTraceTag(7886947u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "SharedWithViewWorker.GetGroupsSharedWithUsListDataScript:Search service not found: " + ((object)ex2).ToString());
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7886977u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "SharedWithViewWorker.GetGroupsSharedWithUsListDataScript:Search query failed: " + ex3.ToString());
			throw;
		}
	}

	private static void GenerateListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, StringWriter stringWriter, List<SharedWithMeViewListItem> listItems, int totalRows, string errorMessage)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			using (SharedWithMeViewListDataJsonWriter writer = new SharedWithMeViewListDataJsonWriter(webPartQualifier, stringWriter))
			{
				using (new SharedWithMeViewArrayJsonWriter(webPartQualifier, stringWriter))
				{
					if (listItems != null)
					{
						for (int i = 0; i < listItems.Count; i++)
						{
							SharedWithMeViewListItem sharedWithMeViewListItem = listItems[i];
							bool isFinalListItem = i == listItems.Count - 1;
							using SharedWithMeViewItemJsonWriter writer2 = new SharedWithMeViewItemJsonWriter(webPartQualifier, isFinalListItem, stringWriter);
							sharedWithMeViewListItem.Write(writer2);
						}
					}
				}
				if (listItems != null && listItems.Count > 0)
				{
					SharedWithMeViewListProperties sharedWithMeViewListProperties = new SharedWithMeViewListProperties();
					int num = offset + 1;
					int num2 = num + listItems.Count - 1;
					sharedWithMeViewListProperties.AddField("FirstRow", num.ToString(CultureInfo.InvariantCulture));
					sharedWithMeViewListProperties.AddField("LastRow", num2.ToString(CultureInfo.InvariantCulture));
					sharedWithMeViewListProperties.AddField("TotalRows", totalRows.ToString(CultureInfo.InvariantCulture));
					sharedWithMeViewListProperties.AddField("SortField", sortFieldName);
					sharedWithMeViewListProperties.AddField("SortDir", isAscendingSort ? "ascending" : "descending");
					if (num > 1)
					{
						sharedWithMeViewListProperties.AddField("PrevHref", Math.Max(0, offset - rowLimit).ToString(CultureInfo.InvariantCulture));
					}
					if (num2 < totalRows)
					{
						sharedWithMeViewListProperties.AddField("NextHref", (offset + rowLimit).ToString(CultureInfo.InvariantCulture));
					}
					sharedWithMeViewListProperties.Write(writer);
				}
			}
			SPServiceContext current = SPServiceContext.Current;
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
			Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(current);
			string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, rawPartitionID);
			stringWriter.WriteLine("sharedWithMeViewCtx.ListSchema.UserDispParam = \"accountName\";");
			stringWriter.WriteLine("sharedWithMeViewCtx.ListSchema.UserDispUrl = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(mySitePortalUrl + "Person.aspx") + "\";");
			stringWriter.WriteLine("sharedWithMeViewCtx.CurrentUserLoginName = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName) + "\";");
			if (!string.IsNullOrWhiteSpace(errorMessage))
			{
				stringWriter.WriteLine("sharedWithMeViewCtx.ErrorMsgDelayed = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "\";");
			}
			stringWriter.WriteLine("RenderListView(sharedWithMeViewCtx, sharedWithMeViewCtx.wpq);");
			stringWriter.WriteLine("if (typeof(ProcessImn) != \"undefined\"){imnCount = 0; bIMNOnloadAttached = false; ProcessImn();}");
			if (listItems == null)
			{
				stringWriter.WriteLine("\nvar errorMessage = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "';\nUpdateSharedWithMeErrorMessage(errorMessage);");
			}
			else
			{
				ULS.SendTraceTag(3281619u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithMeViewWorker.GenerateListDataScript: Successfully completed SharedWithMe monitoring scope");
			}
		}
	}

	public static string GetListData(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool isHighlightsView = false)
	{
		string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
		int totalRows;
		List<SharedWithMeViewListItem> searchResultsAsListItems = GetSearchResultsAsListItems(searchSortFieldName, isAscendingSort, offset, rowLimit, out totalRows, loginName, isHighlightsView);
		return ConvertListDataToJSON(searchResultsAsListItems);
	}

	private static string ConvertListDataToJSON(List<SharedWithMeViewListItem> listItems)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		SharedWithMeViewListItem sharedWithMeViewListItem = new SharedWithMeViewListItem();
		sharedWithMeViewListItem.AddFieldAsArray("Rows", (listItems == null) ? new SharedWithMeViewListItem[0] : listItems.ToArray());
		using (SharedWithMeViewItemJsonWriter writer = new SharedWithMeViewItemJsonWriter(string.Empty, isFinalListItem: true, stringWriter))
		{
			sharedWithMeViewListItem.Write(writer);
		}
		return stringWriter.ToString();
	}

	public static string GetSharedWithPersonData(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, string person, string documentLibrary, bool onlyDocuments)
	{
		string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
		ResultTableCollection results = ExecuteSharedWithPersonSearchQuery(searchSortFieldName, isAscendingSort, offset, rowLimit, loginName, person, documentLibrary, onlyDocuments);
		int totalRows;
		List<SharedWithMeViewListItem> listItems = ConvertSearchResultTableToListItems(results, out totalRows);
		return ConvertListDataToJSON(listItems);
	}

	public static string GetSharedWithPersonDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string userName, string person, string documentLibrary, bool onlyDocuments)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0063: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(4532097u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SharedWithViewWorker.GetSharedWithPersonDataScript: Started SharedWithView monitoring scope");
		SPMonitoredScope val = new SPMonitoredScope("SharedWithViewWorker.GetSharedWithPersonDataScript");
		try
		{
			List<SharedWithMeViewListItem> listItems = null;
			string errorMessage = string.Empty;
			int totalRows;
			try
			{
				string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
				ResultTableCollection results = ExecuteSharedWithPersonSearchQuery(searchSortFieldName, isAscendingSort, offset, rowLimit, userName, person, documentLibrary, onlyDocuments);
				listItems = ConvertSearchResultTableToListItems(results, out totalRows);
			}
			catch (SearchServiceNotFoundException ex)
			{
				SearchServiceNotFoundException ex2 = ex;
				totalRows = 0;
				errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorSearchDisabledText", (string)null, SPContext.Current.Web.Language);
				ULS.SendTraceTag(4532098u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.GetSharedWithPersonDataScript:Search service not found for Shared With Person view: " + ((object)ex2).ToString());
			}
			catch (Exception ex3)
			{
				totalRows = 0;
				errorMessage = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithMeErrorText", (string)null, SPContext.Current.Web.Language);
				ULS.SendTraceTag(4532099u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.GetSharedWithPersonDataScript:Search query failed for Shared With Person view: " + ex3.ToString());
			}
			GenerateListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, stringWriter, listItems, totalRows, errorMessage);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringWriter.ToString();
	}

	internal static string GetSearchSortFieldName(string sortFieldName)
	{
		return sortFieldName switch
		{
			"DocIcon" => "FileExtension", 
			"LinkFilename" => "Filename", 
			"Modified" => "LastModifiedTime", 
			"Editor" => "ModifiedBy", 
			"Author" => "Author", 
			_ => sortFieldName, 
		};
	}

	internal static IEnumerable<SharedWithMeDocument> GetSharedWithPersonResultsAsSharedWithMeDocs(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string currentUserLogin, string person)
	{
		string mySiteDocumentLibraryListUrl = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryListUrl(SPContext.Current.Web);
		string searchSortFieldName = GetSearchSortFieldName(sortFieldName);
		int totalRows = 0;
		ResultTableCollection results = ExecuteSharedWithPersonSearchQuery(searchSortFieldName, isAscendingSort, offset, rowLimit, currentUserLogin, person, mySiteDocumentLibraryListUrl, onlyDocuments: false);
		List<SharedWithMeViewListItem> listItems = ConvertSearchResultTableToListItems(results, out totalRows);
		return ConvertListItemsToSharedWithMeDocs(listItems, offset);
	}

	internal static IEnumerable<SharedWithMeDocument> GetSharedWithResultsAsSharedWithMeDocs(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, SPUser user, bool allowExternal = false, bool allowInaccessible = false, bool allowRSI = true, bool onlyReadFromIR = false)
	{
		if (user == null)
		{
			user = SPContext.Current.Web.CurrentUser;
		}
		int totalRows = 0;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMExcludeRSI))
		{
			string loginName = ((SPPrincipal)user).LoginName;
			bool allowTrackedItem = true;
			bool allowExternal2 = allowExternal;
			bool allowInaccessible2 = allowInaccessible;
			List<SharedWithMeViewListItem> sharedWithResultsAsListItems = GetSharedWithResultsAsListItems(sortFieldName, isAscendingSort, offset, rowLimit, out totalRows, loginName, isHighlightsView: false, excludeFolders: false, excludeDocuments: false, enableDynamicGroups: false, allowRSI, onlyReadFromIR, allowTrackedItem, allowExternal2, allowInaccessible2);
			return ConvertListItemsToSharedWithMeDocs(sharedWithResultsAsListItems, offset);
		}
		List<SharedWithMeViewListItem> sharedWithResultsAsListItems2 = GetSharedWithResultsAsListItems(sortFieldName, isAscendingSort, offset, rowLimit, out totalRows, ((SPPrincipal)user).LoginName, isHighlightsView: false, excludeFolders: false, excludeDocuments: false, enableDynamicGroups: false, allowRSI: true, onlyReadFromIR: false, allowTrackedItem: true, allowExternal, allowInaccessible);
		return ConvertListItemsToSharedWithMeDocs(sharedWithResultsAsListItems2, offset);
	}

	internal static IEnumerable<SharedWithMeDocument> ConvertListItemsToSharedWithMeDocs(List<SharedWithMeViewListItem> listItems, int offset)
	{
		SPMonitoredScope scope = new SPMonitoredScope("SharedWithMeViewWorker.ConvertListItemsToSharedWithMeDocs");
		try
		{
			bool convertDateTimeToUtc = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OnlyRetrieveItemReference);
			int itemCount = offset;
			foreach (SharedWithMeViewListItem item in listItems)
			{
				SharedWithMeDocument doc = new SharedWithMeDocument();
				foreach (string valueField in item.GetValueFields())
				{
					try
					{
						string value = item.GetValue(valueField);
						if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
						{
							SetDocField(doc, valueField, value);
						}
						else
						{
							SetDocField(doc, valueField, value, convertDateTimeToUtc);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23349056u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "Exception while converting value field {0}. Exception: {1}", valueField, ex);
						throw;
					}
				}
				foreach (string arrayField in item.GetArrayFields())
				{
					try
					{
						SharedWithMeViewListObject[] arrayValue = item.GetArrayValue(arrayField);
						SetDocField(doc, arrayField, arrayValue);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(23349057u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "Exception while converting array field {0}. Exception: {1}", arrayField, ex2);
						throw;
					}
				}
				int id;
				itemCount = (id = checked(itemCount + 1));
				doc.Id = id;
				yield return doc;
			}
		}
		finally
		{
			((IDisposable)scope)?.Dispose();
		}
	}

	internal static List<SharedWithMeViewListItem> GetSharedWithResultsAsListItems(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, out int totalRows, string userLoginName, bool isHighlightsView, bool excludeFolders, bool excludeDocuments, bool enableDynamicGroups = false, bool allowRSI = true, bool onlyReadFromIR = false, bool allowTrackedItem = false, bool allowExternal = false, bool allowInaccessible = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPScenarioId.SharePoint);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPComponentId.ItemReference);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPFeatureId.ItemReference_SWMViewWorker);
		IncomingRequestQosEvent val4 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPOperationId.ItemReference_SWMViewWorker_GetSharedWithResultsAsListItems), val, val2, val3, NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, userLoginName, SharedWithMeViewWorker.GetSiteSubscriptionIdOrDefault(), ULS.CorrelationGetVisibleID());
		bool flag = false;
		if (!excludeFolders && excludeDocuments)
		{
			flag = true;
		}
		uint startTag;
		uint successTag;
		uint unexpectedFailureTag;
		if (flag)
		{
			startTag = TaggingUtilities.ReserveTag(4997402u);
			successTag = TaggingUtilities.ReserveTag(4997406u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(9183581u);
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(4997403u);
			successTag = TaggingUtilities.ReserveTag(4997407u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(9183582u);
		}
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithViewWorker.GetSharedWithResultAsListItems", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
			SPMonitoredScope val5 = new SPMonitoredScope("SharedWithMeViewWorker.GetSharedWithResultsAsListItems");
			try
			{
				List<SharedWithMeViewListItem> list = null;
				List<SharedWithMeViewListItem> list2 = null;
				List<SharedWithMeViewListItem> list3 = null;
				List<SharedWithMeViewListItem> list4 = null;
				totalRows = 0;
				IRMigrationStatus iRMigrationStatus = null;
				try
				{
					if (ServerApplication.IsSPO && SPContext.Current != null && !enableDynamicGroups && !flag && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMIRMigration))
					{
						try
						{
							iRMigrationStatus = RunIRMigration(userLoginName);
						}
						catch (Exception ex)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(33646086u), ex);
						}
					}
					int totalRows2 = 0;
					try
					{
						if (!onlyReadFromIR && allowRSI)
						{
							list3 = GetRecentlySharedAsListItems(sortFieldName, isAscendingSort, 0, 51, out totalRows2, userLoginName, excludeFolders, excludeDocuments);
						}
					}
					catch (Exception ex2)
					{
						if (flag)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183583u), ex2);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5801884u), ex2);
						}
					}
					if (totalRows2 > 0)
					{
						SPReliabilityMonitorBase.WriteStartTag(5801885u, "SharedWithUserRSIList_RSIItemsExist", null, default(Guid), (SPLogType)0);
					}
					try
					{
						if (!onlyReadFromIR && allowRSI)
						{
							list4 = GetRecentlyRemovedAsListItems();
						}
					}
					catch (Exception ex3)
					{
						if (flag)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114306u), ex3);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114307u), ex3);
						}
					}
					int num = 0;
					if (list3 == null)
					{
						ULS.SendTraceTag(19703828u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "SharedWithViewWorker.GetSharedWithResultAsListItems - recentAddedItems is null.");
					}
					else
					{
						num = list3.Count;
					}
					int totalRows3 = 0;
					int offset2 = Math.Max(0, offset - num);
					int rowLimit2 = Math.Min(offset, num) + rowLimit;
					list2 = new List<SharedWithMeViewListItem>();
					try
					{
						if (!onlyReadFromIR)
						{
							list2 = GetSearchResultsAsListItems(sortFieldName, isAscendingSort, offset2, rowLimit2, out totalRows3, userLoginName, isHighlightsView, excludeFolders, excludeDocuments, enableDynamicGroups);
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(6689879u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker.GetSharedWithResultAsListItems - Get Search Results Items - Failed, exception: {0}", ex4);
						if (flag)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19429408u), ex4);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19429409u), ex4);
						}
					}
					int totalRows4 = 0;
					List<SharedWithMeViewListItem> list5 = new List<SharedWithMeViewListItem>();
					if (allowTrackedItem)
					{
						try
						{
							list5 = GetTrackedAsListItems(MapSortFieldToTrackedField(sortFieldName), isAscendingSort, 0, rowLimit2, out totalRows4, excludeFolders, excludeDocuments, allowExternal, allowInaccessible);
							ULS.SendTraceTag(22849697u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.GetSharedWithResultsAsListItems: Total items from trackedItems ={0}.", totalRows4);
						}
						catch (Exception ex5)
						{
							if (flag)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20760716u), ex5);
							}
							else
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20760717u), ex5);
							}
						}
					}
					int dupedRows = 0;
					int removedRows = 0;
					try
					{
						if (list3 == null)
						{
							list3 = new List<SharedWithMeViewListItem>();
						}
						if (list4 == null)
						{
							list4 = new List<SharedWithMeViewListItem>();
						}
						if (list2 == null)
						{
							list2 = new List<SharedWithMeViewListItem>();
						}
						if (list5 == null)
						{
							list5 = new List<SharedWithMeViewListItem>();
						}
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OnlyRetrieveItemReference))
						{
							list = list5;
						}
						else if (totalRows4 != 0)
						{
							List<IMergeable> source = MergeSortedRsiSearchTrackedItems(new List<IMergeable>(list3.ToArray()), new List<IMergeable>(list4.ToArray()), new List<IMergeable>(list2.ToArray()), new List<IMergeable>(list5.ToArray()), Math.Min(offset, num), rowLimit, sortFieldName, isAscendingSort, out dupedRows, out removedRows);
							list = source.Cast<SharedWithMeViewListItem>().ToList();
						}
						else
						{
							list = MergeAndSortRecentSharedAndSearchItems(list3, list4, list2, Math.Min(offset, num), rowLimit, sortFieldName, isAscendingSort, out dupedRows, out removedRows);
						}
						list?.ForEach(delegate(SharedWithMeViewListItem x)
						{
							x.AddField("SourceFlag", x.SWMSourceFlag.ToString());
						});
					}
					catch (Exception ex6)
					{
						if (flag)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114308u), ex6);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114309u), ex6);
						}
					}
					totalRows = num + totalRows3 - dupedRows;
					ULS.SendTraceTag(5801887u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.GetSharedWithResultsAsListItems: Total items from RSI List={0}. Returned items from RSI={1}. Total items from search={2}. Duplicates removed={3}. Items removed={4}", totalRows2.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture), totalRows3.ToString(CultureInfo.InvariantCulture), dupedRows.ToString(CultureInfo.InvariantCulture), removedRows.ToString(CultureInfo.InvariantCulture));
					((QosEventBase)val4).ErrorInfo = string.Format("Total={0}, RSI={1}, Search={2}, Duplicates={3}, removed={4}, trackedTotalRows={5}, IRMigrationStatus={6}, allowRSI={7}, allowTrackedItem={8}, allowExternal={9}, allowInaccessible={10}", totalRows, num, totalRows3, dupedRows, removedRows, totalRows4, (iRMigrationStatus == null) ? "" : iRMigrationStatus.ToString(), allowRSI, allowTrackedItem, allowExternal, allowInaccessible);
					((QosEventBase)val4).SetResult((QosErrorType)0, "Success", 0, (string)null);
				}
				catch (Exception ex7)
				{
					if (flag)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(4997404u), ex7);
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(4997405u), ex7);
					}
					((QosEventBase)val4).SetResult((QosErrorType)2, ex7.ToString(), 0, (string)null);
				}
				finally
				{
					SPLogger.LogEvent((object)val4, (SPLogLevel)4, "GetSharedWithResultsAsListItems", "d:\\dbs\\el\\zlt\\dev\\sps\\Portal\\OM\\Profile\\SharedWithMeViewWorker.cs", 1660);
				}
				sPReliabilityMonitor.Success();
				return list;
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
	}

	private static IRMigrationStatus RunIRMigration(string userLoginName)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		SPServiceContext context = SPServiceContext.GetContext(SPContext.Current.Site);
		UserProfile userProfile = ProfileLoader.GetProfileLoader(context).GetUserProfileManager().GetUserProfile(userLoginName);
		string url = userProfile.PersonalSite.Url;
		if (string.IsNullOrEmpty(url))
		{
			ULS.SendTraceTag(33646087u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.RunIRMigration: mySiteUrl is empty/null. userLoginName={0}, webId={1]", userLoginName, userProfile.PersonalSite.RootWeb.ID);
			return null;
		}
		if (NeedToTriggerMigration(userProfile.PersonalSite.RootWeb))
		{
			NullableEnum val = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPScenarioId.SharePoint);
			NullableEnum val2 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPComponentId.ItemReference);
			NullableEnum val3 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPFeatureId.ItemReference_MigrationJob);
			IncomingRequestQosEvent val4 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPOperationId.ItemReference_MigrationJob_StartMigration), val, val2, val3, NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, userLoginName, SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.SiteSubscription.Id), ULS.CorrelationGetVisibleID());
			try
			{
				StartIRMigration(userProfile.PersonalSite.RootWeb, userLoginName, url);
				((QosEventBase)val4).SetResult((QosErrorType)0, (string)null, 0, (string)null);
			}
			catch (Exception ex)
			{
				((QosEventBase)val4).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent((object)val4, (SPLogLevel)4, "RunIRMigration", "d:\\dbs\\el\\zlt\\dev\\sps\\Portal\\OM\\Profile\\SharedWithMeViewWorker.cs", 1715);
			}
		}
		return IRMigrationStatus.GetIRMigrationStatus(userProfile.PersonalSite.RootWeb);
	}

	public static void StartIRMigration(SPWeb web, string userLoginName, string mySiteUrl)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					AddIRMigrationWorkItem(web.Site, userLoginName, mySiteUrl);
					IRMigrationStatus iRMigrationStatus = IRMigrationStatus.GetIRMigrationStatus(val2);
					iRMigrationStatus.MigrationState = IRMigrationState.Started;
					iRMigrationStatus.MigrationStartDateTime = DateTime.UtcNow;
					iRMigrationStatus.Retries = 0;
					iRMigrationStatus.Update();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		ULS.SendTraceTag(33646088u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.StartIRMigration: Started IR Migration. userLoginName={0}, webId={1}", userLoginName, web.ID);
	}

	public static void AddIRMigrationWorkItem(SPSite site, string userLoginName, string mySiteUrl)
	{
		IRMigrationPayload iRMigrationPayload = new IRMigrationPayload();
		iRMigrationPayload.UserLoginName = userLoginName;
		iRMigrationPayload.MySiteUrl = mySiteUrl;
		IRMigrationPayload iRMigrationPayload2 = iRMigrationPayload;
		iRMigrationPayload2.Serialize();
	}

	private static bool NeedToTriggerMigration(SPWeb web)
	{
		IRMigrationStatus iRMigrationStatus = IRMigrationStatus.GetIRMigrationStatus(web);
		if (iRMigrationStatus != null)
		{
			if (iRMigrationStatus.MigrationState == IRMigrationState.Started && iRMigrationStatus.MigrationStartDateTime.AddHours(168.0) < DateTime.UtcNow)
			{
				ULS.SendTraceTag(33646089u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker.NeedToTriggerMigration: Migration status is stale, status={0}, startDateTime={1}", iRMigrationStatus.MigrationState, iRMigrationStatus.MigrationStartDateTime);
				return true;
			}
			if (iRMigrationStatus.MigrationState != IRMigrationState.NotStarted)
			{
				return iRMigrationStatus.MigrationState == IRMigrationState.Failed;
			}
			return true;
		}
		ULS.SendTraceTag(33646090u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker.NeedToTriggerMigration: GetIRMigrationStatus returned null migration state for web {0}", web.ID);
		return false;
	}

	private static List<SharedWithMeViewListItem> MergeAndSortRecentSharedAndSearchItems(List<SharedWithMeViewListItem> recentItems, List<SharedWithMeViewListItem> removedItems, List<SharedWithMeViewListItem> searchItems, int offset, int rowLimit, string sortFieldName, bool isAscendingSort, out int dupedRows, out int removedRows)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SharedWithMeViewWorker.MergeAndSortRecentSharedAndSearchItems");
		checked
		{
			try
			{
				dupedRows = 0;
				removedRows = 0;
				if (recentItems == null || recentItems.Count == 0)
				{
					if (searchItems != null)
					{
						if (removedItems != null)
						{
							removedRows = searchItems.Count;
							searchItems.RemoveAll(FindExistingItemInCollection(removedItems));
							removedRows -= searchItems.Count;
						}
						searchItems.RemoveRange(0, Math.Min(offset, searchItems.Count));
					}
					return searchItems;
				}
				if (searchItems == null || searchItems.Count == 0)
				{
					if (recentItems != null)
					{
						if (removedItems != null)
						{
							removedRows = recentItems.Count;
							recentItems.RemoveAll(FindExistingItemInCollection(removedItems));
							removedRows -= recentItems.Count;
						}
						recentItems.RemoveRange(0, Math.Min(offset, recentItems.Count));
					}
					return recentItems;
				}
				List<SharedWithMeViewListItem> list = new List<SharedWithMeViewListItem>();
				int num = 0;
				int num2 = 0;
				bool flag = false;
				try
				{
					if (string.IsNullOrWhiteSpace(sortFieldName) || list == null)
					{
						throw new ArgumentException("SharedWithViewWorker.MergeAndSortRecentSharedAndSearchItems: invalid input parameter");
					}
					IComparer<SharedWithMeViewListItem> value = null;
					string key = sortFieldName + (isAscendingSort ? "Asc" : "Desc");
					if (C_SharedWithMeComparers.TryGetValue(key, out value) && value != null)
					{
						while (list.Count < offset + rowLimit)
						{
							if (num2 >= recentItems.Count && num >= searchItems.Count)
							{
								break;
							}
							SharedWithMeViewListItem itemToAppend = null;
							if (num2 == 51 && !flag)
							{
								LogMonitorMsg(TaggingUtilities.ReserveTag(6297538u), "SharedWithViewWorker.MergeAndSortRecentSharedAndSearchItems - During merge the index pointer of RSI has moved to {0} where it should not exceed {1}. Consider increase recentItemsCountLimit to a higher value, but make sure it is below {2}.", ULSTraceLevel.High, num2, 50, 450);
								flag = true;
							}
							if (num2 >= recentItems.Count)
							{
								itemToAppend = searchItems[num];
								num++;
							}
							else if (num >= searchItems.Count)
							{
								itemToAppend = recentItems[num2];
								num2++;
							}
							else if (value.Compare(recentItems[num2], searchItems[num]) > 0)
							{
								itemToAppend = searchItems[num];
								num++;
							}
							else
							{
								itemToAppend = recentItems[num2];
								num2++;
							}
							SharedWithMeViewListItem sharedWithMeViewListItem = list.Find((SharedWithMeViewListItem x) => Guid.Parse(x.GetValue("UniqueId")) == Guid.Parse(itemToAppend.GetValue("UniqueId")) && Guid.Parse(x.GetValue("WebId")) == Guid.Parse(itemToAppend.GetValue("WebId")) && Guid.Parse(x.GetValue("SiteId")) == Guid.Parse(itemToAppend.GetValue("SiteId")));
							SharedWithMeViewListItem sharedWithMeViewListItem2 = null;
							if (removedItems != null)
							{
								sharedWithMeViewListItem2 = removedItems.Find((SharedWithMeViewListItem x) => Guid.Parse(x.GetValue("UniqueId")) == Guid.Parse(itemToAppend.GetValue("UniqueId")) && Guid.Parse(x.GetValue("WebId")) == Guid.Parse(itemToAppend.GetValue("WebId")) && Guid.Parse(x.GetValue("SiteId")) == Guid.Parse(itemToAppend.GetValue("SiteId")));
							}
							if (sharedWithMeViewListItem != null)
							{
								dupedRows++;
							}
							else if (sharedWithMeViewListItem2 != null)
							{
								removedRows++;
							}
							else
							{
								list.Add(itemToAppend);
							}
						}
						list.RemoveRange(0, Math.Min(offset, list.Count));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5801888u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.MergeAndSortRecentSharedAndSearchItems: error merging the SharedWithMeViewListItem, exception: {0}", ex);
					if (SPContext.Current != null)
					{
						throw;
					}
				}
				return list;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private static Predicate<SharedWithMeViewListItem> FindExistingItemInCollection(List<SharedWithMeViewListItem> removedItems)
	{
		return delegate(SharedWithMeViewListItem a)
		{
			try
			{
				foreach (SharedWithMeViewListItem removedItem in removedItems)
				{
					if (Guid.Parse(a.GetValue("UniqueId")) == Guid.Parse(removedItem.GetValue("UniqueId")) && Guid.Parse(a.GetValue("WebId")) == Guid.Parse(removedItem.GetValue("WebId")) && Guid.Parse(a.GetValue("SiteId")) == Guid.Parse(removedItem.GetValue("SiteId")))
					{
						return true;
					}
				}
				return false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17114310u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.FindExistingItems: Error finding existing items in collection, Exception: {0}", ex);
				throw;
			}
		};
	}

	private static void SortSharedWithMeList(string keyFieldName, bool isAscendingSort, ref List<SharedWithMeViewListItem> sortedList)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(keyFieldName) || sortedList == null)
			{
				throw new ArgumentException("SharedWithViewWorker.SortSharedWithMeList: invalid input parameter");
			}
			IComparer<SharedWithMeViewListItem> value = null;
			string key = keyFieldName + (isAscendingSort ? "Asc" : "Desc");
			if (C_SharedWithMeComparers.TryGetValue(key, out value) && value != null)
			{
				sortedList.Sort(value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4997409u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.SortSharedWithMeList: error sorting the SharedWithMeViewListItem, exception: {0}", ex);
		}
	}

	internal static List<SharedWithMeViewListItem> GetSearchResultsAsListItems(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, out int totalRows, string loginName, bool isHighlightsView, bool excludeFolders = false, bool excludeDocuments = false, bool enableDynamicGroups = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SharedWithMeViewWorker.GetSearchResultsAsListItems");
		List<SharedWithMeViewListItem> list;
		try
		{
			totalRows = 0;
			ResultTableCollection results = (isHighlightsView ? ExecuteSearchHighlightsQuery(offset, rowLimit, loginName) : ExecuteSearchQuery(sortFieldName, isAscendingSort, offset, rowLimit, loginName, excludeFolders, excludeDocuments, enableDynamicGroups));
			list = ConvertSearchResultTableToListItems(results, out totalRows);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		list.ForEach(delegate(SharedWithMeViewListItem x)
		{
			x.SWMSourceFlag = 2;
		});
		return list;
	}

	internal static List<SharedWithMeViewListItem> GetRecentlySharedAsListItems(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, out int totalRows, string loginName, bool excludeFolders = false, bool excludeDocuments = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0336: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SharedWithMeViewWorker.GetRecentlySharedAsListItems");
		checked
		{
			try
			{
				totalRows = 0;
				SPListItemCollection val2 = null;
				List<SharedWithMeViewListItem> sortedList = new List<SharedWithMeViewListItem>();
				GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
				try
				{
					SPList val4 = null;
					if (ServerApplication.IsSPO)
					{
						if (SPContext.Current == null || SPContext.Current.SiteSubscription == null)
						{
							LogMonitorMsg(TaggingUtilities.ReserveTag(5797596u), "SharedWithViewWorker.GetRecentlySharedAsListItems - SPContext.Current is null or SPContext.Current.SiteSubscription is null.", ULSTraceLevel.Unexpected);
							return sortedList;
						}
						try
						{
							val4 = SPTenantStore.LoadFromSiteSubscriptionId(SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.SiteSubscription.Id), false).TryGetList("Recently Shared Items");
						}
						catch (FileNotFoundException ex)
						{
							LogMonitorMsg(TaggingUtilities.ReserveTag(6099866u), "SharedWithViewWorker.GetRecentlySharedAsListItems: Tenant has no fundamental site so list couldn't be retrieved. Exception: {0}", ULSTraceLevel.Unexpected, ex);
						}
					}
					else
					{
						string text = null;
						try
						{
							text = ProfileLoader.GetProfileLoader(SPServiceContext.Current).GetUserProfileManager().MySiteHostUrl;
						}
						catch (Exception ex2)
						{
							LogMonitorMsg(TaggingUtilities.ReserveTag(16831450u), "SharedWithViewWorker.GetRecentlySharedAsListItems: Cannot retrieve MySiteHost url. Exception: {0}", ULSTraceLevel.Unexpected, ex2);
						}
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								SPSite val5 = new SPSite(text, SPUserToken.SystemAccount);
								val4 = val5.RootWeb.Lists.TryGetList("Recently Shared Items");
							}
							catch (Exception ex3)
							{
								LogMonitorMsg(TaggingUtilities.ReserveTag(16831451u), "SharedWithViewWorker.GetRecentlySharedAsListItems: Cannot retrieve RecentlySharedItems list from MySiteHost. Exception: {0}", ULSTraceLevel.Unexpected, ex3);
							}
						}
					}
					if (val4 == null)
					{
						ULS.SendTraceTag(5797597u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithViewWorker.GetRecentlySharedAsListItems: RecentlySharedItems list does not exist.");
					}
					else
					{
						SPUser byLoginNoThrow = val4.ParentWeb.SiteUsers.GetByLoginNoThrow(loginName);
						if (byLoginNoThrow != null)
						{
							string text2 = "Shared_x0020_With";
							string text3 = "Shared_x0020_Date";
							int num = -1;
							SPQuery val6 = new SPQuery();
							val6.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><In><FieldRef Name=\"{0}\" LookupId=\"TRUE\"/><Values><Value Type=\"Integer\">{1}</Value></Values></In><Gt><FieldRef Name=\"{2}\" /><Value Type=\"DateTime\"><Today OffsetDays=\"{3}\" /></Value></Gt></And></Where>", text2, ((SPMember)byLoginNoThrow).ID, text3, num.ToString());
							val6.ViewAttributes = "Scope=\"RecursiveAll\"";
							val2 = val4.GetItems(val6);
							if (val2 != null)
							{
								SPWeb web = SPContext.Current.Web;
								try
								{
									for (int i = 0; i < ((SPBaseCollection)val2).Count; i++)
									{
										try
										{
											string value = ((((SPItem)val2[i])["Prog Id"] == null) ? null : ((SPItem)val2[i])["Prog Id"].ToString());
											bool flag = ((SPItem)val2[i])["FileSystemObjectType"].ToString() == "Folder" && string.IsNullOrWhiteSpace(value);
											if ((!excludeFolders || !flag) && (!excludeDocuments || flag))
											{
												SharedWithMeViewListItem sharedWithMeViewListItem = new SharedWithMeViewListItem();
												SetSharedWithMeViewListItemValue(web, sharedWithMeViewListItem, val2[i]);
												sortedList.Add(sharedWithMeViewListItem);
											}
										}
										catch (Exception ex4)
										{
											LogMonitorMsg(TaggingUtilities.ReserveTag(5797598u), "SharedWithViewWorker.GetRecentlySharedAsListItems - Failed to convert RSI list item to SharedWithMeViewListItem. Exception: {0}", ULSTraceLevel.Unexpected, ex4);
										}
									}
									totalRows = sortedList.Count;
									SortSharedWithMeList(sortFieldName, isAscendingSort, ref sortedList);
									sortedList.RemoveRange(0, Math.Min(offset, sortedList.Count));
									if (sortedList.Count > rowLimit)
									{
										sortedList.RemoveRange(rowLimit, sortedList.Count - rowLimit);
									}
								}
								catch (SPQueryThrottledException ex5)
								{
									SPQueryThrottledException ex6 = ex5;
									ULS.SendTraceTag(19703829u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "SharedWithViewWorker.GetRecentlySharedAsListItems - MaxItemsPerThrottledOperation: {0}, Get Items: {1}", SPContext.Current.Web.Site.WebApplication.MaxItemsPerThrottledOperation, ex6);
									throw;
								}
							}
						}
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
				sortedList.ForEach(delegate(SharedWithMeViewListItem x)
				{
					x.SWMSourceFlag = 1;
				});
				return sortedList;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static List<SharedWithMeViewListItem> GetRecentlyRemovedAsListItems()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetRecentlyRemovedAsListItems", TaggingUtilities.ReserveTag(17114311u), TaggingUtilities.ReserveTag(17114312u), TaggingUtilities.ReserveTag(17114313u), (SPLogType)0);
		List<SharedWithMeViewListItem> list = new List<SharedWithMeViewListItem>();
		List<SharedWithMeRemovedItem> listOfRemovedItems = SharedWithMeRemovedItem.GetListOfRemovedItems(SPContext.Current.Web);
		for (int i = 0; i < listOfRemovedItems.Count; i = checked(i + 1))
		{
			SharedWithMeViewListItem sharedWithMeViewListItem = new SharedWithMeViewListItem();
			sharedWithMeViewListItem.AddField("SiteId", listOfRemovedItems[i].SiteId.ToString());
			sharedWithMeViewListItem.AddField("WebId", listOfRemovedItems[i].WebId.ToString());
			sharedWithMeViewListItem.AddField("UniqueId", listOfRemovedItems[i].UniqueId.ToString());
			list.Add(sharedWithMeViewListItem);
		}
		sPReliabilityMonitor.Success(new Dictionary<string, object> { { "RemovedItemCount", list.Count } });
		return list;
	}

	internal static List<SharedWithMeViewListItem> GetTrackedAsListItems(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, out int totalRows, bool excludeFolders, bool excludeDocuments, bool allowExternal, bool allowInaccessible)
	{
		totalRows = 0;
		List<SharedWithMeViewListItem> list = new List<SharedWithMeViewListItem>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetTrackedAsListItems", TaggingUtilities.ReserveTag(20760718u), TaggingUtilities.ReserveTag(20760719u), TaggingUtilities.ReserveTag(20760720u), (SPLogType)0))
		{
			List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
			foreach (Dictionary<string, object> item2 in list2)
			{
				if ((!excludeFolders || !string.Equals(item2["RemoteItemFileSystemObjectType"].ToString(), ((object)(SPFileSystemObjectType)1).ToString(), StringComparison.OrdinalIgnoreCase)) && (!excludeDocuments || !string.Equals(item2["RemoteItemFileSystemObjectType"].ToString(), ((object)(SPFileSystemObjectType)0).ToString(), StringComparison.OrdinalIgnoreCase)))
				{
					try
					{
						SharedWithMeViewListItem item = ConvertReferenceToSWMListItem(item2);
						list.Add(item);
					}
					catch (Exception ex)
					{
						object value = string.Empty;
						item2.TryGetValue("RemoteItemItemUniqueId", out value);
						ULS.SendTraceTag(36227024u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "SharedWithViewWorker.GetTrackedAsListItems: converting item with unique id, {0}. Exception : {1}", value.ToString(), ex.ToString());
					}
				}
			}
			totalRows = list.Count;
			sPReliabilityMonitor.Success(new Dictionary<string, object> { { "TrackedtemCount", list.Count } });
		}
		list.ForEach(delegate(SharedWithMeViewListItem x)
		{
			x.SWMSourceFlag = 4;
		});
		return list;
	}

	private static SharedWithMeViewListItem ConvertReferenceToSWMListItem(Dictionary<string, object> reference)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["Title"] = "Title";
		dictionary["FileLeafRef"] = "Title";
		dictionary["UniqueId"] = "RemoteItemItemUniqueId";
		dictionary["SiteId"] = "RemoteItemSiteId";
		dictionary["WebId"] = "RemoteItemWebId";
		dictionary["FileSystemObjectType"] = "RemoteItemFileSystemObjectType";
		dictionary["ListItemId"] = "RemoteItemItemId";
		dictionary["ID"] = "RemoteItemItemId";
		dictionary["Server_x0020_Relative_x0020_Url"] = "RemoteItemServerRelativeUrl";
		dictionary["ParentLink"] = "RemoteItemParentListViewUrl";
		dictionary["ServerRedirectedURL"] = "RemoteItemServerRedirectedUrl";
		dictionary["ServerRedirectedEmbedUrl"] = "RemoteItemServerRedirectedEmbedUrl";
		dictionary["ServerRedirectedPreviewUrl"] = "RemoteItemServerRedirectedPreviewUrl";
		dictionary["SiteUrl"] = "RemoteItemSiteUrl";
		dictionary["Prog Id"] = "RemoteItemProgId";
		dictionary["LinkingUrl"] = "RemoteItemLinkingUrl";
		dictionary["ListId"] = "RemoteItemListId";
		dictionary["WebUrl"] = "RemoteItemWebUrl";
		dictionary["ParentId"] = "RemoteItemParentUniqueId";
		dictionary["TenantName"] = "OwnerTenantName";
		dictionary["TenantId"] = "OwnerTenantId";
		dictionary["ChildCount"] = "ChildCount";
		dictionary["ItemSize"] = "RemoteItemSize";
		dictionary["WebTemplateId"] = "RemoteItemWebTemplateId";
		if (!SPKillSwitch.IsActivated(SwmClickThroughIdKillSwitch, "01/22/2018", "ClickThrough in SWM response"))
		{
			dictionary["ClickThroughId"] = "ClickThroughId";
		}
		SharedWithMeViewListItem sharedWithMeViewListItem = new SharedWithMeViewListItem();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (reference.ContainsKey(item.Value))
			{
				sharedWithMeViewListItem.AddField(item.Key, (reference[item.Value] == null) ? null : reference[item.Value].ToString());
				continue;
			}
			ULS.SendTraceTag(20760721u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "SharedWithViewWorker.ConverReferenceToSWMListItem: The dictionary of tracked item doesn't have the key, {0}", item.Value);
		}
		if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
		{
			DateTime? dateTime = reference["RemoteItemModifiedDateTime"] as DateTime?;
			AddDateTimeFieldToListItem("Modified", dateTime, sharedWithMeViewListItem);
			AddDateTimeUtcField(sharedWithMeViewListItem, dateTime, "ModifiedDateTimeUtc");
			if (reference.TryGetValue("RemoteItemCreatedDateTime", out var value))
			{
				DateTime? dateTime2 = value as DateTime?;
				AddDateTimeFieldToListItem("CreatedDateTime", dateTime2, sharedWithMeViewListItem);
				AddDateTimeUtcField(sharedWithMeViewListItem, dateTime2, "CreatedDateTimeUtc");
			}
		}
		else
		{
			AddDateTimeFieldToListItem("Modified", reference["RemoteItemModifiedDateTime"] as DateTime?, sharedWithMeViewListItem);
			if (reference.TryGetValue("RemoteItemCreatedDateTime", out var value2))
			{
				AddDateTimeFieldToListItem("CreatedDateTime", value2 as DateTime?, sharedWithMeViewListItem);
			}
		}
		AddDateTimeFieldToListItem("Shared_x0020_Date", reference["SWMSharedByDateTime"] as DateTime?, sharedWithMeViewListItem);
		AddModifierToListItem(reference, sharedWithMeViewListItem);
		PopulateSharedBy(reference, sharedWithMeViewListItem);
		sharedWithMeViewListItem.AddFieldAsArray("Author", GetUserObject(reference, "RemoteItemCreatorID", "RemoteItemCreatorDisplayName", "RemoteItemCreatorSipAddress"));
		string text = reference["RemoteItemPath"].ToString();
		if (DecodeSharedWithMeUrls())
		{
			text = SPHttpUtility.UrlPathDecode(text, true);
		}
		bool isFolder = string.Equals(sharedWithMeViewListItem.GetValue("FileSystemObjectType").ToString(), ((object)(SPFileSystemObjectType)1).ToString(), StringComparison.OrdinalIgnoreCase);
		string value3 = sharedWithMeViewListItem.GetValue("Prog Id");
		AddFileTypeFieldsToListItem(SPContext.Current.Web, sharedWithMeViewListItem, text, isFolder, value3);
		return sharedWithMeViewListItem;
	}

	private static bool IsCurrentUser(string loginName)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			return string.Equals(loginName, ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	private static bool ShouldHideSharedBy(SharedWithMeViewListObject sharedBy, DateTime? sharedDateTime)
	{
		string value = sharedBy.GetValue("loginName");
		if (!string.IsNullOrEmpty(value))
		{
			DateTime? dateTime = sharedDateTime;
			DateTime dateTime2 = new DateTime(2017, 7, 7);
			if (!dateTime.HasValue || !(dateTime.GetValueOrDefault() < dateTime2) || !IsCurrentUser(value))
			{
				return false;
			}
		}
		return true;
	}

	private static void PopulateSharedBy(Dictionary<string, object> reference, SharedWithMeViewListItem listItem)
	{
		if (reference.ContainsKey("SWMSharedById") && reference["SWMSharedById"] != null)
		{
			PopulateSharedBy(GetUserObject(reference, "SWMSharedById", "SWMSharedByDisplayName", "SWMSharedBySipAddress"), reference["SWMSharedByDateTime"] as DateTime?, listItem);
		}
		else if (reference.ContainsKey("SWMSharingInitiatorId") && reference["SWMSharingInitiatorId"] != null)
		{
			PopulateSharedBy(GetUserObject(reference, "SWMSharingInitiatorId", "SWMSharingInitiatorDisplayName", "SWMSharingInitiatorSipAddress"), reference["SWMSharingInitiatedDateTime"] as DateTime?, listItem);
		}
	}

	private static void PopulateSharedBy(SharedWithMeViewListObject[] sharedBy, DateTime? sharedDateTime, SharedWithMeViewListItem listItem)
	{
		if (sharedBy == null || sharedBy.Length < 1)
		{
			ULS.SendTraceTag(23737677u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithViewWorker.PopulateSharedBy: no SharedBy is specified.");
		}
		else if (!ShouldHideSharedBy(sharedBy[0], sharedDateTime))
		{
			listItem.AddFieldAsArray("SharedBy", sharedBy);
		}
		AddDateTimeFieldToListItem("SharedDateTime", sharedDateTime, listItem);
		if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
		{
			AddDateTimeUtcField(listItem, sharedDateTime, "SharedDateTimeUtc");
		}
	}

	private static void AddDateTimeFieldToListItem(string fieldName, DateTime? dateTime, SharedWithMeViewListItem listItem)
	{
		string value = null;
		if (dateTime.HasValue)
		{
			try
			{
				value = SPUtility.FormatDate(SPContext.Current.Web, dateTime.Value, (SPDateFormat)0);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22062027u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "SharedWithViewWorker.AddDateTimeFieldToListItem: failed to format the value of field '{0}'. Error: {1}", fieldName, ex);
			}
		}
		listItem.AddField(fieldName, value);
	}

	private static void AddModifierToListItem(Dictionary<string, object> reference, SharedWithMeViewListItem listItem)
	{
		listItem.AddFieldAsArray("Editor", GetUserObject(reference, "RemoteItemModifierID", "RemoteItemModifierDisplayName", "RemoteItemModifierSipAddress"));
	}

	private static SharedWithMeViewListObject[] GetUserObject(Dictionary<string, object> reference, string userLoginFieldName, string userDisplayFieldName, string sipAddressFieldName)
	{
		List<SharedWithMeViewListObject> list = new List<SharedWithMeViewListObject>();
		SharedWithMeViewListObject sharedWithMeViewListObject = new SharedWithMeViewListObject();
		sharedWithMeViewListObject.AddField("id", GetTrackedItemPropertyAsString(reference, userLoginFieldName));
		sharedWithMeViewListObject.AddField("value", GetTrackedItemPropertyAsString(reference, userDisplayFieldName));
		sharedWithMeViewListObject.AddField("title", GetTrackedItemPropertyAsString(reference, userDisplayFieldName));
		sharedWithMeViewListObject.AddField("loginName", GetTrackedItemPropertyAsString(reference, userLoginFieldName));
		sharedWithMeViewListObject.AddField("accountName", GetTrackedItemPropertyAsString(reference, userLoginFieldName));
		sharedWithMeViewListObject.AddField("email", GetTrackedItemPropertyAsString(reference, sipAddressFieldName));
		sharedWithMeViewListObject.AddField("sip", GetTrackedItemPropertyAsString(reference, sipAddressFieldName));
		list.Add(sharedWithMeViewListObject);
		return list.ToArray();
	}

	private static string GetTrackedItemPropertyAsString(Dictionary<string, object> trackedItem, string propertyName)
	{
		if (!trackedItem.TryGetValue(propertyName, out var value))
		{
			return null;
		}
		return value?.ToString();
	}

	private static void AddFieldToViewListItem(SharedWithMeViewListItem targetItem, string targetFieldName, string sourceFieldName, SPListItem sourceItem, SPWeb web)
	{
		try
		{
			switch (targetFieldName)
			{
			case "UniqueId":
			case "SiteId":
			case "WebId":
			case "ID":
			case "FileLeafRef":
			case "FileRef":
			case "ParentLink":
			case "ListItemId":
			case "ServerRedirectedURL":
			case "ServerRedirectedEmbedUrl":
			case "ServerRedirectedPreviewUrl":
			case "SiteUrl":
			case "Title":
				if (((SPItem)sourceItem)[sourceFieldName] != null)
				{
					targetItem.AddField(targetFieldName, ((SPItem)sourceItem)[sourceFieldName].ToString());
				}
				break;
			case "ListId":
				if (((SPItem)sourceItem)[sourceFieldName] != null)
				{
					string text4 = ((SPItem)sourceItem)[sourceFieldName].ToString();
					if (Guid.TryParse(text4, out var _))
					{
						targetItem.AddField(targetFieldName, text4);
						break;
					}
					ULS.SendTraceTag(22426262u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLib: Invalid ListId value. SharedWithViewWorker.AddFieldToViewListItem: 'ListId' value='{0}'.", ((SPItem)sourceItem)[sourceFieldName]);
				}
				break;
			case "Path":
				if (((SPItem)sourceItem)[sourceFieldName] != null)
				{
					string text = ((SPItem)sourceItem)[sourceFieldName].ToString();
					targetItem.AddField(targetFieldName, text);
					string text2 = Path.GetExtension(text);
					if (text2.StartsWith(".", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(1);
					}
					targetItem.AddField("File_x0020_Type", text2);
				}
				break;
			case "Modified":
				if (((SPItem)sourceItem)[sourceFieldName] != null)
				{
					if (!SPKillSwitch.IsActivated(new Guid("349D5362-6480-4568-84B4-108BB507F1B3"), "01/20/2016", "FixSharedWithMeSortingByModified") && SPContext.Current != null && SPContext.Current.Web != null)
					{
						web = SPContext.Current.Web;
					}
					DateTime dateTime = (DateTime)((SPItem)sourceItem)[sourceFieldName];
					ULS.SendTraceTag(20022299u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLib: SharedWithViewWorker.AddFieldToViewListItem: 'Modified' value='{0}'.", dateTime);
					targetItem.AddField(targetFieldName, SPUtility.FormatDate(web, dateTime, (SPDateFormat)0));
					targetItem.AddField("Modified.FriendlyDisplay", SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(web, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime), true));
					if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
					{
						AddDateTimeUtcField(targetItem, dateTime, "ModifiedDateTimeUtc");
					}
				}
				break;
			case "Editor":
			{
				string text3 = "SourceItemModifiedBy";
				string fieldValue = (string)((SPItem)sourceItem)[text3];
				SharedWithMeViewListObject[] userArrayFromFieldValue = GetUserArrayFromFieldValue(fieldValue);
				targetItem.AddFieldAsArray("Editor", userArrayFromFieldValue);
				break;
			}
			case "LinkingUrl":
				if (((SPItem)sourceItem)[sourceFieldName] != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithMeDurableLinks))
				{
					targetItem.AddField(targetFieldName, ((SPItem)sourceItem)[sourceFieldName].ToString());
				}
				break;
			}
		}
		catch (Exception ex)
		{
			LogMonitorMsg(TaggingUtilities.ReserveTag(5797599u), "SharedWithViewWorker.AddFieldToViewListItem - Failed to set field value for field {0}, exception: {1}", ULSTraceLevel.Unexpected, targetFieldName, ex);
		}
	}

	private static void AddThumbnailUrlsToViewListItem(SharedWithMeViewListItem targetItem, SPListItem sourceItem)
	{
	}

	private static void SetSharedWithMeViewListItemValue(SPWeb web, SharedWithMeViewListItem listItem, SPListItem rsiItem)
	{
		AddFieldToViewListItem(listItem, "ID", "Item Id", rsiItem, web);
		AddFieldToViewListItem(listItem, "SiteId", "SiteId", rsiItem, web);
		AddFieldToViewListItem(listItem, "WebId", "WebId", rsiItem, web);
		AddFieldToViewListItem(listItem, "ListId", "ListId", rsiItem, web);
		AddFieldToViewListItem(listItem, "UniqueId", "ItemUniqueId", rsiItem, web);
		AddFieldToViewListItem(listItem, "ParentLink", "Parent ListView Url", rsiItem, web);
		AddFieldToViewListItem(listItem, "ListItemId", "Item Id", rsiItem, web);
		AddFieldToViewListItem(listItem, "Modified", "Modified", rsiItem, web);
		AddFieldToViewListItem(listItem, "Editor", "Modified By", rsiItem, web);
		AddFieldToViewListItem(listItem, "ServerRedirectedURL", "Server Redirected Url", rsiItem, web);
		AddFieldToViewListItem(listItem, "ServerRedirectedEmbedUrl", "Server Redirected Embed Url", rsiItem, web);
		AddFieldToViewListItem(listItem, "ServerRedirectedPreviewUrl", "Server Redirected Preview Url", rsiItem, web);
		AddFieldToViewListItem(listItem, "SiteUrl", "Site Url", rsiItem, web);
		AddFieldToViewListItem(listItem, "Title", "Title", rsiItem, web);
		AddFieldToViewListItem(listItem, "FileLeafRef", "Title", rsiItem, web);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithMeDurableLinks))
		{
			AddFieldToViewListItem(listItem, "LinkingUrl", "LinkingUrl", rsiItem, web);
		}
		string progId = ((((SPItem)rsiItem)["Prog Id"] == null) ? null : ((SPItem)rsiItem)["Prog Id"].ToString());
		string text = ((SPItem)rsiItem)["RecentlySharedItemPath"].ToString();
		if (DecodeSharedWithMeUrls())
		{
			text = SPHttpUtility.UrlPathDecode(text, false);
		}
		AddFileTypeFieldsToListItem(web, listItem, text, ((SPItem)rsiItem)["FileSystemObjectType"].ToString() == "Folder", progId);
		listItem.AddField("PermMask", "0x0");
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailSharedWithMe) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailSearch))
		{
			AddThumbnailUrlsToViewListItem(listItem, rsiItem);
		}
	}

	private static List<SharedWithMeViewListItem> ConvertSearchResultTableToListItems(ResultTableCollection results, out int totalRows)
	{
		List<SharedWithMeViewListItem> list = new List<SharedWithMeViewListItem>();
		totalRows = 0;
		checked
		{
			if (results != null)
			{
				foreach (ResultTable item in results.Filter("TableType", KnownTableTypes.RelevantResults))
				{
					totalRows += item.TotalRows;
					foreach (DataRow row in item.Table.Rows)
					{
						SharedWithMeViewListItem sharedWithMeViewListItem = new SharedWithMeViewListItem();
						foreach (DataColumn column in item.Table.Columns)
						{
							string columnName = column.ColumnName;
							object searchFieldValue = row.ItemArray[column.Ordinal];
							if (columnName != "Path" && columnName != "DefaultEncodingUrl")
							{
								AddSearchFieldToListItem(sharedWithMeViewListItem, columnName, searchFieldValue);
							}
						}
						AddSearchResultFileTypeFieldsToListItem(SPContext.Current.Web, sharedWithMeViewListItem, row);
						sharedWithMeViewListItem.AddField("PermMask", "0x0");
						list.Add(sharedWithMeViewListItem);
					}
				}
			}
			return list;
		}
	}

	private static ResultTableCollection ExecuteSearchHighlightsQuery(int offset, int rowLimit, string loginName)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		loginName = GetEncodedLoginName(loginName);
		SPWeb web = SPContext.Current.Web;
		string text = (web.IsAppWeb ? web.NonHostHeaderUrl : web.Url);
		KeywordQuery val = new KeywordQuery(SPContext.Current.Site);
		try
		{
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "SharedWithUsersOWSUSER:\"{0}\" OR ( path:\"{1}\" AND IsDocument=1 )", new object[2] { loginName, text });
			((Query)val).ClientType = "GroupHighlights";
			((Query)val).Id = "GroupHighlightsView";
			SetCommonKeywordQueryProperties("Rank", isAscendingSort: false, offset, rowLimit, val);
			IExpFeatureDocViewRanking expFeature = VariantConfiguration.GetExpFeature<IExpFeatureDocViewRanking>(SPContext.Current, ExpFeatureId.HighlightsViewRanking, new KeyValuePair<string, string>[0]);
			if (string.IsNullOrEmpty(expFeature.RankingModelId))
			{
				((Query)val).RankingModelId = "D4AC6500-D1D0-48AA-86D4-8FE9A57A74AF";
			}
			else
			{
				((Query)val).RankingModelId = expFeature.RankingModelId;
			}
			ResultTableCollection result = null;
			SPMonitoredScope val2 = new SPMonitoredScope("SharedWithMeViewWorker.ExecuteSearchHighlightsQuery");
			try
			{
				SearchExecutor val3 = new SearchExecutor();
				ULS.SendTraceTag(19429410u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.ExecuteSearchHighlightsQuery: keywordQuery QueryText='<name>{0}</name>', ClientType='{1}', Id='{2}',RankingModelId='{3}', offset='{4}', rowLimit='{5}'", ((Query)val).QueryText, ((Query)val).ClientType, ((Query)val).Id, ((Query)val).RankingModelId, offset, rowLimit);
				ULS.SendTraceTag(19429411u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithMeViewWorker.ExecuteSearchHighlightsQuery REST API call: {0}/_api/search/query?querytext='{1}'&clienttype='{2}'&id='{3}'&rankingmodelid='{4}'&enablesorting=true&sortlist='Rank:descending'&offset={5}&rowlimit={6}", SPContext.Current.Site.Url, ((Query)val).QueryText, ((Query)val).ClientType, ((Query)val).Id, ((Query)val).RankingModelId, offset, rowLimit);
				result = val3.ExecuteQuery_Client((Query)(object)val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static ResultTableCollection ExecuteSearchQuery(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string loginName, bool excludeFolders = false, bool excludeDocuments = false, bool enableDynamicGroups = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		loginName = GetEncodedLoginName(loginName);
		KeywordQuery val = new KeywordQuery(SPContext.Current.Site);
		try
		{
			string empty = string.Empty;
			empty = (SPKillSwitch.IsActivated(ExcludeOneNotePages, "04/10/2018", "Exclude indexed OneNote pages from SWM query") ? ("SharedWithUsersOWSUSER:\"" + loginName + "\"") : ("SharedWithUsersOWSUSER:\"" + loginName + "\" AND NOT isOneNotePage:1"));
			if (excludeFolders || excludeDocuments)
			{
				empty += (excludeFolders ? " AND IsContainer=0  OR (IsContainer=1 AND ServerRedirectedURL:\"*http*\")" : string.Empty);
				empty += (excludeDocuments ? " AND IsContainer=1 AND (NOT ServerRedirectedURL:\"*http*\")" : string.Empty);
			}
			((Query)val).QueryText = empty;
			((Query)val).ClientType = "DocsSharedWithMe";
			((Query)val).Id = "SharedWithMeViewWebPart";
			if (enableDynamicGroups)
			{
				((Query)val).Properties["EnableDynamicGroups"] = true;
			}
			SetCommonKeywordQueryProperties(sortFieldName, isAscendingSort, offset, rowLimit, val);
			ResultTableCollection result = null;
			SPMonitoredScope val2 = new SPMonitoredScope("SharedWithMeViewWorker.ExecuteSearchQuery");
			try
			{
				SearchExecutor val3 = new SearchExecutor();
				ULS.SendTraceTag(19429440u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithViewWorker.ExecuteSearchQuery: keywordQuery QueryText='<name>{0}</name>', ClientType='{1}', Id='{2}', sortFieldName='{3}', isAscendingSort='{4}', offset='{5}', rowLimit='{6}'", ((Query)val).QueryText, ((Query)val).ClientType, ((Query)val).Id, sortFieldName, isAscendingSort, offset, rowLimit);
				ULS.SendTraceTag(19429441u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithMeViewWorker.ExecuteSearchQuery REST API call: {0}/_api/search/query?querytext='{1}'&clienttype='{2}'&id='{3}'&enablesorting=true&sortlist='{4}:{5}'&offset={6}&rowlimit={7}", SPContext.Current.Site.Url, ((Query)val).QueryText, ((Query)val).ClientType, ((Query)val).Id, sortFieldName, isAscendingSort ? "ascending" : "descending", offset, rowLimit);
				result = val3.ExecuteQuery_Client((Query)(object)val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static ResultTableCollection ExecuteSharedWithPersonSearchQuery(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string userName, string person, string documentLibrary, bool onlyDocuments)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(SPContext.Current.Site);
		try
		{
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "((Author=\"{0}\" SharedWithUsersOWSUser:\"{1}\") OR (Author=\"{1}\" SharedWithUsersOWSUser:\"{0}\") OR (SharedWithUsersOWSUser:\"{0}\" AND SharedWithUsersOWSUser:\"{1}\") OR (ModifiedBy=\"{1}\" SharedWithUsersOWSUser:\"{0}\") OR (ModifiedBy=\"{0}\" SharedWithUsersOWSUser:\"{1}\"){2}){3}", person, userName, (!string.IsNullOrWhiteSpace(documentLibrary)) ? string.Format(CultureInfo.InvariantCulture, " OR (Path:\"{0}\")", new object[1] { documentLibrary }) : string.Empty, onlyDocuments ? " AND IsDocument=1" : string.Empty);
			((Query)val).ClientType = "DocsSharedWithPerson";
			((Query)val).Id = "DocumentsWebPart";
			if (string.IsNullOrWhiteSpace(sortFieldName))
			{
				sortFieldName = "LastModifiedTime";
			}
			SetCommonKeywordQueryProperties(sortFieldName, isAscendingSort, offset, rowLimit, val);
			ResultTableCollection result = null;
			SPMonitoredScope val2 = new SPMonitoredScope("SharedWithMeViewWorker.ExecuteDocumentsSharedWithPersonSearchQuery");
			try
			{
				SearchExecutor val3 = new SearchExecutor();
				result = val3.ExecuteQuery_Client((Query)(object)val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GetEncodedLoginName(string loginName)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(loginName);
		return BitConverter.ToString(bytes).Replace("-", string.Empty);
	}

	internal static void SetCommonKeywordQueryProperties(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, KeywordQuery keywordQuery, bool forIRMigration = false)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!forIRMigration)
		{
			((Query)keywordQuery).Culture = SPContext.Current.Web.UICulture;
		}
		keywordQuery.TimeZone = GetUtcTimeZone();
		((Query)keywordQuery).StartRow = offset;
		((Query)keywordQuery).RowLimit = rowLimit;
		((Query)keywordQuery).ProcessBestBets = false;
		((Query)keywordQuery).BypassResultTypes = true;
		((Query)keywordQuery).EnableInterleaving = false;
		((Query)keywordQuery).EnableQueryRules = false;
		((Query)keywordQuery).EnableStemming = true;
		((Query)keywordQuery).TrimDuplicates = false;
		SortDirection val = (SortDirection)(!isAscendingSort);
		keywordQuery.SortList.Add(sortFieldName, val);
		keywordQuery.SelectProperties.Add("AuthorOWSUSER");
		keywordQuery.SelectProperties.Add("ContentTypeId");
		keywordQuery.SelectProperties.Add("IsMyDocuments");
		keywordQuery.SelectProperties.Add("LastModifiedTime");
		keywordQuery.SelectProperties.Add("ListID");
		keywordQuery.SelectProperties.Add("ListItemID");
		keywordQuery.SelectProperties.Add("EditorOWSUSER");
		keywordQuery.SelectProperties.Add("ServerRedirectedURL");
		keywordQuery.SelectProperties.Add("ServerRedirectedEmbedURL");
		keywordQuery.SelectProperties.Add("ServerRedirectedPreviewURL");
		keywordQuery.SelectProperties.Add("SiteID");
		keywordQuery.SelectProperties.Add("WebID");
		keywordQuery.SelectProperties.Add("UniqueID");
		keywordQuery.SelectProperties.Add("SPSiteURL");
		keywordQuery.SelectProperties.Add("Path");
		keywordQuery.SelectProperties.Add("DefaultEncodingUrl");
		keywordQuery.SelectProperties.Add("Title");
		keywordQuery.SelectProperties.Add("ParentLink");
		keywordQuery.SelectProperties.Add("IsContainer");
		keywordQuery.SelectProperties.Add("ProgID");
		if (forIRMigration)
		{
			keywordQuery.SelectProperties.Add("FileExtension");
			keywordQuery.SelectProperties.Add("Size");
			keywordQuery.SelectProperties.Add("Created");
		}
		keywordQuery.SelectProperties.Add("SiteTemplateId");
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithMeDurableLinks))
		{
			keywordQuery.SelectProperties.Add("LinkingUrl");
		}
	}

	private static SPTimeZone GetUtcTimeZone()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		SPTimeZone result = null;
		SPTimeZoneCollection globalTimeZones = SPRegionalSettings.GlobalTimeZones;
		if (globalTimeZones != null)
		{
			foreach (SPTimeZone item in (SPBaseCollection)globalTimeZones)
			{
				SPTimeZone val = item;
				if (val.ID == 2)
				{
					result = val;
					break;
				}
			}
		}
		return result;
	}

	private static void AddSearchFieldToListItem(SharedWithMeViewListItem listItem, string searchFieldName, object searchFieldValue)
	{
		//IL_0318: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		string text = searchFieldValue.ToString();
		switch (searchFieldName)
		{
		case "AuthorOWSUSER":
			try
			{
				SharedWithMeViewListObject[] userArrayFromFieldValue4 = GetUserArrayFromFieldValue(text);
				listItem.AddFieldAsArray("Author", userArrayFromFieldValue4);
				break;
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(18658306u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.AddSearchFieldToListItem:Exception adding author field : {0}", ex4.Message);
				break;
			}
		case "Author":
			try
			{
				SharedWithMeViewListObject[] userArrayFromFieldValue2 = GetUserArrayFromFieldValue(text);
				listItem.AddFieldAsArray("Author", userArrayFromFieldValue2);
				break;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(18658307u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.AddSearchFieldToListItem:Exception adding author field : {0}", ex.Message);
				break;
			}
		case "ContentTypeId":
			listItem.AddField("ContentTypeId", text);
			break;
		case "DocId":
			listItem.AddField("ID", text);
			break;
		case "IsMyDocuments":
			listItem.AddFieldAsBoolean("IsMyDocuments", text);
			break;
		case "ListID":
			listItem.AddField("ListId", text);
			break;
		case "ListItemID":
			listItem.AddField("ListItemId", text);
			break;
		case "LastModifiedTime":
			try
			{
				text = SPUtility.FormatDate(web, (DateTime)searchFieldValue, (SPDateFormat)0);
				listItem.AddField("Modified.FriendlyDisplay", SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(web, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime((DateTime)searchFieldValue), true));
				if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
				{
					AddDateTimeUtcField(listItem, (DateTime)searchFieldValue, "ModifiedDateTimeUtc");
				}
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(6342743u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.AddSearchFieldToListItem:Exception formatting date '" + ((DateTime)searchFieldValue/*cast due to .constrained prefix*/).ToString() + "': " + ((object)ex3).ToString());
			}
			ULS.SendTraceTag(20022300u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLib: SharedWithViewWorker.AddSearchFieldToListItem: 'Modified' value='{0}'.", text);
			listItem.AddField("Modified", text);
			break;
		case "EditorOWSUSER":
		{
			SharedWithMeViewListObject[] userArrayFromFieldValue3 = GetUserArrayFromFieldValue(text);
			listItem.AddFieldAsArray("Editor", userArrayFromFieldValue3);
			break;
		}
		case "Path":
		{
			string value2 = MakeServerRelativeUrl(text);
			string text2 = Path.GetExtension(text);
			if (text2.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(1);
			}
			listItem.AddField("FileRef", value2);
			listItem.AddField("File_x0020_Type", text2);
			listItem.AddField("Path", text);
			break;
		}
		case "ServerRedirectedURL":
			listItem.AddField("ServerRedirectedURL", text);
			break;
		case "ServerRedirectedEmbedURL":
			listItem.AddField("ServerRedirectedEmbedUrl", text);
			break;
		case "ServerRedirectedPreviewURL":
			listItem.AddField("ServerRedirectedPreviewUrl", text);
			break;
		case "SharedWithInternal":
		{
			SharedWithMeViewListObject[] userArrayFromFieldValue = GetUserArrayFromFieldValue(text);
			listItem.AddFieldAsArray("SharedWithInternal", userArrayFromFieldValue);
			break;
		}
		case "SiteID":
			listItem.AddField("SiteId", text);
			break;
		case "WebID":
			listItem.AddField("WebId", text);
			break;
		case "UniqueID":
			listItem.AddField("UniqueId", text);
			break;
		case "SPSiteURL":
		{
			string value = MakeServerRelativeUrl(text);
			listItem.AddField("SiteUrl", value);
			break;
		}
		case "Title":
			listItem.AddField("Title", SPHttpUtility.HtmlEncode(text));
			break;
		case "ParentLink":
			listItem.AddField("ParentLink", text);
			break;
		case "LinkingUrl":
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithMeDurableLinks))
			{
				listItem.AddField("LinkingUrl", text);
			}
			break;
		case "SiteTemplateId":
			listItem.AddField("WebTemplateId", text);
			break;
		case "ClickThroughId":
			if (!SPKillSwitch.IsActivated(SwmClickThroughIdKillSwitch, "01/22/2018", "ClickThrough in SWM response"))
			{
				listItem.AddField("ClickThroughId", text);
			}
			break;
		}
	}

	private static void AddDateTimeUtcField(SharedWithMeViewListItem listItem, DateTime? dateTimeUtc, string dateTimeFieldName)
	{
		if (dateTimeUtc.HasValue)
		{
			if (dateTimeUtc.Value.Kind == DateTimeKind.Local)
			{
				ULS.SendTraceTag(35447457u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "SharedWithViewWorker.AddUtcDateTimeField: Specified datetime is local time.");
			}
			string text = dateTimeUtc.Value.ToString("u", CultureInfo.InvariantCulture);
			listItem.AddField(dateTimeFieldName, text);
			ULS.SendTraceTag(35447458u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "SharedWithViewWorker.AddUtcDateTimeField: dateTimeAsString: {0}", text);
		}
	}

	private static DateTime ParseDateTimeUtcField(string fieldName, string fieldValue)
	{
		if (DateTime.TryParse(fieldValue, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result))
		{
			return result;
		}
		ULS.SendTraceTag(35447459u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "Failed to parse the value of field '{0}': {1}", fieldName, fieldValue);
		return DateTime.MinValue;
	}

	private static void SetDocField(SharedWithMeDocument doc, string fieldName, SharedWithMeViewListObject[] arrayValue)
	{
		switch (fieldName)
		{
		case "Author":
			doc.Authors = GetSharedWithMeDocUserFromUserArray(arrayValue);
			break;
		case "Editor":
			doc.Editors = GetSharedWithMeDocUserFromUserArray(arrayValue);
			break;
		case "SharedWithInternal":
			doc.SharedWithInternal = GetSharedWithMeDocUserFromUserArray(arrayValue);
			break;
		case "SharedBy":
			doc.SharedBy = GetSharedWithMeDocUserFromUserArray(arrayValue);
			break;
		}
	}

	private static void SetDocField(SharedWithMeDocument doc, string fieldName, string fieldValue, bool convertDateTimeToUtc = false)
	{
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		switch (fieldName)
		{
		case "ContentTypeId":
			doc.ContentTypeId = new SPContentTypeId(fieldValue);
			break;
		case "DocId":
			doc.DocId = fieldValue;
			break;
		case "FileLeafRef":
			doc.FileLeafRef = fieldValue;
			break;
		case "Path":
			doc.UrlPath = fieldValue;
			break;
		case "File_x0020_Type":
			doc.Extension = fieldValue;
			break;
		case "FSObjType":
			doc.IsContainer = fieldValue == "1";
			break;
		case "IsMyDocuments":
			doc.IsMyDocument = bool.Parse(fieldValue);
			break;
		case "ListId":
			doc.ListId = fieldValue;
			break;
		case "ListItemId":
			doc.ListItemId = fieldValue;
			break;
		case "Modified":
		{
			DateTime modified = ParseDateTimeField(fieldValue, convertDateTimeToUtc);
			doc.Modified = modified;
			break;
		}
		case "CreatedDateTime":
		{
			DateTime createdDateTime = ParseDateTimeField(fieldValue, convertDateTimeToUtc);
			doc.CreatedDateTime = createdDateTime;
			break;
		}
		case "FileRef":
			doc.FileRef = fieldValue;
			break;
		case "ServerRedirectedURL":
			doc.ServerRedirectedUrl = fieldValue;
			break;
		case "ServerRedirectedEmbedURL":
			doc.ServerRedirectedEmbedUrl = fieldValue;
			break;
		case "ServerRedirectedPreviewURL":
			doc.ServerRedirectedPreviewUrl = fieldValue;
			break;
		case "SiteId":
			doc.SiteId = fieldValue;
			break;
		case "WebId":
			doc.WebId = fieldValue;
			break;
		case "UniqueId":
			doc.UniqueId = fieldValue;
			break;
		case "SiteUrl":
			doc.SiteUrl = fieldValue;
			break;
		case "File_x0020_Type.progid":
			doc.ProgId = fieldValue;
			break;
		case "Title":
			doc.Title = fieldValue;
			break;
		case "ParentLink":
			doc.ParentLink = fieldValue;
			break;
		case "ParentId":
			doc.ParentId = fieldValue;
			break;
		case "TenantName":
			doc.TenantName = fieldValue;
			break;
		case "TenantId":
			doc.TenantId = fieldValue;
			break;
		case "ChildCount":
		{
			int result3 = 0;
			if (!string.IsNullOrEmpty(fieldValue) && !int.TryParse(fieldValue, out result3))
			{
				ULS.SendTraceTag(24965952u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Failed to parse ChildCount'{0}'", fieldValue);
			}
			doc.ChildCount = result3;
			break;
		}
		case "ItemSize":
		{
			double result2 = 0.0;
			if (!string.IsNullOrEmpty(fieldValue) && !double.TryParse(fieldValue, out result2))
			{
				ULS.SendTraceTag(24965953u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Failed to parse ItemSize'{0}'", fieldValue);
			}
			doc.ItemSize = result2;
			break;
		}
		case "WebTemplateId":
		{
			int? webTemplateId = null;
			if (!string.IsNullOrEmpty(fieldValue))
			{
				if (!int.TryParse(fieldValue, out var result) || !Enum.IsDefined(typeof(WebTemplate), result))
				{
					ULS.SendTraceTag(25274527u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Failed to parse WebTemplate ID '{0}'", fieldValue);
				}
				else
				{
					webTemplateId = result;
				}
			}
			doc.WebTemplateId = webTemplateId;
			break;
		}
		case "ClickThroughId":
			if (!SPKillSwitch.IsActivated(SwmClickThroughIdKillSwitch, "01/22/2018", "ClickThrough in SWM response"))
			{
				doc.ClickThroughId = fieldValue;
			}
			break;
		case "LinkingUrl":
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedWithMeDurableLinks))
			{
				doc.LinkingUrl = fieldValue;
			}
			break;
		case "SharedDateTime":
			try
			{
				doc.SharedDateTime = SPUtility.ParseDate(SPContext.Current.Web, fieldValue, (SPDateFormat)0, true);
				break;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22815570u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeViewWorker.SetDocField: failed to parse date '{0}'. Error: {1}", fieldValue, ex);
				break;
			}
		case "ModifiedDateTimeUtc":
			if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
			{
				doc.ModifiedDateTimeUTC = ParseDateTimeUtcField("ModifiedDateTimeUtc", fieldValue);
			}
			break;
		case "CreatedDateTimeUtc":
			if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
			{
				doc.CreatedDateTimeUTC = ParseDateTimeUtcField("CreatedDateTimeUtc", fieldValue);
			}
			break;
		case "SharedDateTimeUtc":
			if (!SPKillSwitch.IsActivated(AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
			{
				doc.SharedDateTimeUTC = ParseDateTimeUtcField("SharedDateTimeUtc", fieldValue);
			}
			break;
		}
	}

	private static DateTime ParseDateTimeField(string fieldValue, bool convertDateTimeToUtc)
	{
		//IL_0020: Expected O, but got Unknown
		Exception ex = null;
		DateTime result = default(DateTime);
		try
		{
			result = SPUtility.ParseDate(SPContext.Current.Web, fieldValue, (SPDateFormat)0, convertDateTimeToUtc);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ex = (Exception)(object)ex3;
		}
		catch (Exception ex4)
		{
			if (IsCriticalException(ex4) || SPKillSwitch.IsActivated(new Guid("349D5362-6480-4568-84B4-108BB507F1B3"), "01/20/2016", "FixSharedWithMeSortingByModified"))
			{
				throw;
			}
			ex = ex4;
		}
		if (ex != null)
		{
			result = DateTime.MinValue;
			ULS.SendTraceTag(6612549u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:SharedWithMeViewWorker.SetDocField:Exception formatting date '" + fieldValue + "': " + ex);
		}
		return result;
	}

	private static IEnumerable<SharedWithMeDocumentUser> GetSharedWithMeDocUserFromUserArray(SharedWithMeViewListObject[] userArray)
	{
		return userArray.Select((SharedWithMeViewListObject user) => new SharedWithMeDocumentUser(user.GetValue("title"), user.GetValue("loginName"), user.GetValue("sip")));
	}

	private static string MakeServerRelativeUrl(string decodedAbsoluteUrl)
	{
		string text;
		if (DecodeSharedWithMeUrls())
		{
			Uri uri = new Uri(SPHttpUtility.UrlPathEncode(decodedAbsoluteUrl, false));
			text = SPHttpUtility.UrlPathDecode(uri.PathAndQuery, true);
		}
		else
		{
			Uri uri2 = new Uri(decodedAbsoluteUrl);
			text = uri2.PathAndQuery;
		}
		if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, checked(text.Length - 1));
		}
		return text;
	}

	internal static SharedWithMeViewListObject[] GetUserArrayFromFieldValue(string fieldValue)
	{
		List<SharedWithMeViewListObject> list = new List<SharedWithMeViewListObject>();
		string text = ";#";
		string text2 = " | ";
		string[] array = fieldValue.Split(new string[1] { text }, StringSplitOptions.RemoveEmptyEntries);
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string value = "0";
				string[] array2 = array[i].Split(new string[1] { text2 }, StringSplitOptions.None);
				string text3 = string.Empty;
				string value2 = string.Empty;
				string text4 = string.Empty;
				if (array2.Length >= 3)
				{
					text3 = array2[0];
					value2 = array2[1];
					text4 = array2[2];
					string[] array3 = text4.Split(new string[1] { " " }, 2, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length == 2)
					{
						text4 = array3[1];
					}
				}
				string[] array4 = text3.Split(new string[2] { ";", "   " }, StringSplitOptions.None);
				if (array4.Length > 1)
				{
					text3 = array4[array4.Length - 1];
				}
				if (!string.IsNullOrWhiteSpace(value2))
				{
					SharedWithMeViewListObject sharedWithMeViewListObject = new SharedWithMeViewListObject();
					sharedWithMeViewListObject.AddField("id", value);
					sharedWithMeViewListObject.AddField("value", value2);
					sharedWithMeViewListObject.AddField("title", value2);
					sharedWithMeViewListObject.AddField("loginName", text4);
					sharedWithMeViewListObject.AddField("accountName", text4);
					sharedWithMeViewListObject.AddField("email", text3);
					sharedWithMeViewListObject.AddField("sip", text3);
					list.Add(sharedWithMeViewListObject);
				}
			}
			return list.ToArray();
		}
	}

	private static void AddSearchResultFileTypeFieldsToListItem(SPWeb web, SharedWithMeViewListItem listItem, DataRow resultsRow)
	{
		object obj = resultsRow["Path"];
		object obj2 = resultsRow["DefaultEncodingUrl"];
		object obj3 = resultsRow["IsContainer"];
		object obj4 = null;
		if (resultsRow.Table.Columns.Contains("ProgID"))
		{
			obj4 = resultsRow["ProgID"];
		}
		string empty = string.Empty;
		string progId = ((obj4 != null) ? obj4.ToString() : string.Empty);
		bool flag = obj3 != null && bool.Parse(obj3.ToString());
		empty = ((!flag) ? ((obj2 != null) ? HttpUtility.UrlDecode(obj2.ToString()) : string.Empty) : ((obj != null) ? obj.ToString() : string.Empty));
		listItem.AddField("FileLeafRef", Path.GetFileName(empty));
		AddFileTypeFieldsToListItem(web, listItem, empty, flag, progId);
	}

	private static void AddFileTypeFieldsToListItem(SPWeb web, SharedWithMeViewListItem listItem, string path, bool isFolder, string progId)
	{
		AddSearchFieldToListItem(listItem, "Path", path);
		if (isFolder && string.IsNullOrEmpty(progId))
		{
			listItem.AddField("FSObjType", "1");
			listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapall", string.Empty);
			listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon", string.Empty);
			listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapico", string.Empty);
			return;
		}
		listItem.AddField("FSObjType", "0");
		listItem.AddField("File_x0020_Type.url", "FALSE");
		if (string.IsNullOrEmpty(progId))
		{
			string text = Path.GetExtension(path);
			if (text.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
			}
			progId = SPUtility.HtmlTransProgID(text);
		}
		listItem.AddField("File_x0020_Type.progid", progId);
		listItem.AddField("File_x0020_Type.mapcon", progId);
		string fileName = Path.GetFileName(path);
		string text2 = SPUtility.MapToControl(web, fileName, progId);
		string text3 = SPUtility.MapToIcon(web, fileName, progId);
		listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapall", text3 + "|" + progId + "|" + text2);
		listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon", text2);
		listItem.AddField("HTML_x0020_File_x0020_Type.File_x0020_Type.mapico", text3);
	}

	private static void LogMonitorMsg(uint tag, string message, params object[] data)
	{
		SPReliabilityMonitorBase.WriteRawTag(tag);
		ULS.SendTraceTag(tag, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, message, data);
	}

	private static void LogMonitorMsg(uint tag, string message, ULSTraceLevel ulsLevel, params object[] data)
	{
		SPReliabilityMonitorBase.WriteRawTag(tag);
		ULS.SendTraceTag(tag, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ulsLevel, message, data);
	}

	internal static bool IsCriticalException(Exception exception)
	{
		Type type = exception.GetType();
		if (!type.Equals(typeof(StackOverflowException)) && !type.Equals(typeof(OutOfMemoryException)) && !type.Equals(typeof(InvalidProgramException)))
		{
			return type.Equals(typeof(ThreadAbortException));
		}
		return true;
	}

	private static List<IMergeable> MergeSortedRsiSearchTrackedItems(List<IMergeable> recentItems, List<IMergeable> removedItems, List<IMergeable> searchItems, List<IMergeable> trackedItems, int offset, int rowLimit, string sortFieldName, bool isAscendingSort, out int dupedRows, out int removedRows)
	{
		HashSet<string> removedKeySet = GetRemovedKeySet(removedItems);
		int num = MarkRemovedItems(recentItems, removedKeySet);
		int num2 = MarkRemovedItems(searchItems, removedKeySet);
		int num3 = MarkRemovedItems(trackedItems, removedKeySet);
		checked
		{
			removedRows = num + num2 + num3;
			Dictionary<string, IMergeable> uniqueDict = new Dictionary<string, IMergeable>();
			int num4 = MarkDupedItemsAndBuildUniqueSet(recentItems, uniqueDict);
			int num5 = MarkDupedItemsAndBuildUniqueSet(searchItems, uniqueDict);
			int num6 = MarkDupedItemsAndBuildUniqueSet(trackedItems, uniqueDict);
			dupedRows = num4 + num5 + num6;
			List<IMergeable> list = new List<IMergeable>();
			IComparer<SharedWithMeViewListItem> comparer = GetSharedWithMeViewListItemComparer(sortFieldName, isAscendingSort);
			ComparerDelegate comparerDelegate = (IMergeable i1, IMergeable i2) => comparer.Compare((SharedWithMeViewListItem)i1, (SharedWithMeViewListItem)i2);
			list = MergeList(recentItems, searchItems, offset + rowLimit, comparerDelegate);
			list = MergeList(list, trackedItems, offset + rowLimit, comparerDelegate);
			list.RemoveRange(0, offset);
			return list;
		}
	}

	internal static HashSet<string> GetRemovedKeySet(List<IMergeable> removedItems)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (removedItems != null && removedItems.Count != 0)
		{
			foreach (IMergeable removedItem in removedItems)
			{
				hashSet.Add(removedItem.GetCompositeKey());
			}
		}
		return hashSet;
	}

	internal static List<IMergeable> MergeList(List<IMergeable> listOne, List<IMergeable> listTwo, int rowLimit, ComparerDelegate comparerDelegate)
	{
		List<IMergeable> list = new List<IMergeable>();
		if ((listOne == null || listOne.Count == 0) && (listTwo == null || listTwo.Count == 0))
		{
			return list;
		}
		if (listOne == null || listOne.Count == 0)
		{
			return listTwo;
		}
		if (listTwo == null || listTwo.Count == 0)
		{
			return listOne;
		}
		int num = 0;
		int num2 = 0;
		checked
		{
			while (list.Count < rowLimit && (num < listOne.Count || num2 < listTwo.Count))
			{
				if (num < listOne.Count && listOne[num].ItemState != SWMListItemState.Normal)
				{
					num++;
				}
				else if (num2 < listTwo.Count && listTwo[num2].ItemState != SWMListItemState.Normal)
				{
					num2++;
				}
				else if (num >= listOne.Count)
				{
					list.Add(listTwo[num2++]);
				}
				else if (num2 >= listTwo.Count)
				{
					list.Add(listOne[num++]);
				}
				else if (comparerDelegate(listOne[num], listTwo[num2]) > 0)
				{
					list.Add(listTwo[num2++]);
				}
				else
				{
					list.Add(listOne[num++]);
				}
			}
			return list;
		}
	}

	internal static int MarkRemovedItems(List<IMergeable> list, HashSet<string> removedSet)
	{
		int num = 0;
		if (list != null && list.Count != 0 && removedSet != null && removedSet.Count != 0)
		{
			foreach (IMergeable item in list)
			{
				string compositeKey = item.GetCompositeKey();
				if (removedSet.Contains(compositeKey))
				{
					item.ItemState = SWMListItemState.Removed;
					num = checked(num + 1);
				}
			}
		}
		return num;
	}

	internal static int MarkDupedItemsAndBuildUniqueSet(List<IMergeable> list, Dictionary<string, IMergeable> uniqueDict)
	{
		int num = 0;
		if (list != null && list.Count != 0)
		{
			foreach (IMergeable item in list)
			{
				if (item.ItemState != SWMListItemState.Normal)
				{
					continue;
				}
				string compositeKey = item.GetCompositeKey();
				if (uniqueDict.ContainsKey(compositeKey))
				{
					IMergeable mergeable = uniqueDict[compositeKey];
					if (DateTime.Compare(item.ActionDateTime, mergeable.ActionDateTime) <= 0)
					{
						item.ItemState = SWMListItemState.Duplicate;
						mergeable.MergeFields(item);
					}
					else
					{
						uniqueDict[compositeKey] = item;
						mergeable.ItemState = SWMListItemState.Duplicate;
						item.MergeFields(mergeable);
					}
					num = checked(num + 1);
				}
				else
				{
					uniqueDict.Add(compositeKey, item);
				}
			}
		}
		return num;
	}

	private static IComparer<SharedWithMeViewListItem> GetSharedWithMeViewListItemComparer(string sortFieldName, bool isAscendingSort)
	{
		IComparer<SharedWithMeViewListItem> value = null;
		string key = sortFieldName + (isAscendingSort ? "Asc" : "Desc");
		C_SharedWithMeComparers.TryGetValue(key, out value);
		return value;
	}

	internal static string MapSortFieldToTrackedField(string sortFieldName)
	{
		switch (sortFieldName)
		{
		case "LastModifiedTime":
			return "RemoteItemModifiedDateTime";
		case "ModifiedBy":
			return "RemoteItemModifierDisplayName";
		case "Title":
		case "Filename":
			return "Title";
		case "FileExtension":
			return "RemoteItemFileType";
		default:
			return sortFieldName;
		}
	}

	private static bool DecodeSharedWithMeUrls()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DecodeSharedWithMeUrls))
		{
			return true;
		}
		return false;
	}
}
