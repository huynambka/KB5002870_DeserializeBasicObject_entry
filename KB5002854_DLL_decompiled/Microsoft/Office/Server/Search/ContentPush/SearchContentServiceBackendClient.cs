using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.Services.Admin;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.ContentPush;

public class SearchContentServiceBackendClient
{
	private class BackendClientLock
	{
	}

	private class HttpClientLock
	{
	}

	internal class SettingsResult
	{
		private static readonly JsonSerializerSettings SerializerSettings;

		[JsonProperty]
		public string Key { get; set; }

		[JsonProperty]
		public string Value { get; set; }

		private string Serialize()
		{
			return JsonConvert.SerializeObject((object)this, SerializerSettings);
		}

		public static SettingsResult Deserialize(string content)
		{
			return JsonConvert.DeserializeObject<SettingsResult>(content, SerializerSettings);
		}

		static SettingsResult()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			JsonSerializerSettings val = new JsonSerializerSettings();
			val.NullValueHandling = (NullValueHandling)1;
			SerializerSettings = val;
		}
	}

	public class ScsRefeedTargetResponse
	{
		private static readonly JsonSerializerSettings SerializerSettings;

		[JsonProperty]
		public string Name { get; set; }

		[JsonProperty]
		public bool CanFeed { get; set; }

		[JsonProperty]
		public bool InUse { get; set; }

		[JsonProperty]
		public bool UseThrottling { get; set; }

		[JsonProperty]
		public string Owner { get; set; }

		[JsonProperty]
		public string OwnerContentFarm { get; set; }

		[JsonProperty]
		public string PartitionKey { get; set; }

		[JsonProperty]
		public string RowKey { get; set; }

		[JsonProperty]
		public DateTime TimeStamp { get; set; }

		[JsonProperty]
		public string ETag { get; set; }

		public static ScsRefeedTargetResponse Deserialize(string content)
		{
			return JsonConvert.DeserializeObject<ScsRefeedTargetResponse>(content, SerializerSettings);
		}

		private string Serialize()
		{
			return JsonConvert.SerializeObject((object)this, SerializerSettings);
		}

		public override string ToString()
		{
			return string.Concat("Name:", Name, ", CanFeed:", CanFeed, ", InUse:", InUse, ", UseThrottling:", UseThrottling, ", Owner:", Owner, ", OwnerContentFarm:", OwnerContentFarm, ", PartitionKey:", PartitionKey, ", RowKey:", RowKey, ", TimeStamp: ", TimeStamp, ", ETag:", ETag);
		}

		static ScsRefeedTargetResponse()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			JsonSerializerSettings val = new JsonSerializerSettings();
			val.NullValueHandling = (NullValueHandling)1;
			SerializerSettings = val;
		}
	}

	public class ScsRefeedDocCountResponse
	{
		private static readonly JsonSerializerSettings SerializerSettings;

		[JsonProperty]
		public string TenantId { get; set; }

		[JsonProperty]
		public string Realm { get; set; }

		[JsonProperty]
		public string Access { get; set; }

		[JsonProperty]
		public string Registered { get; set; }

		[JsonProperty]
		public int Quota { get; set; }

		[JsonProperty]
		public int Documents { get; set; }

		public static ScsRefeedDocCountResponse Deserialize(string content)
		{
			return JsonConvert.DeserializeObject<ScsRefeedDocCountResponse>(content, SerializerSettings);
		}

		private string Serialize()
		{
			return JsonConvert.SerializeObject((object)this, SerializerSettings);
		}

		public override string ToString()
		{
			return "TenantId:" + TenantId + ", Realm:" + Realm + ", Access:" + Access + ", Registered:" + Registered + ", Quota:" + Quota + ", Documents:" + Documents;
		}

		static ScsRefeedDocCountResponse()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			JsonSerializerSettings val = new JsonSerializerSettings();
			val.NullValueHandling = (NullValueHandling)1;
			SerializerSettings = val;
		}
	}

	private static readonly Dictionary<Guid, SearchContentServiceBackendClient> backendClients = new Dictionary<Guid, SearchContentServiceBackendClient>();

	private static readonly object backendClientsLock = new BackendClientLock();

	private readonly HttpClientHandler handler;

	private readonly HttpClient httpClient;

	private readonly object httpClientLock = new HttpClientLock();

	public static SearchContentServiceBackendClient Get(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa", "SearchContentServiceBackendClient must be attached to an Search Service Application");
		}
		lock (backendClientsLock)
		{
			SearchContentServiceBackendClient value = null;
			if (backendClients.TryGetValue(((SPPersistedObject)ssa).Id, out value))
			{
				return value;
			}
			string scsEndpoint = ssa.ScsEndpoint;
			string scsServiceTenant = ssa.ScsServiceTenant;
			string scsContentFarmId = ssa.ScsContentFarmId;
			string scsTestId = ssa.ScsTestId;
			value = new SearchContentServiceBackendClient(scsEndpoint, scsServiceTenant, scsContentFarmId, scsTestId);
			backendClients.Add(((SPPersistedObject)ssa).Id, value);
			return value;
		}
	}

	public static SearchContentServiceBackendClient Get(SearchServiceApplication ssa, string createdBy)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa", "SearchContentServiceBackendClient must be attached to an Search Service Application");
		}
		lock (backendClientsLock)
		{
			SearchContentServiceBackendClient value = null;
			if (backendClients.TryGetValue(((SPPersistedObject)ssa).Id, out value))
			{
				return value;
			}
			string scsEndpoint = ssa.ScsEndpoint;
			string scsServiceTenant = ssa.ScsServiceTenant;
			string scsContentFarmId = ssa.ScsContentFarmId;
			string scsTestId = ssa.ScsTestId;
			value = new SearchContentServiceBackendClient(scsEndpoint, scsServiceTenant, scsContentFarmId, scsTestId, createdBy);
			backendClients.Add(((SPPersistedObject)ssa).Id, value);
			return value;
		}
	}

	public static SearchContentServiceBackendClient Get(Guid ssaId)
	{
		lock (backendClientsLock)
		{
			SearchContentServiceBackendClient value = null;
			if (backendClients.TryGetValue(ssaId, out value))
			{
				return value;
			}
			SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaId);
			return Get(application);
		}
	}

	public static SearchContentServiceBackendClient Get(Guid ssaId, IAzureBackendApiConfiguration config)
	{
		lock (backendClientsLock)
		{
			SearchContentServiceBackendClient value = null;
			if (backendClients.TryGetValue(ssaId, out value))
			{
				return value;
			}
			string endPointAddress = ((IAzureApiConfiguration)config).EndPointAddress;
			string serviceTenant = ((IAzureApiConfiguration)config).ServiceTenant;
			string farmId = ((IAzureApiConfiguration)config).FarmId;
			string testId = ((IAzureApiConfiguration)config).TestId;
			value = new SearchContentServiceBackendClient(endPointAddress, serviceTenant, farmId, testId);
			backendClients.Add(ssaId, value);
			return value;
		}
	}

	private SearchContentServiceBackendClient(string backendEndpoint, string serviceTenant, string contentFarmId, string testId)
		: this(backendEndpoint, serviceTenant, contentFarmId, testId, string.Empty)
	{
	}

	private SearchContentServiceBackendClient(string backendEndpoint, string serviceTenant, string contentFarmId, string testId, string createdBy)
	{
		ICredentials credentials = SearchContentServiceClientHelper.GetCredentials(null, serviceTenant);
		handler = new HttpClientHandler();
		handler.Credentials = credentials;
		handler.AllowAutoRedirect = true;
		handler.PreAuthenticate = true;
		httpClient = new HttpClient(handler);
		httpClient.Timeout = TimeSpan.FromMinutes(2.0);
		httpClient.BaseAddress = new Uri(backendEndpoint);
		httpClient.DefaultRequestHeaders.Accept.Clear();
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		if (!string.IsNullOrEmpty(contentFarmId))
		{
			httpClient.DefaultRequestHeaders.Add("X-Farm-Label", contentFarmId);
		}
		if (!string.IsNullOrEmpty(testId))
		{
			httpClient.DefaultRequestHeaders.Add("X-Test-Id", testId);
		}
		if (serviceTenant != null && serviceTenant.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
		{
			httpClient.DefaultRequestHeaders.Add("X-SCS-ForceAuth", "evo");
		}
		else
		{
			httpClient.DefaultRequestHeaders.Add("X-SCS-ForceAuth", "acs");
		}
		if (!string.IsNullOrEmpty(createdBy))
		{
			httpClient.DefaultRequestHeaders.Add("X-Created-By", createdBy);
		}
	}

	public void AddTenantIdMapping(string realm, Guid tenantId, long quota)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{{\"realm\": \"{0}\", \"tenantId\": \"{1}\", \"quota\": {2}}}", new object[3] { realm, tenantId, quota });
		using StringContent content = new StringContent(text, Encoding.UTF8, "application/json");
		lock (httpClientLock)
		{
			using HttpResponseMessage httpResponseMessage = httpClient.PostAsync("/admin/tenant", content).Result;
			ULS.SendTraceTag(7692571u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService AddTenantIdMapping {0} -> {1}: {2}", text, httpResponseMessage.StatusCode, httpResponseMessage.ReasonPhrase);
			httpResponseMessage.EnsureSuccessStatusCode();
		}
	}

	public string GetScsConfigSetting(string setting)
	{
		string requestUri = "/index-internal/setting/" + setting + "/";
		lock (httpClientLock)
		{
			HttpResponseMessage result = httpClient.GetAsync(requestUri).Result;
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().Result;
				ULS.SendTraceTag(23183360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService GetScsConfigSetting {0} -> {1}", setting, result2);
				if (!string.IsNullOrEmpty(result2))
				{
					return SettingsResult.Deserialize(result2).Value;
				}
				return result2;
			}
			ULS.SendTraceTag(23183361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService GetScsConfigSetting {0} Failed:  {1}: {2}", setting, result.StatusCode, result.ReasonPhrase);
			if (result.StatusCode == HttpStatusCode.NotFound)
			{
				return null;
			}
			result.EnsureSuccessStatusCode();
			throw new InvalidOperationException("Unreachable");
		}
	}

	public void SetScsConfigSetting(string setting, string value)
	{
		string requestUri = "/index-internal/setting/" + setting + "/";
		string content = $"'{value}'";
		using StringContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
		lock (httpClientLock)
		{
			using HttpResponseMessage httpResponseMessage = httpClient.PutAsync(requestUri, content2).Result;
			ULS.SendTraceTag(23183362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService SetScsConfigSetting {0} -> {1}: {2} {3}", setting, value, httpResponseMessage.StatusCode, httpResponseMessage.ReasonPhrase);
			httpResponseMessage.EnsureSuccessStatusCode();
		}
	}

	public long StartHybridContentDeleteTask(Guid tenantId)
	{
		string content = $"{{\"type\":\"MapCollect\",\"parameters\":{{\"tenant\":\"{tenantId}\",\"origin\":\"External\",\"jobtype\":\"removedocumentset\",\"jobparameters\":\"{{'dryRun':'false','deleteFromOfficeGraph':'true'}}\"}}";
		using StringContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
		lock (httpClientLock)
		{
			using HttpResponseMessage httpResponseMessage = httpClient.PostAsync("/tasks", content2).Result;
			httpResponseMessage.EnsureSuccessStatusCode();
			string result = httpResponseMessage.Content.ReadAsStringAsync().Result;
			JObject val = JObject.Parse(result);
			long num = Extensions.Value<long>((IEnumerable<JToken>)val["taskId"]);
			if (httpResponseMessage.StatusCode == HttpStatusCode.Created)
			{
				ULS.SendTraceTag(17336400u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService: new hybrid content delete task started for tenant {0}, taskId {1}", tenantId, num);
			}
			else
			{
				ULS.SendTraceTag(17336401u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService: found existing hybrid content delete task for tenant {0}, taskId {1}", tenantId, num);
			}
			return num;
		}
	}

	public HybridTenantInformation StartHybridContentRefeedTask(SearchServiceApplication ssa, List<Guid> siteSubscriptionIds)
	{
		HybridTenantInformation hybridTenantInformation = new HybridTenantInformation();
		hybridTenantInformation.TaskId = 0L;
		hybridTenantInformation.RefeedTenants = new List<RefeedTenantInformation>();
		HybridTenantInformation hybridTenantInformation2 = hybridTenantInformation;
		foreach (Guid siteSubscriptionId in siteSubscriptionIds)
		{
			hybridTenantInformation2.RefeedTenants.Add(new RefeedTenantInformation
			{
				TenantId = siteSubscriptionId.ToString(),
				Documents = 0L
			});
		}
		if (!siteSubscriptionIds.Any())
		{
			ULS.SendTraceTag(34927831u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask : list of TenantId is empty");
			return hybridTenantInformation2;
		}
		string farmOwnerIdentity = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
		List<ScsRefeedTargetResponse> hybridRefeedTargets = GetHybridRefeedTargets(ssa, farmOwnerIdentity);
		if (hybridRefeedTargets == null)
		{
			ULS.SendTraceTag(34927832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask  refeedTargets null");
			return hybridTenantInformation2;
		}
		List<string> list = (from target in hybridRefeedTargets
			where target.CanFeed && target.InUse && !string.IsNullOrEmpty(target.Name)
			select target.Name).ToList();
		if (!list.Any())
		{
			ULS.SendTraceTag(34927833u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask : refeedTargets count: {0} targets count: {1}", hybridRefeedTargets.Count, list.Count);
			{
				foreach (ScsRefeedTargetResponse item in hybridRefeedTargets)
				{
					ULS.SendTraceTag(34927834u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask  refeed target name: {0}, Can Feed: {1}, In Use: {2}", (item.Name == null) ? "null" : item.Name, item.CanFeed, item.InUse);
				}
				return hybridTenantInformation2;
			}
		}
		ULS.SendTraceTag(34927835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask  refeedTargets count: {0}", list.Count);
		long taskId = StartHybridContentRefeedTask(siteSubscriptionIds, list, securityUpdateOnly: false);
		hybridTenantInformation2.TaskId = taskId;
		return hybridTenantInformation2;
	}

	public List<RefeedTenantInformation> GetTenantsWithHybridContent(SearchServiceApplication ssa, Guid? siteSubscriptionId)
	{
		List<RefeedTenantInformation> list = new List<RefeedTenantInformation>();
		string farmOwnerIdentity = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
		List<ScsRefeedDocCountResponse> hybridRefeedDocCount = GetHybridRefeedDocCount(ssa, farmOwnerIdentity, siteSubscriptionId);
		if (hybridRefeedDocCount == null || !hybridRefeedDocCount.Any())
		{
			ULS.SendTraceTag(34927836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.GetTenantsWithHybridContent : Could not get the hybrid document count from SCS. Level {0}", siteSubscriptionId.HasValue ? ("siteSubscriptionId:" + siteSubscriptionId) : "farm");
			return list;
		}
		foreach (ScsRefeedDocCountResponse item in hybridRefeedDocCount)
		{
			list.Add(new RefeedTenantInformation
			{
				TenantId = item.TenantId,
				Documents = item.Documents
			});
		}
		if (!list.Any())
		{
			ULS.SendTraceTag(34927837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentBackendClient.GetTenantsWithHybridContent, No tenants with hybrid content found");
		}
		return list;
	}

	public long GetHybridRefeedStatus(SearchServiceApplication ssa, long taskId)
	{
		throw new NotImplementedException();
	}

	internal List<ScsRefeedTargetResponse> GetHybridRefeedTargets(SearchServiceApplication ssa, string farmOwnerIdentity)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null || farmOwnerIdentity == null)
		{
			return null;
		}
		string uri = "index-internal/queuemetadata";
		List<Header> list = new List<Header>();
		list.Add(new Header("X-Queue-Owner", farmOwnerIdentity));
		List<Header> headers = list;
		GenericScsRequest val = new GenericScsRequest();
		val.Uri = uri;
		val.Method = "Get";
		val.Headers = headers;
		GenericScsRequest request = val;
		GenericScsResponse val2 = ssa.InvokeGenericScsRequest(request, (ScsRequestType)0);
		ULS.SendTraceTag(34927838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.GetHybridRefeedTargets genericScsResponse status code: {0}, content count: {1}", (val2 == null) ? "null generic response" : val2.StatusCode.ToString(), (val2 == null) ? "null generic response" : ((val2.Content == null) ? "null content" : val2.Content.Count().ToString()));
		if (val2 == null || val2.StatusCode != 200)
		{
			return null;
		}
		string content = val2.Content;
		if (content == null)
		{
			return null;
		}
		return JsonConvert.DeserializeObject<List<ScsRefeedTargetResponse>>(content);
	}

	internal List<ScsRefeedDocCountResponse> GetHybridRefeedDocCount(SearchServiceApplication ssa, string farmOwnerIdentity, Guid? siteSubscriptionId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null || farmOwnerIdentity == null)
		{
			return null;
		}
		string empty = string.Empty;
		empty = ((!siteSubscriptionId.HasValue) ? "admin/tenant" : ("admin/tenant/" + siteSubscriptionId.ToString()));
		List<Header> list = new List<Header>();
		list.Add(new Header("X-Queue-Owner", farmOwnerIdentity));
		List<Header> headers = list;
		GenericScsRequest val = new GenericScsRequest();
		val.Uri = empty;
		val.Method = "Get";
		val.Headers = headers;
		GenericScsRequest request = val;
		GenericScsResponse val2 = ssa.InvokeGenericScsRequest(request, (ScsRequestType)0);
		ULS.SendTraceTag(34927839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.GetHybridRefeedDocCount genericScsResponse status code: {0}, content: {1}", (val2 == null) ? "null generic response" : val2.StatusCode.ToString(), (val2 == null) ? "null generic response" : ((val2.Content == null) ? "null content" : val2.Content));
		if (val2 == null)
		{
			return null;
		}
		if (val2.StatusCode == 404 && siteSubscriptionId.HasValue)
		{
			ScsRefeedDocCountResponse scsRefeedDocCountResponse = new ScsRefeedDocCountResponse();
			scsRefeedDocCountResponse.TenantId = siteSubscriptionId.Value.ToString();
			scsRefeedDocCountResponse.Documents = 0;
			ScsRefeedDocCountResponse item = scsRefeedDocCountResponse;
			List<ScsRefeedDocCountResponse> list2 = new List<ScsRefeedDocCountResponse>();
			list2.Add(item);
			return list2;
		}
		if (val2.StatusCode != 200)
		{
			return null;
		}
		string content = val2.Content;
		if (content == null)
		{
			return null;
		}
		if (siteSubscriptionId.HasValue)
		{
			ScsTenantRefeedDocCountResponse scsTenantRefeedDocCountResponse = JsonConvert.DeserializeObject<ScsTenantRefeedDocCountResponse>(content);
			ScsRefeedDocCountResponse scsRefeedDocCountResponse2 = new ScsRefeedDocCountResponse();
			scsRefeedDocCountResponse2.TenantId = siteSubscriptionId.Value.ToString();
			scsRefeedDocCountResponse2.Realm = scsTenantRefeedDocCountResponse.Realm;
			scsRefeedDocCountResponse2.Access = scsTenantRefeedDocCountResponse.Access;
			scsRefeedDocCountResponse2.Registered = scsTenantRefeedDocCountResponse.Registered;
			scsRefeedDocCountResponse2.Quota = scsTenantRefeedDocCountResponse.Quota;
			scsRefeedDocCountResponse2.Documents = scsTenantRefeedDocCountResponse.Documents;
			ScsRefeedDocCountResponse item2 = scsRefeedDocCountResponse2;
			List<ScsRefeedDocCountResponse> list3 = new List<ScsRefeedDocCountResponse>();
			list3.Add(item2);
			return list3;
		}
		return JsonConvert.DeserializeObject<List<ScsRefeedDocCountResponse>>(content);
	}

	internal long StartHybridContentRefeedTask(List<Guid> tenantIdList, List<string> farmLabelList, bool securityUpdateOnly)
	{
		string text = string.Join(",", tenantIdList);
		string text2 = string.Join(",", farmLabelList);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(34927840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentBackendClient.StartHybridContentRefeedTask: tenant or label is null, tenant: {0}, label {1}", string.IsNullOrEmpty(text) ? "null" : text, string.IsNullOrEmpty(text2) ? "null" : text2);
			return 0L;
		}
		string text3 = string.Format("{{\"type\":\"MapCollect\",\"parameters\":{{\"jobtype\":\"refeed\",\"jobparameters\":\"{{'refeedDeletes':'false','refeedInserts':'true','dryRun':'False','targets':'{1}'{2}}}\",'threads':'256','origin':'External','tenants':'{0}'}}}}", text, text2, securityUpdateOnly ? ",'refeedOnlyUpdateGroup':'SC'" : string.Empty);
		ULS.SendTraceTag(35398800u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentBackendClient.StartHybridContentRefeedTask: Starting refeed task with http body: {0}", text3);
		using StringContent content = new StringContent(text3, Encoding.UTF8, "application/json");
		lock (httpClientLock)
		{
			using HttpResponseMessage httpResponseMessage = httpClient.PostAsync("/tasks", content).Result;
			httpResponseMessage.EnsureSuccessStatusCode();
			string result = httpResponseMessage.Content.ReadAsStringAsync().Result;
			JObject val = JObject.Parse(result);
			long num = Extensions.Value<long>((IEnumerable<JToken>)val["taskId"]);
			if (httpResponseMessage.StatusCode == HttpStatusCode.Created)
			{
				ULS.SendTraceTag(34927841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService: new hybrid content refeed task started for tenants {0}, taskId {1}", text, num);
			}
			else
			{
				ULS.SendTraceTag(34927842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService: found existing hybrid content refeed task for tenant {0}, taskId {1}", text, num);
			}
			return num;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			HttpClient httpClient;
			HttpClientHandler httpClientHandler;
			lock (httpClientLock)
			{
				httpClient = this.httpClient;
				httpClientHandler = handler;
			}
			httpClient?.Dispose();
			httpClientHandler?.Dispose();
		}
	}
}
