using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Utils.Azure.TenantRouting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

internal sealed class ImsLoadBalancer : IDisposable
{
	private sealed class EndpointCollectionMutex
	{
	}

	public delegate void ImsExecuteDelegate(QueryProperties queryProperties, LoadBalancedUriEndpoint endPoint);

	private sealed class RoundRobinCollection
	{
		private readonly List<LoadBalancedUriEndpoint> addresses;

		private int addressIndex;

		internal List<LoadBalancedUriEndpoint> Addresses => addresses;

		internal int AddressIndex
		{
			get
			{
				return addressIndex;
			}
			set
			{
				if (value < Addresses.Count)
				{
					addressIndex = value;
				}
				else
				{
					addressIndex = -1;
				}
			}
		}

		internal RoundRobinCollection(List<LoadBalancedUriEndpoint> addresses, int index)
		{
			if (addresses == null)
			{
				throw new ArgumentNullException("addresses");
			}
			this.addresses = addresses;
			AddressIndex = index;
		}
	}

	private RoundRobinCollection roundRobinUriCollection;

	private readonly EndpointCollectionMutex collectionMutex = new EndpointCollectionMutex();

	private string endpointAddressesString;

	private IEnumerable<Uri> imsQueryInternalAddresses;

	private readonly Timer checkEndpointUpdateTimer;

	private readonly Timer checkFailedEndpointsUpdateTimer;

	private readonly ImsExecuteDelegate imsExecuteCall;

	private readonly ImsClientSettings clientSettings;

	private static readonly object loadBalancersMutex = new object();

	private static readonly IDictionary<Guid, ImsLoadBalancer> loadBalancers = new Dictionary<Guid, ImsLoadBalancer>();

	private readonly ISearchQueryServiceApplication searchApp;

	private string constellation;

	private ITenantRoutingClient routingClient;

	internal int ProbeInterval => clientSettings.ProbeInterval;

	public bool HasMultipleEndpoints => roundRobinUriCollection.Addresses.Count > 1;

	public ImsLoadBalancer(IEnumerable<Uri> imsUris, ImsExecuteDelegate imsExecuteDelegate, ImsClientSettings clientSettings)
	{
		roundRobinUriCollection = new RoundRobinCollection(GetEndpoints(imsUris), -1);
		imsExecuteCall = imsExecuteDelegate;
		this.clientSettings = clientSettings;
	}

	public ImsLoadBalancer(ISearchQueryServiceApplication searchApp, ImsExecuteDelegate imsExecuteDelegate, ImsClientSettings clientSettings)
		: this(GetUrisFromSearchServiceApplication(searchApp), imsExecuteDelegate, clientSettings)
	{
		this.searchApp = searchApp;
		checkEndpointUpdateTimer = new Timer(DoCheckEndpoints, null, -1, -1);
		checkFailedEndpointsUpdateTimer = new Timer(DoCheckFailedEndpoints, null, -1, -1);
	}

	public ImsLoadBalancer(string constellation, ITenantRoutingClient routingClient, ImsExecuteDelegate imsExecuteDelegate, ImsClientSettings clientSettings)
		: this(GetUrisFromRoutingClient(constellation, routingClient), imsExecuteDelegate, clientSettings)
	{
		this.constellation = constellation;
		this.routingClient = routingClient;
		checkEndpointUpdateTimer = new Timer(DoCheckScsEndpoints, null, -1, -1);
		checkFailedEndpointsUpdateTimer = new Timer(DoCheckFailedEndpoints, null, -1, -1);
	}

