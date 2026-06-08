using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

internal static class DiscoveryHelper
{
	internal enum FlightedFeatures
	{
		DisableSearchOnInitialLoad,
		DisableSearchOnRefinersChange,
		DisableSearchOnSourcesChange,
		DisableSearchOnSingleQueryExport,
		DisablePagingOnSearch,
		EnableSearchEverything,
		DisableGroupMembershipExpansion
	}

	private const string PropertyName_SharePoint_FileExtension = "FileExtension";

	private const string PropertyName_Exchange_Type = "Kind";

	private const string TemplateId_MultiSelectRefinement = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_MultiValue.js";

	private const string TemplateId_eDicoverySharePointRefinement = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoverySharePointRefinement.js";

	private const string TemplateId_eDicoveryExchangePointRefinement = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoveryExchangeRefinement.js";

	private const string TemplateId_Filter_eDiscoveryExchangeTypeRefinement = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoveryExchangeTypeRefinement.js";

	private const int MaxNumberRefinementOptions = 7;

	private const string ExchangeTotalCount = "Discovery_TotalItemCount";

	private const string ExchangeTotalSize = "Discovery_TotalItemSize";

	private const string SPAuthorFilter = " Author:\"{0}\" ";

	private const string SPStartDate = " LastModifiedTime>={0} ";

	private const string SPEndDate = " Created<={0} ";

	private const string SPAnd = " AND ";

	private const string SPOr = " OR ";

	private const string ExAuthorFilter = " From:\"{0}\" ";

	private const string ExStartDate = " Received>={0} ";

	private const string ExEndDate = " Received<={0} ";

	private const string ExDomainFilter = " (From:\"@{0}\" OR Recipients:\"@{0}\") ";

	private const string ExAnd = " AND ";

	private const string ExOr = " OR ";

	private const string DiscoverySearchClientType = "DiscoverySearch";

	internal const string EnableResultTableStackingPropertyName = "EnableStacking";

	private const string PropertyName_UserSpecified = "EDiscSpecifyProperty";

	internal const string TimeoutPropertyBagIndice = "Timeout";

	internal const int TimeoutValue = 600000;

	internal const string ActionProperty_Locale = "Locale";

	internal const string ActionProperty_CaseWebLanguague = "Language";

	internal const string ActionProperty_ItemHoldPeriod = "ItemHoldPeriod";

	internal const string ActionProperty_ItemHoldPeriodType = "ItemHoldPeriodType";

	internal const string ActionProperty_ItemHoldPeriodUseCreated = "ItemHoldPeriodUseCreated";

	private const string EntityDataKeyEmail = "Email";

	private const string EntityDataKeyDisplayName = "DisplayName";

	private const int DefaultPageSize = 20;

	private const int PageSizeWhenPagingIsDisabled = 200;

	private const string DiscoveryMaxPagizeOverrideProperty = "Discovery_Max_Page_Size_Override";

	internal const int KB_Size = 1024;

	internal const int MB_Size = 1048576;

	internal const int GB_Size = 1073741824;

	private const string KB_Name = "KB";

	private const string MB_Name = "MB";

	private const string GB_Name = "GB";

	private const string OverrideFlightingProperty = "Discovery_OverrideFlighting";

	private const string DisableSearchOnInitialLoadProperty = "Discovery_DisableSearchOnInitialLoad";

	private const string DisableSearchOnRefinersChangeProperty = "Discovery_DisableSearchOnRefinersChange";

	private const string DisableSearchOnSourcesChangeProperty = "Discovery_DisableSearchOnSourcesChange";

	private const string DisableSearchOnSingleQueryExportProperty = "Discovery_DisableSearchOnSingleQueryExport";

	private const string DisablePagingOnSearchProperty = "Discovery_DisablePagingOnSearch";

	private const string EnableSearchEverythingProperty = "Discovery_EnableSearchEverything";

