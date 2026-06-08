using System;
using System.Globalization;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Util.Exceptions;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.Util;

internal static class SsaUtil
{
	private static Guid _id = Guid.Empty;

	internal static SearchServiceApplication GetSearchServiceApplication(INodeLocal nodeLocal)
	{
		if (_id != Guid.Empty)
		{
			return SearchServiceApplication.GetApplication(_id);
		}
		SearchServiceApplication searchServiceApplication = null;
		string text;
		try
		{
			text = (string)nodeLocal.NodeProperties["Managed.Node.SearchServiceApplicationName"];
		}
		catch (Exception ex)
		{
			throw CtsProcessingErrors.CreateError(700005, ex, new object[0]);
		}
		SearchService service = SearchService.Service;
		if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
		{
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
			{
				searchServiceApplication = item as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
				{
					if (string.Equals(searchServiceApplication.ApplicationName, text))
					{
						break;
					}
					searchServiceApplication = null;
				}
			}
		}
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null || string.IsNullOrEmpty(text))
		{
			throw CtsProcessingErrors.CreateError(700004, new object[0]);
		}
		_id = ((SPPersistedObject)searchServiceApplication).Id;
		return SearchServiceApplication.GetApplication(_id);
	}

	internal static bool GetBoolProperty(INodeLocal localNode, string key, bool fallback)
	{
		return GetBoolProperty(GetSearchServiceApplication(localNode), key, fallback);
	}

	internal static bool GetBoolProperty(SearchServiceApplication ssa, string key, bool fallback)
	{
		try
		{
			object propertyInternal = ssa.GetPropertyInternal(key);
			return Convert.ToBoolean(propertyInternal, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(7902992u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} (bool) not set, using fallback value {1}", key, fallback);
			return fallback;
		}
	}

	internal static int GetIntProperty(INodeLocal localNode, string key, int fallback)
	{
		return GetIntProperty(GetSearchServiceApplication(localNode), key, fallback, retry: false, forceProperty: false);
	}

	internal static int GetIntProperty(SearchServiceApplication ssa, string key, int fallback)
	{
		return GetIntProperty(ssa, key, fallback, retry: false, forceProperty: false);
	}

	internal static int GetIntProperty(SearchServiceApplication ssa, string key, int fallback, bool retry)
	{
		return GetIntProperty(ssa, key, fallback, retry, forceProperty: false);
	}

	internal static int GetIntProperty(SearchServiceApplication ssa, string key, int fallback, bool retry, bool forceProperty)
	{
		if (!forceProperty)
		{
			bool isPersisted;
			object persistedProperty = GetPersistedProperty(ssa, key, out isPersisted);
			if (isPersisted)
			{
				int result = fallback;
				if (persistedProperty != null)
				{
					result = Convert.ToInt32(persistedProperty, CultureInfo.InvariantCulture);
				}
				return result;
			}
		}
		while (true)
		{
			try
			{
				object propertyInternal = ssa.GetPropertyInternal(key);
				return Convert.ToInt32(propertyInternal, CultureInfo.InvariantCulture);
			}
			catch (FaultException<ExceptionDetail> ex)
			{
				if (retry && string.Equals(ex.Detail.Type, typeof(NullReferenceException).ToString(), StringComparison.Ordinal))
				{
					ULS.SendTraceTag(20206097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} failed with null reference, retrying", key);
					Thread.Sleep(5000);
					continue;
				}
				ULS.SendTraceTag(6853403u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} (int) not set, using fallback value {1}", key, fallback);
				return fallback;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(20206098u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} (int) not set, using fallback value {1}", key, fallback);
				return fallback;
			}
		}
	}

	internal static string GetStringProperty(INodeLocal localNode, string key, string fallback)
	{
		return GetStringProperty(GetSearchServiceApplication(localNode), key, fallback);
	}

	internal static string GetStringProperty(SearchServiceApplication ssa, string key, string fallback)
	{
		return GetStringProperty(ssa, key, fallback, forceProperty: false);
	}

	internal static string GetStringProperty(SearchServiceApplication ssa, string key, string fallback, bool forceProperty)
	{
		if (!forceProperty)
		{
			bool isPersisted;
			string text = GetPersistedProperty(ssa, key, out isPersisted) as string;
			if (isPersisted)
			{
				if (string.IsNullOrEmpty(text))
				{
					text = fallback;
				}
				return text;
			}
		}
		try
		{
			return (string)ssa.GetPropertyInternal(key);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6853404u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} (string) not set, using fallback value {1}", key, fallback ?? "");
			return fallback;
		}
	}

	public static object GetPersistedProperty(SearchServiceApplication ssa, string key, out bool isPersisted)
	{
		isPersisted = true;
		switch (key)
		{
		case "SearchContentService_Endpoint":
			return ssa.ScsEndpoint;
		case "SearchContentService_MigrationEndpoint":
			return ssa.ScsMigrationEndpoint;
		case "SearchContentService_ContentFarmId":
			return ssa.ScsContentFarmId;
		case "SearchContentService_FarmId":
			return ssa.ScsFarmId;
		case "SearchContentService_EchoFarmId":
			return ssa.ScsEchoFarmId;
		case "SearchContentService_ServiceTenant":
			return ssa.ScsServiceTenant;
		case "SearchContentService_TestId":
			return ssa.ScsTestId;
		case "SearchContentService_ProfileFlows":
			return ssa.ScsProfileFlows;
		case "SearchContentService_Flows":
			return ssa.ScsFlows;
		case "SearchContentService_GetWorkThreads":
			return ssa.ScsGetWorkThreads;
		case "SearchContentService_SendUpdateThreads":
			return ssa.ScsSendUpdateThreads;
		case "SPOServiceTenantID":
			return ssa.SPOServiceTenantID;
		case "AuthRealm":
			return ssa.ScsAuthRealm;
		case "PushServiceLocation":
			return ssa.ScsPushServiceLocation;
		default:
			isPersisted = false;
			return null;
		}
	}

	public static bool SetPersistedProperty(SearchServiceApplication ssa, string key, object value)
	{
		bool flag = false;
		Action<SearchServiceApplication, object> mutator;
		switch (key)
		{
		case "SearchContentService_Endpoint":
			mutator = delegate
			{
				ssa.ScsEndpoint = (string)value;
			};
			break;
		case "SearchContentService_MigrationEndpoint":
			mutator = delegate
			{
				ssa.ScsMigrationEndpoint = (string)value;
			};
			break;
		case "SearchContentService_ContentFarmId":
			mutator = delegate
			{
				ssa.ScsContentFarmId = (string)value;
			};
			flag = true;
			break;
		case "SearchContentService_FarmId":
			mutator = delegate
			{
				ssa.ScsFarmId = (string)value;
			};
			flag = true;
			break;
		case "SearchContentService_EchoFarmId":
			mutator = delegate
			{
				ssa.ScsEchoFarmId = (string)value;
			};
			break;
		case "SearchContentService_ServiceTenant":
			mutator = delegate
			{
				ssa.ScsServiceTenant = (string)value;
			};
			break;
		case "SearchContentService_TestId":
			mutator = delegate
			{
				ssa.ScsTestId = (string)value;
			};
			flag = true;
			break;
		case "SearchContentService_ProfileFlows":
			mutator = delegate
			{
				ssa.ScsProfileFlows = (string)value;
			};
			break;
		case "SearchContentService_Flows":
			mutator = delegate
			{
				ssa.ScsFlows = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			};
			break;
		case "SearchContentService_GetWorkThreads":
			mutator = delegate
			{
				ssa.ScsGetWorkThreads = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			};
			break;
		case "SearchContentService_SendUpdateThreads":
			mutator = delegate
			{
				ssa.ScsSendUpdateThreads = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			};
			break;
		case "SPOServiceTenantID":
			mutator = delegate
			{
				ssa.SPOServiceTenantID = (string)value;
			};
			flag = true;
			break;
		case "AuthRealm":
			mutator = delegate
			{
				ssa.ScsAuthRealm = (string)value;
			};
			flag = true;
			break;
		case "PushServiceLocation":
			mutator = delegate
			{
				ssa.ScsPushServiceLocation = (string)value;
			};
			flag = true;
			break;
		default:
			return false;
		}
		ssa.ScsMutateSsa(key, value, mutator);
		return !flag;
	}
}