	private void DoCheckScsEndpoints(object state)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			ULS.SendTraceTag(17073247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ImsLoadBalancer.DoCheckScsEndpoints() starting");
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					CheckEndpoints(() => GetUrisFromRoutingClient(constellation, routingClient));
					StartEndpointsCheckTimer();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17073248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsLoadBalancer.DoCheckScsEndpoints() : failed to check endpoints: exception {0}", ex.ToString());
		}
	}

	private static IEnumerable<Uri> GetUrisFromRoutingClient(string constellation, ITenantRoutingClient tenantRoutingClient)
	{
		Tuple<string, IList<string>> tuple = tenantRoutingClient.GetImsEndpoints().FirstOrDefault((Tuple<string, IList<string>> x) => StringComparer.Ordinal.Equals(x.Item1, constellation));
		if (tuple != null)
		{
			try
			{
				return tuple.Item2.Select((string x) => new Uri(x));
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(17073249u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "NULL value found in constellation endpoint list: {0}", ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)tuple.Item2));
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(17073250u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invalid value found in constellation endpoint list: {0}", ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)tuple.Item2));
			}
		}
		return Enumerable.Empty<Uri>();
	}

	private void StartEndpointsCheckTimer()
	{
		checkEndpointUpdateTimer.Change(120000, -1);
	}

	private void DoCheckEndpoints(object state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					CheckEndpoints(() => searchApp.GetImsEndpointAddresses());
					StartEndpointsCheckTimer();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1345502u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsLoadBalancer.DoCheckEndpoints() : failed to check endpoints: exception {0}", ex.ToString());
		}
	}

	private void StartFailedEndpointsCheckTimer()
	{
		checkFailedEndpointsUpdateTimer.Change(60000, -1);
	}

	private void DoCheckFailedEndpoints(object state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					CheckFailedEndpoints();
					StartFailedEndpointsCheckTimer();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2101775u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsLoadBalancer.DoCheckEndpoints() : failed to check endpoints: exception {0}", ex.ToString());
		}
	}

	private static IEnumerable<Uri> GetUrisFromSearchServiceApplication(ISearchQueryServiceApplication searchApp)
	{
		try
		{
			return searchApp.GetImsEndpointAddresses();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2101776u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsQueryInternalUri.RetrieveSettingValue() : failed to fetch IMS URIs: exception {0}", ex.ToString());
			return Enumerable.Empty<Uri>();
		}
	}

	public RoundRobinLoadBalancerContext BeginOperation(QueryPerformanceCounterManager queryPerformanceCounterManager)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		LoadBalancedUriEndpoint nextOnlineAddress = GetNextOnlineAddress();
		if (nextOnlineAddress == null)
		{
			GetUris();
			nextOnlineAddress = GetNextOnlineAddress();
			if (nextOnlineAddress == null)
			{
				throw new SPEndpointAddressNotFoundException(SPResource.GetString("NoRemoteApplicationAddresses", new object[0]));
			}
		}
		return new RoundRobinLoadBalancerContext(this, nextOnlineAddress, queryPerformanceCounterManager);
	}

	private void GetUris()
	{
		if (searchApp != null)
		{
			CheckEndpoints(() => GetUrisFromSearchServiceApplication(searchApp));
		}
		else
		{
			CheckEndpoints(() => GetUrisFromRoutingClient(constellation, routingClient));
		}
	}

	private void CheckEndpoints(Func<IEnumerable<Uri>> getEndpointAddresses)
	{
		IEnumerable<Uri> enumerable = null;
		try
		{
			enumerable = getEndpointAddresses();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1345503u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsQueryInternalUri.Value : failed to fetch IMS URIs: exception {0}", ex.ToString());
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(40 * enumerable.Count());
		foreach (Uri item in enumerable)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(item);
		}
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(643600u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::EndPoints: old: {0}, new: {1}", endpointAddressesString, text);
		if (string.Compare(endpointAddressesString, text, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return;
		}
		lock (collectionMutex)
		{
			if (string.Compare(endpointAddressesString, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(643601u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::EndPoints: {0}", text);
				endpointAddressesString = text;
				imsQueryInternalAddresses = enumerable;
				roundRobinUriCollection = new RoundRobinCollection(GetEndpoints(imsQueryInternalAddresses), -1);
			}
		}
	}

	private void CheckFailedEndpoints()
	{
		foreach (LoadBalancedUriEndpoint address in roundRobinUriCollection.Addresses)
		{
			if (address.Status == LoadBalancerStatus.Failed)
			{
				KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties(setDefaults: true);
				keywordQueryProperties.CorrelationId = ULS.CorrelationGet();
				keywordQueryProperties.QueryText = "FastPbFast";
				keywordQueryProperties.MaxKeywordQueryTextLength = 2048;
				keywordQueryProperties.StartRow = 0;
				keywordQueryProperties.RowLimit = 1;
				keywordQueryProperties.RowsPerPage = 1;
				keywordQueryProperties.SelectProperties = new StringCollection { "Title" };
				QueryProperties queryProperties = keywordQueryProperties;
				queryProperties._Properties["SearchApplicationId"] = clientSettings.Id;
				imsExecuteCall(queryProperties, address);
			}
		}
	}

	internal void EndOperation(RoundRobinLoadBalancerContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Endpoint != null)
		{
			context.Endpoint.Update(context.Status, LoadBalancedUriEndpoint.QueryProgress.End);
		}
		RoundRobinCollection collection = roundRobinUriCollection;
		if (!ActiveEndpoint(collection))
		{
			ULS.SendTraceTag(643602u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::All endpoints down, resetting...");
			ResetEndpoints(collection);
		}
	}

	private static bool ActiveEndpoint(RoundRobinCollection collection)
	{
		return collection.Addresses.Any((LoadBalancedUriEndpoint endpoint) => endpoint.Status == LoadBalancerStatus.Succeeded);
	}

	private static List<LoadBalancedUriEndpoint> GetEndpoints(IEnumerable<Uri> applicationAddresses)
	{
		return applicationAddresses.Select((Uri uri) => new LoadBalancedUriEndpoint(uri)).ToList();
	}

	internal LoadBalancedUriEndpoint GetNextOnlineEndpoint(LoadBalancedUriEndpoint currentEndpoint, LoadBalancedUriEndpoint initialEndpoint)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RoundRobinCollection roundRobinCollection = roundRobinUriCollection;
		List<LoadBalancedUriEndpoint> addresses = roundRobinCollection.Addresses;
		int num = addresses.IndexOf(currentEndpoint);
		int num2 = addresses.IndexOf(initialEndpoint);
		if (num == -1 || num2 == -1)
		{
			throw new InvalidOperationException("Search application reconfigured.");
		}
		if (addresses.Count == 0)
		{
			return null;
		}
		num = GetNextAddressIndex(addresses, num, num2);
		if (num2 == num && addresses[num].Status != LoadBalancerStatus.Succeeded)
		{
			ResetEndpoints(roundRobinCollection);
			throw new SPException("All ims endpoints down");
		}
		return addresses[num];
	}

	private LoadBalancedUriEndpoint GetNextOnlineAddress()
	{
		RoundRobinCollection roundRobinCollection = roundRobinUriCollection;
		List<LoadBalancedUriEndpoint> addresses = roundRobinCollection.Addresses;
		int addressIndex = roundRobinCollection.AddressIndex;
		if (addresses.Count == 0)
		{
			return null;
		}
		int num = ((addresses.Count < addressIndex) ? addresses.Count : addressIndex);
		addressIndex = GetNextAddressIndex(addresses, addressIndex, num);
		if (num == addressIndex && addresses[addressIndex].Status != LoadBalancerStatus.Succeeded)
		{
			addressIndex++;
			if (addresses.Count <= addressIndex)
			{
				addressIndex = 0;
			}
		}
		roundRobinCollection.AddressIndex = addressIndex;
		return roundRobinCollection.Addresses[addressIndex];
	}

	private int GetNextAddressIndex(List<LoadBalancedUriEndpoint> addresses, int addressIndex, int num2)
	{
		int num3 = -1;
		long num4 = long.MaxValue;
		int num5 = (addressIndex + 1) % addresses.Count;
		foreach (LoadBalancedUriEndpoint address in addresses)
		{
			_ = address;
			if (addresses[num5].Status == LoadBalancerStatus.Succeeded)
			{
				int numInProgress = addresses[num5].GetNumInProgress();
				if (numInProgress < num4)
				{
					num4 = numInProgress;
					num3 = num5;
				}
			}
			num5 = (num5 + 1) % addresses.Count;
		}
		if (num3 != -1)
		{
			addressIndex = num3;
			ULS.SendTraceTag(643604u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::EndPoints: Candidate FewestQueries: {0}, status: {1}, queries-in-progress: {2}", addresses[addressIndex].Address, addresses[addressIndex].Status, num4);
		}
		if (num3 == -1)
		{
			return num2;
		}
		return num3;
	}

	private static void ResetEndpoints(RoundRobinCollection collection)
	{
		foreach (LoadBalancedUriEndpoint address in collection.Addresses)
		{
			address.Update(LoadBalancerStatus.Succeeded, LoadBalancedUriEndpoint.QueryProgress.Reset);
		}
	}

	public static ImsLoadBalancer Instance(ISearchQueryServiceApplication searchServiceApplication, ImsExecuteDelegate imsExecuteDelegate, ImsClientSettings clientSettings)
	{
		if (!loadBalancers.TryGetValue(clientSettings.Id, out var value))
		{
			lock (loadBalancersMutex)
			{
				if (!loadBalancers.TryGetValue(clientSettings.Id, out value))
				{
					value = StartNew(searchServiceApplication, imsExecuteDelegate, clientSettings);
					loadBalancers[clientSettings.Id] = value;
				}
			}
		}
		return value;
	}

	internal static ImsLoadBalancer StartNew(ISearchQueryServiceApplication searchServiceApplication, ImsExecuteDelegate imsExecuteDelegate, ImsClientSettings clientSettings)
	{
		ImsLoadBalancer imsLoadBalancer = new ImsLoadBalancer(searchServiceApplication, imsExecuteDelegate, clientSettings);
		imsLoadBalancer.StartEndpointsCheckTimer();
		imsLoadBalancer.StartFailedEndpointsCheckTimer();
		return imsLoadBalancer;
	}

	public void Dispose()
	{
		if (checkEndpointUpdateTimer != null)
		{
			checkEndpointUpdateTimer.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	internal void Reset()
	{
		RoundRobinCollection collection = roundRobinUriCollection;
		ResetEndpoints(collection);
	}
}