	private const string DisableGroupMembershipExpansionProperty = "Discovery_DisableGroupMembershipExpansion";

	private const string CBSClientType = "ContentSearchEdiscoveryHelper";

	private const string OOBCBSClientTypePropertyName = "OOBCBSClientType";

	private const string GetRefinersListExceptionLogFormat = "DiscoveryHelper.GetRefinersList: Failed when deserializing with {0}";

	private static readonly Guid SizeRefinerUlongParseKillSwitch = new Guid("f74c2be7-9f59-4fdb-ba3f-6f97bcfadc87");

	private static RefinementConfiguration sharePointRefinementConfiguration;

	private static RefinementConfiguration exchangeRefinementConfiguration;

	private static JavaScriptSerializer deserializer;

	internal static Regex propertyConverter;

	internal static Regex multiPropertyConverter;

	internal static void PrepareDiscoverGlobalRefiners(RefinementScriptWebPart sharePointRefiner, RefinementScriptWebPart exchangeRefiner)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		bool hideApplyForMultiValueFilter = (sharePointRefiner.HideApplyForMultiValueFilter = IsFlightedFeatureEnabled(FlightedFeatures.DisableSearchOnRefinersChange));
		exchangeRefiner.HideApplyForMultiValueFilter = hideApplyForMultiValueFilter;
		sharePointRefiner.SelectedRefinementControlsJson = javaScriptSerializer.Serialize(sharePointRefinementConfiguration);
		exchangeRefiner.SelectedRefinementControlsJson = javaScriptSerializer.Serialize(exchangeRefinementConfiguration);
	}

	internal static void GetStatisticsFromResultsCollection(Dictionary<string, ResultTableCollection> resultDictionary, Guid spQueryId, Guid exQueryId, out int count, out ulong size)
	{
		count = 0;
		size = 0uL;
		if (resultDictionary == null)
		{
			return;
		}
		if (!spQueryId.Equals(Guid.Empty) && resultDictionary.ContainsKey(spQueryId.ToString()))
		{
			ResultTableCollection val = resultDictionary[spQueryId.ToString()];
			int num = 0;
			foreach (ResultTable item in val.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				num = (count = item.TotalRows);
			}
			if (num > 0)
			{
				bool flag = false;
				foreach (ResultTable item2 in val.Filter("TableType", KnownTableTypes.RefinementResults))
				{
					if (!item2.Table.Columns.Contains("RefinerName") || !item2.Table.Columns.Contains("Sum"))
					{
						continue;
					}
					foreach (DataRow resultRow in item2.ResultRows)
					{
						if (!(resultRow["RefinerName"].ToString() == "Size"))
						{
							continue;
						}
						int result2;
						if (!SPKillSwitch.IsActivated(SizeRefinerUlongParseKillSwitch, "4/5/2017", "SizeRefinerUsingUlong"))
						{
							string text = resultRow["Sum"].ToString();
							if (ulong.TryParse(text, out var result))
							{
								flag = true;
								size = result;
							}
							else
							{
								ULS.SendTraceTag(22401358u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Failed to parse Sum in Size refiner to ulong for value Sum = {0}", text);
							}
						}
						else if (int.TryParse(resultRow["Sum"].ToString(), out result2))
						{
							flag = true;
							size = (ulong)result2;
						}
						break;
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					size = 0uL;
				}
			}
			else
			{
				size = 0uL;
			}
		}
		if (exQueryId.Equals(Guid.Empty) || !resultDictionary.ContainsKey(exQueryId.ToString()))
		{
			return;
		}
		ResultTableCollection val2 = resultDictionary[exQueryId.ToString()];
		checked
		{
			using IEnumerator<ResultTable> enumerator4 = val2.Filter("TableType", KnownTableTypes.RelevantResults).GetEnumerator();
			if (!enumerator4.MoveNext())
			{
				return;
			}
			ResultTable current3 = enumerator4.Current;
			if (current3.Properties.ContainsKey("Discovery_TotalItemCount"))
			{
				int num2 = 0;
				num2 = unchecked((int)(((long)current3.Properties["Discovery_TotalItemCount"] >= int.MaxValue) ? int.MaxValue : ((long)current3.Properties["Discovery_TotalItemCount"])));
				try
				{
					count += num2;
				}
				catch (OverflowException)
				{
					count = int.MaxValue;
				}
			}
			if (current3.Properties.ContainsKey("Discovery_TotalItemSize"))
			{
				ulong num3 = 0uL;
				num3 = (((ulong)current3.Properties["Discovery_TotalItemSize"] >= ulong.MaxValue) ? ulong.MaxValue : ((ulong)current3.Properties["Discovery_TotalItemSize"]));
				try
				{
					size += num3;
					return;
				}
				catch (OverflowException)
				{
					size = ulong.MaxValue;
					return;
				}
			}
		}
	}

	private static string BuildFilterHelper(List<PickerEntity> authorFilter, DateTime startDate, DateTime endDate, string domainFilter, string authorProperty, string startDateProperty, string endDateProperty, string domainFilterProperty, string orClause, string andClause, CultureInfo searchCulture)
	{
		bool flag = authorFilter != null && authorFilter.Count > 0;
		bool flag2 = startDate != DateTime.MinValue;
		bool flag3 = endDate != DateTime.MinValue;
		StringBuilder filterBuilder = new StringBuilder();
		if (flag)
		{
			BuildAuthorFilter(authorFilter, authorProperty, orClause, ref filterBuilder);
		}
		if (flag && (flag2 || flag3))
		{
			filterBuilder.Append(andClause);
		}
		if (flag2)
		{
			filterBuilder.AppendFormat(startDateProperty, startDate.ToString("d", searchCulture));
		}
		if (flag2 && flag3)
		{
			filterBuilder.Append(andClause);
		}
		if (flag3)
		{
			filterBuilder.AppendFormat(endDateProperty, endDate.ToString("d", searchCulture));
		}
		if (!string.IsNullOrEmpty(domainFilter))
		{
			if (flag || flag2 || flag3)
			{
				filterBuilder.Append(andClause);
			}
			filterBuilder.AppendFormat(domainFilterProperty, domainFilter);
		}
		return filterBuilder.ToString();
	}

	private static void BuildAuthorFilter(List<PickerEntity> authorFilter, string authorProperty, string orClause, ref StringBuilder filterBuilder)
	{
		filterBuilder.Append("(");
		bool flag = true;
		foreach (PickerEntity item in authorFilter)
		{
			List<string> list = new List<string>(((item.EntityData != null) ? item.EntityData.Count : 0) + 1);
			list.Add(item.Key);
			if (" Author:\"{0}\" ".Equals(authorProperty, StringComparison.OrdinalIgnoreCase))
			{
				foreach (string key in item.EntityData.Keys)
				{
					string text = item.EntityData[key] as string;
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
			}
			foreach (string item2 in list)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					filterBuilder.Append(orClause);
				}
				filterBuilder.AppendFormat(authorProperty, item2);
			}
		}
		filterBuilder.Append(")");
	}

	internal static string BuildSPFilter(List<PickerEntity> authorFilter, DateTime startDate, DateTime endDate, CultureInfo searchCulture)
	{
		return BuildFilterHelper(authorFilter, startDate, endDate, string.Empty, " Author:\"{0}\" ", " LastModifiedTime>={0} ", " Created<={0} ", string.Empty, " OR ", " AND ", searchCulture);
	}

	internal static string BuildExFilter(List<PickerEntity> authorFilter, DateTime startDate, DateTime endDate, string domainFilter, CultureInfo searchCulture)
	{
		if (authorFilter != null)
		{
			foreach (PickerEntity item in authorFilter)
			{
				string text = item.EntityData["Email"] as string;
				if (string.IsNullOrEmpty(text))
				{
					text = item.EntityData["DisplayName"] as string;
				}
				if (!string.IsNullOrEmpty(text))
				{
					item.Key = text;
				}
			}
		}
		return BuildFilterHelper(authorFilter, startDate, endDate, domainFilter, " From:\"{0}\" ", " Received>={0} ", " Received<={0} ", " (From:\"@{0}\" OR Recipients:\"@{0}\") ", " OR ", " AND ", searchCulture);
	}

	internal static void AppendToRefinersList(string refinementsJson, ref List<string> refiners, bool useDisplayValue = false)
	{
		if (string.IsNullOrEmpty(refinementsJson))
		{
			return;
		}
		try
		{
			List<RefinementCategory> list = deserializer.Deserialize<List<RefinementCategory>>(refinementsJson);
			if (list == null)
			{
				return;
			}
			if (refiners == null)
			{
				refiners = new List<string>();
			}
			foreach (RefinementCategory item in list)
			{
				Match match = multiPropertyConverter.Match(((object)item).ToString());
				bool flag = match.Success && match.Groups.Count >= 4;
				bool flag2 = !flag;
				Match match2 = null;
				if (flag2)
				{
					match2 = propertyConverter.Match(((object)item).ToString());
					flag2 = match2.Success && match2.Groups.Count >= 2;
				}
				useDisplayValue = useDisplayValue && item.m != null && item.t.Length != 0 && item.m.Count != 0;
				StringBuilder stringBuilder = null;
				if (flag || flag2)
				{
					CaptureCollection captureCollection = (flag ? match.Groups[3].Captures : match2.Groups[1].Captures);
					List<string> refinerDisplayValues = new List<string>(captureCollection.Count);
					foreach (Capture item2 in captureCollection)
					{
						string value = item2.Value;
						if (useDisplayValue)
						{
							AppendRefinerTokenDisplayValue(value, item, ref refinerDisplayValues);
						}
						else
						{
							refinerDisplayValues.Add(value);
						}
					}
					stringBuilder = BuildKQLRefinement(item.n, refinerDisplayValues, item.o);
				}
				else
				{
					IEnumerable<string> enumerable = null;
					if (useDisplayValue)
					{
						List<string> refinerDisplayValues2 = new List<string>(item.t.Length);
						string[] t = item.t;
						foreach (string refinerToken in t)
						{
							AppendRefinerTokenDisplayValue(refinerToken, item, ref refinerDisplayValues2);
						}
						enumerable = refinerDisplayValues2;
					}
					else
					{
						enumerable = item.t;
					}
					stringBuilder = BuildKQLRefinement(item.n, enumerable, item.o);
				}
				if (stringBuilder != null)
				{
					refiners.Add(stringBuilder.ToString());
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2156749u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "DiscoveryHelper.GetRefinersList: Failed when deserializing with {0}", ex);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(2156750u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "DiscoveryHelper.GetRefinersList: Failed when deserializing with {0}", ex2);
		}
	}

	private static void AppendRefinerTokenDisplayValue(string refinerToken, RefinementCategory refiner, ref List<string> refinerDisplayValues)
	{
		string item = refinerToken;
		if (!string.IsNullOrEmpty(refinerToken) && refiner.m != null && refiner.m.ContainsKey(refinerToken) && !string.IsNullOrEmpty(refiner.m[refinerToken]))
		{
			item = refiner.m[refinerToken];
		}
		refinerDisplayValues.Add(item);
	}

	private static StringBuilder BuildKQLRefinement(string propertyName, IEnumerable<string> propertyValues, string operatorType)
	{
		StringBuilder stringBuilder = null;
		if (!string.IsNullOrEmpty(propertyName) && !string.IsNullOrEmpty(operatorType))
		{
			foreach (string propertyValue in propertyValues)
			{
				if (!string.IsNullOrEmpty(propertyValue))
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder("(");
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0} ", new object[1] { operatorType });
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { propertyName, propertyValue });
				}
			}
			stringBuilder?.Append(")");
		}
		return stringBuilder;
	}

	internal static void AppendToPropertiesList(string propertiesStr, ref List<string> properties)
	{
		if (!string.IsNullOrEmpty(propertiesStr))
		{
			if (properties == null)
			{
				properties = new List<string>();
			}
			properties.Add(propertiesStr);
		}
	}

	internal static List<PickerEntity> GetAuthorFilter(SPListItem item, SPWeb userWeb)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (item[DlcFieldIds.EDiscoveryAuthorId] != null)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			SPFieldUserValueCollection val = new SPFieldUserValueCollection(userWeb, item[DlcFieldIds.EDiscoveryAuthorId].ToString());
			if (((List<SPFieldUserValue>)(object)val).Count > 0)
			{
				foreach (SPFieldUserValue item2 in (List<SPFieldUserValue>)(object)val)
				{
					PickerEntity val2 = new PickerEntity();
					val2.Key = SPClaimProviderManager.Local.DecodeClaim(((SPPrincipal)item2.User).LoginName).Value;
					val2.EntityData["DisplayName"] = ((SPPrincipal)item2.User).Name;
					val2.EntityData["Email"] = item2.User.Email;
					list.Add(val2);
				}
				return list;
			}
		}
		return null;
	}

	internal static void SetAuthorFilter(SPListItem item, SPWeb userWeb, List<PickerEntity> authors)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPFieldUserValueCollection val = new SPFieldUserValueCollection();
		if (authors != null)
		{
			foreach (PickerEntity author in authors)
			{
				SPUser val2 = userWeb.EnsureUser(author.Key);
				SPFieldUserValue item2 = new SPFieldUserValue(userWeb, ((SPMember)val2).ID, ((SPPrincipal)val2).LoginName);
				((List<SPFieldUserValue>)(object)val).Add(item2);
			}
		}
		item[DlcFieldIds.EDiscoveryAuthorId] = val;
	}

	internal static Control FindControlRecursive(ControlCollection ctrls, string id)
	{
		foreach (Control ctrl in ctrls)
		{
			if (ctrl.HasControls())
			{
				Control control2 = ctrl.FindControl(id);
				if (control2 == null)
				{
					control2 = FindControlRecursive(ctrl.Controls, id);
				}
				if (control2 != null)
				{
					return control2;
				}
			}
		}
		return null;
	}

	internal static void ConfigureSearchResultParts(ContentBySearchWebPart spResultPart, DataProviderScriptWebPart spDataProvider, ContentBySearchWebPart exResultPart, DataProviderScriptWebPart exDataProvder)
	{
		bool disablePaging = IsFlightedFeatureEnabled(FlightedFeatures.DisablePagingOnSearch);
		if (spResultPart != null)
		{
			spDataProvider.Properties["OOBCBSClientType"] = "ContentSearchEdiscoveryHelper";
			spResultPart.BypassCBSFeatureCheck = true;
			UpdatePropertiesForPaging(spResultPart, spDataProvider, disablePaging);
		}
		if (exResultPart != null)
		{
			exDataProvder.Properties["OOBCBSClientType"] = "ContentSearchEdiscoveryHelper";
			exResultPart.BypassCBSFeatureCheck = true;
			UpdatePropertiesForPaging(exResultPart, exDataProvder, disablePaging);
		}
	}

	private static void UpdatePropertiesForPaging(ContentBySearchWebPart resultPart, DataProviderScriptWebPart dataProvider, bool disablePaging)
	{
		if (disablePaging)
		{
			((HtmlGenericControl)((Control)(object)resultPart).Parent).Attributes["class"] = "edisc-ScrollableSearchControlArea";
			((ResultScriptWebPart)resultPart).ShowPaging = false;
			dataProvider.Properties["Discovery_Max_Page_Size_Override"] = 200;
			((ResultScriptWebPart)resultPart).ResultsPerPage = 200;
		}
		else
		{
			((HtmlGenericControl)((Control)(object)resultPart).Parent).Attributes["class"] = "edisc-SearchControlArea";
			((ResultScriptWebPart)resultPart).ShowPaging = true;
			((ResultScriptWebPart)resultPart).ResultsPerPage = 20;
		}
	}

	internal static bool IsFlightedFeatureEnabled(FlightedFeatures feature)
	{
		bool flag = false;
		SPWebApplication val = null;
		bool result = false;
		if (SPContext.Current != null)
		{
			val = SPContext.Current.Site.WebApplication;
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				flag = GetWebApplicationBooleanProperty("Discovery_OverrideFlighting", val, defaultValue: false);
			}
			result = (flag ? IsFeatureEnabledInWebApplicationProperty(feature, val) : IsFlightEnabledForFeature(feature));
		}
		return result;
	}

	private static bool IsFeatureEnabledInWebApplicationProperty(FlightedFeatures feature, SPWebApplication webapp)
	{
		bool result = false;
		switch (feature)
		{
		case FlightedFeatures.DisableSearchOnInitialLoad:
			result = GetWebApplicationBooleanProperty("Discovery_DisableSearchOnInitialLoad", webapp, defaultValue: false);
			break;
		case FlightedFeatures.DisableSearchOnRefinersChange:
			result = GetWebApplicationBooleanProperty("Discovery_DisableSearchOnRefinersChange", webapp, defaultValue: false);
			break;
		case FlightedFeatures.DisableSearchOnSourcesChange:
			result = GetWebApplicationBooleanProperty("Discovery_DisableSearchOnSourcesChange", webapp, defaultValue: false);
			break;
		case FlightedFeatures.DisableSearchOnSingleQueryExport:
			result = GetWebApplicationBooleanProperty("Discovery_DisableSearchOnSingleQueryExport", webapp, defaultValue: false);
			break;
		case FlightedFeatures.DisablePagingOnSearch:
			result = GetWebApplicationBooleanProperty("Discovery_DisablePagingOnSearch", webapp, defaultValue: false);
			break;
		case FlightedFeatures.EnableSearchEverything:
			result = GetWebApplicationBooleanProperty("Discovery_EnableSearchEverything", webapp, defaultValue: false);
			break;
		case FlightedFeatures.DisableGroupMembershipExpansion:
			result = GetWebApplicationBooleanProperty("Discovery_DisableGroupMembershipExpansion", webapp, defaultValue: false);
			break;
		}
		return result;
	}

	private static bool IsFlightEnabledForFeature(FlightedFeatures feature)
	{
		bool flag = false;
		switch (feature)
		{
		case FlightedFeatures.DisableSearchOnInitialLoad:
		case FlightedFeatures.DisableSearchOnRefinersChange:
		case FlightedFeatures.DisableSearchOnSourcesChange:
		case FlightedFeatures.DisableSearchOnSingleQueryExport:
		case FlightedFeatures.DisablePagingOnSearch:
		case FlightedFeatures.EnableSearchEverything:
		case FlightedFeatures.DisableGroupMembershipExpansion:
			try
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EDiscoverySearchEverything);
				ULS.SendTraceTag(4330723u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "EDiscoverySearchEverything flight status : {0}", flag);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4330752u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Exception occured when checking for EDiscoverySearchEverything flight. Exception: {0}", ex.ToString());
				throw;
			}
			break;
		default:
			flag = false;
			break;
		}
		return flag;
	}

	private static bool GetWebApplicationBooleanProperty(string propertyName, SPWebApplication webapp, bool defaultValue)
	{
		if ((SPPersistedObject)(object)webapp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webapp");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		object obj = ((SPPersistedObject)webapp).Properties[propertyName];
		bool result = defaultValue;
		if (obj != null)
		{
			if (obj is string value)
			{
				if (bool.TryParse(value, out var result2))
				{
					result = result2;
				}
			}
			else
			{
				result = (bool)obj;
			}
		}
		return result;
	}

	internal static void PopulateDiscoveryQueryDefaults(KeywordQuery query)
	{
		PopulateDiscoveryQueryDefaults(query, updateTimeout: true);
	}

	internal static void PopulateDiscoveryQueryDefaults(KeywordQuery query, bool updateTimeout)
	{
		((Query)query).ClientType = "DiscoverySearch";
		((Query)query).ProcessBestBets = false;
		((Query)query).BypassResultTypes = true;
		((Query)query).Properties["EnableStacking"] = false;
		((Query)query).EnableStemming = false;
		if (updateTimeout)
		{
			((Query)query).Timeout = 600000;
		}
		((Query)query).EnableQueryRules = false;
	}

	internal static string FormatSize(double size)
	{
		if (size == 0.0)
		{
			return size.ToString("n0", CultureInfo.CurrentCulture);
		}
		size *= 1048576.0;
		double size2;
		string extension;
		if (size < 1048576.0)
		{
			size2 = size / 1024.0;
			extension = "KB";
		}
		else if (size < 1073741824.0)
		{
			size2 = size / 1048576.0;
			extension = "MB";
		}
		else
		{
			size2 = size / 1073741824.0;
			extension = "GB";
		}
		return FormatSizeHelper(size2, extension);
	}

	internal static Guid GetExchangeFederationId()
	{
		Guid result = Guid.Empty;
		SearchServiceApplicationProxy searchApplicationProxy = CommonUtility.GetSearchApplicationProxy(SPContext.Current.Site);
		if ((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Source.SetExchangeSettings(dictionary);
				DiscoverySource[] array = searchApplicationProxy.ValidateSources(SPContext.Current.Site, "exchangeAll", (string)null, dictionary);
				if (array != null && array.Length > 0)
				{
					result = array[0].FederationId;
				}
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(4330753u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service. Exception: {0}", ex.ToString());
			}
		}
		return result;
	}

	private static string FormatSizeHelper(double size, string extension)
	{
		return size.ToString("n2", CultureInfo.CurrentCulture) + " " + extension;
	}

	static DiscoveryHelper()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		RefinerConfiguration[] array = (RefinerConfiguration[])(object)new RefinerConfiguration[2];
		RefinerConfiguration val = new RefinerConfiguration();
		val.propertyName = "FileExtension";
		val.maxNumberRefinementOptions = 7;
		val.displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_MultiValue.js";
		array[0] = val;
		RefinerConfiguration val2 = new RefinerConfiguration();
		val2.propertyName = "EDiscSpecifyProperty";
		val2.maxNumberRefinementOptions = 7;
		val2.displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoverySharePointRefinement.js";
		array[1] = val2;
		sharePointRefinementConfiguration = new RefinementConfiguration(array);
		RefinerConfiguration[] array2 = (RefinerConfiguration[])(object)new RefinerConfiguration[2];
		RefinerConfiguration val3 = new RefinerConfiguration();
		val3.propertyName = "Kind";
		val3.maxNumberRefinementOptions = 7;
		val3.displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoveryExchangeTypeRefinement.js";
		array2[0] = val3;
		RefinerConfiguration val4 = new RefinerConfiguration();
		val4.propertyName = "EDiscSpecifyProperty";
		val4.maxNumberRefinementOptions = 7;
		val4.displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_eDiscoveryExchangeRefinement.js";
		array2[1] = val4;
		exchangeRefinementConfiguration = new RefinementConfiguration(array2);
		deserializer = new JavaScriptSerializer();
		propertyConverter = new Regex(":equals\\(([^\\)]*)\\)", RegexOptions.IgnoreCase);
		multiPropertyConverter = new Regex("([^:]+):or\\((,?equals\\(([^\\)]*)\\))+", RegexOptions.IgnoreCase);
	}
}
