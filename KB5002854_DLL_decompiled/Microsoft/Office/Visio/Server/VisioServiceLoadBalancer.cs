using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VisioServiceLoadBalancer : SPServiceLoadBalancer
{
	public sealed class Context : SPServiceLoadBalancerContext
	{
		private readonly VisioServiceLoadBalancer loadBalancer;

		private SPServiceLoadBalancerStatus status;

		private Endpoint endpoint;

		private string fileUrlKey;

		public override Uri EndpointAddress => endpoint.Address;

		public override SPServiceLoadBalancerStatus Status
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return status;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Invalid comparison between Unknown and I4
				status = value;
				try
				{
					if ((int)status == 1)
					{
						loadBalancer.HashRingInstance.fileMappingCacheService.Remove(fileUrlKey);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19175319u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Exception while removing the file mapping from cache:{0}", ex.ToString());
				}
			}
		}

		internal Endpoint Endpoint => endpoint;

		internal Context(VisioServiceLoadBalancer loadBalancer)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (loadBalancer == null)
			{
				throw new ArgumentNullException("loadBalancer");
			}
			this.loadBalancer = loadBalancer;
			status = (SPServiceLoadBalancerStatus)0;
		}

		public void AttachEndpoint(Uri fileUrl)
		{
			fileUrlKey = fileUrl.ToString();
			if (endpoint == null)
			{
				HashRing hashRingInstance = loadBalancer.HashRingInstance;
				if (hashRingInstance == null)
				{
					Exception ex = new EntryPointNotFoundException();
					ULS.SendTraceTag(1450528u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioServiceLoadBalancer.Context.AttachEndpoint: Exception={0}", ex);
					throw ex;
				}
				endpoint = hashRingInstance.GetEndpoint(fileUrl);
				return;
			}
			throw new InvalidOperationException();
		}

		public override void EndOperation()
		{
			VisioServiceLoadBalancer.EndOperation(this);
		}
	}

	internal sealed class Endpoint
	{
		private readonly Uri address;

		private long failedStatusExpirationTicks;

		public Uri Address => address;

		public SPServiceLoadBalancerStatus Status
		{
			get
			{
				long num = Interlocked.Read(ref failedStatusExpirationTicks);
				if (num != 0 && num >= DateTime.UtcNow.Ticks)
				{
					return (SPServiceLoadBalancerStatus)1;
				}
				return (SPServiceLoadBalancerStatus)0;
			}
			set
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Expected I4, but got Unknown
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Invalid comparison between Unknown and I4
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				switch ((int)value)
				{
				case 0:
					if ((int)Status == 1)
					{
						Interlocked.Exchange(ref failedStatusExpirationTicks, 0L);
						ULS.SendTraceTag(1450529u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Endpoint.set_Status(Address={0}, Status={1})", address, (object)(SPServiceLoadBalancerStatus)0);
					}
					break;
				case 1:
					if ((int)Status == 0)
					{
						long ticks = DateTime.UtcNow.Add(FailedStatusDuration).Ticks;
						Interlocked.Exchange(ref failedStatusExpirationTicks, ticks);
						ULS.SendTraceTag(1450530u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Endpoint.set_Status(Address={0}, Status={1})", address, (object)(SPServiceLoadBalancerStatus)1);
					}
					break;
				default:
					throw new ArgumentException(null, "value");
				}
			}
		}

		public Endpoint(Uri address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			this.address = address;
			failedStatusExpirationTicks = 0L;
		}
	}

	internal struct EndpointReplica : IComparable<EndpointReplica>
	{
		private readonly Endpoint endpoint;

		private readonly BigInteger hash;

		public Endpoint Endpoint => endpoint;

		private EndpointReplica(Endpoint endpoint, BigInteger hash)
		{
			this.endpoint = endpoint;
			this.hash = hash;
		}

		public static EndpointReplica Create(Endpoint endpoint, int index, Func<string, BigInteger> hashFunction)
		{
			string arg = endpoint.Address.AbsoluteUri + "?Index=" + index;
			BigInteger bigInteger = hashFunction(arg);
			return new EndpointReplica(endpoint, bigInteger);
		}

		public int CompareTo(EndpointReplica other)
		{
			return hash.CompareTo(other.hash);
		}

		internal static EndpointReplica FromHash(BigInteger hash)
		{
			return new EndpointReplica(null, hash);
		}
	}

	internal sealed class HashRing
	{
		private const int ReplicaFactor = 1000;

		private const string LocalHostString = "localhost";

		private const string CBHealthValidationVisioServicesProbeUserAgent = "CBHealthValidationVisioServicesProbe";

		internal FileMappingCacheService fileMappingCacheService;

		private static Func<string, BigInteger> hashFunction = ComputeHash;

		private static Endpoint localEndpoint;

		private static object localEndpointLock = new object();

		private Dictionary<Uri, Endpoint> endpoints;

		private EndpointReplica[] replicas;

		private HashRing(Dictionary<Uri, Endpoint> endpoints, EndpointReplica[] replicas)
		{
			if (endpoints == null)
			{
				throw new ArgumentNullException("endpoints");
			}
			switch (endpoints.Count)
			{
			case 0:
				throw new ArgumentException(null, "endpoints");
			case 1:
				if (replicas != null)
				{
					throw new ArgumentException(null, "replicas");
				}
				break;
			default:
				if (replicas == null)
				{
					throw new ArgumentNullException("replicas");
				}
				if (replicas.Length < endpoints.Count)
				{
					throw new ArgumentException(null, "replicas");
				}
				break;
			}
			this.endpoints = endpoints;
			this.replicas = replicas;
			try
			{
				fileMappingCacheService = new FileMappingCacheService();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19175320u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Exception while Creating the fileMappingCacheService{0}", ex.ToString());
			}
		}

		public static HashRing Update(HashRing source, IEnumerable<Uri> addresses)
		{
			Dictionary<Uri, Endpoint> dictionary = source?.endpoints;
			Dictionary<Uri, Endpoint> dictionary2 = UpdateEndpoints(dictionary, addresses);
			if (object.ReferenceEquals(dictionary2, dictionary))
			{
				return source;
			}
			if (dictionary2 == null || dictionary2.Count == 0)
			{
				ULS.SendTraceTag(1450531u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.Update: EndpointCount=0");
				return null;
			}
			if (dictionary2.Count == 1)
			{
				ULS.SendTraceTag(1450560u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.Update: EndpointCount=1");
				return new HashRing(dictionary2, null);
			}
			ULS.SendTraceTag(1450561u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.Update: EndpointCount={0}", dictionary2.Count);
			EndpointReplica[] array = CreateReplicas(dictionary2.Values);
			return new HashRing(dictionary2, array);
		}

		private Endpoint GetLocalEndPoint()
		{
			if (localEndpoint == null)
			{
				lock (localEndpointLock)
				{
					if (localEndpoint == null)
					{
						try
						{
							string machineName = Environment.MachineName;
							string hostName = Dns.GetHostEntry("localhost").HostName;
							IEnumerator<Endpoint> enumerator = endpoints.Values.GetEnumerator();
							while (enumerator.MoveNext())
							{
								string host = enumerator.Current.Address.Host;
								if (string.Compare(host, machineName, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(host, hostName, StringComparison.OrdinalIgnoreCase) == 0)
								{
									localEndpoint = enumerator.Current;
									ULS.SendTraceTag(8759123u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Found Local Visio Services instance = {0}", localEndpoint.Address);
									break;
								}
							}
						}
						catch (Exception ex)
						{
							localEndpoint = null;
							ULS.SendTraceTag(8759124u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioServiceLoadBalancer.getLocalEndPoint: Exception={0}", ex.Message);
						}
					}
				}
			}
			return localEndpoint;
		}

		public Endpoint GetEndpoint(Uri fileUrl)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Invalid comparison between Unknown and I4
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			Endpoint current;
			if (endpoints.Count == 1)
			{
				IEnumerator<Endpoint> enumerator = endpoints.Values.GetEnumerator();
				if (enumerator.MoveNext())
				{
					current = enumerator.Current;
					ULS.SendTraceTag(1450562u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.GetEndpoint(FileUrl={0}): Address={1}, Status={2}", fileUrl, current.Address, current.Status);
					return current;
				}
				throw new InvalidOperationException();
			}
			HttpContext current2 = HttpContext.Current;
			if (current2 != null && current2.Request != null && string.Compare(current2.Request.UserAgent, "CBHealthValidationVisioServicesProbe", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(8759125u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "The Request is coming from CircuitBreaker");
				current = GetLocalEndPoint();
				if (current != null)
				{
					return current;
				}
			}
			try
			{
				string text = fileMappingCacheService.Get(fileUrl.ToString());
				if (text != null)
				{
					ULS.SendTraceTag(19175321u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Cached Endpoint exists for the file:{0}", fileUrl.ToString());
					return new Endpoint(new Uri(text));
				}
				ULS.SendTraceTag(19175322u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Cached Endpoint does Not exist for the file:{0}", fileUrl.ToString());
				current = GetLocalEndPoint();
				fileMappingCacheService.Put(fileUrl.ToString(), current.Address.AbsoluteUri);
				ULS.SendTraceTag(19175323u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "File Mapping is added to Distributed Cache");
				return current;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19175324u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Exception while getting the file mapping from cache:{0}", ex.ToString());
			}
			BigInteger hash = hashFunction(fileUrl.AbsoluteUri);
			EndpointReplica value = EndpointReplica.FromHash(hash);
			int num = Array.BinarySearch(replicas, value);
			if (num < 0)
			{
				num = ~num;
				if (num == replicas.Length)
				{
					num = 0;
				}
			}
			current = replicas[num].Endpoint;
			Dictionary<Uri, Endpoint> dictionary = null;
			int num2 = 1;
			while ((int)current.Status == 1 && (dictionary == null || dictionary.Count < endpoints.Count) && num2 < replicas.Length)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<Uri, Endpoint>();
					dictionary.Add(current.Address, current);
					ULS.SendTraceTag(1450563u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.GetEndpoint(FileUrl={0}): Address={1}, Status={2}", fileUrl, current.Address, (object)(SPServiceLoadBalancerStatus)1);
				}
				else if (!dictionary.ContainsKey(current.Address))
				{
					dictionary.Add(current.Address, current);
					ULS.SendTraceTag(1450564u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.GetEndpoint(FileUrl={0}): Address={1}, Status={2}", fileUrl, current.Address, (object)(SPServiceLoadBalancerStatus)1);
				}
				checked
				{
					num++;
					if (num == replicas.Length)
					{
						num = 0;
					}
					current = replicas[num].Endpoint;
					num2++;
				}
			}
			ULS.SendTraceTag(1450565u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.GetEndpoint(FileUrl={0}): Address={1}, Status={2}", fileUrl, current.Address, current.Status);
			return current;
		}

		private static Dictionary<Uri, Endpoint> UpdateEndpoints(Dictionary<Uri, Endpoint> source, IEnumerable<Uri> addresses)
		{
			Dictionary<Uri, Endpoint> dictionary = new Dictionary<Uri, Endpoint>();
			bool flag = false;
			if (source == null)
			{
				foreach (Uri address in addresses)
				{
					dictionary[address] = new Endpoint(address);
				}
				flag = dictionary.Count > 0;
			}
			else
			{
				foreach (Uri address2 in addresses)
				{
					if (source.TryGetValue(address2, out var value))
					{
						dictionary[address2] = value;
						continue;
					}
					dictionary[address2] = new Endpoint(address2);
					flag = true;
				}
				if (!flag)
				{
					flag = dictionary.Count != source.Count;
				}
			}
			if (!flag)
			{
				return source;
			}
			return dictionary;
		}

		private static EndpointReplica[] CreateReplicas(IEnumerable<Endpoint> endpoints)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("HashRing.CreateReplicas()", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			checked
			{
				try
				{
					SortedSet<EndpointReplica> sortedSet = new SortedSet<EndpointReplica>();
					int num = 0;
					foreach (Endpoint endpoint in endpoints)
					{
						num++;
						for (int i = 0; i < 1000; i++)
						{
							EndpointReplica item = EndpointReplica.Create(endpoint, i, hashFunction);
							sortedSet.Add(item);
						}
					}
					if (num < 2)
					{
						throw new InvalidOperationException();
					}
					EndpointReplica[] array = new EndpointReplica[sortedSet.Count];
					int num2 = 0;
					foreach (EndpointReplica item2 in sortedSet)
					{
						array[num2] = item2;
						num2++;
					}
					ULS.SendTraceTag(1450566u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "HashRing.CreateReplicas(EnpointCount={0}): ReplicaCount={1}", num, array.Length);
					return array;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}

		private static BigInteger ComputeHash(string key)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(key);
			byte[] value;
			using (HashAlgorithm hashAlgorithm = MD5.Create())
			{
				value = hashAlgorithm.ComputeHash(bytes);
			}
			return new BigInteger(value);
		}
	}

	internal class FileMappingCacheService
	{
		private VisioServiceFileMappingCache cache = new VisioServiceFileMappingCache();

		internal FileMappingCacheService()
		{
		}

		public string Get(string key)
		{
			return ((SPDistributedCache)cache).GetObject<string>(key);
		}

		public void Put(string key, object value)
		{
			((SPDistributedCache)cache).Put(key, value);
		}

		public void Remove(string key)
		{
			((SPDistributedCache)cache).Remove(key);
		}
	}

	internal class VisioServiceFileMappingCache : SPDistributedCache
	{
		internal static TimeSpan Expiration = TimeSpan.FromMinutes(60.0);

		internal override Type ClassType => ((object)this).GetType();

		public VisioServiceFileMappingCache()
			: base("VisioServiceFileMappingCache", Expiration, (SPDistributedCacheContainerType)0, false)
		{
		}
	}

	private HashRing hashRing;

	private static readonly Guid DeferHashRingUpdateOnEndpointAddressesChangedKillSwitch = new Guid("7583b5ca-9f9c-488b-9b87-c559f853926e");

	public static TimeSpan FailedStatusDuration
	{
		get
		{
			string text = ConfigurationManager.AppSettings["FailedStatusDuration"];
			if (string.IsNullOrEmpty(text) || !byte.TryParse(text, out var result))
			{
				result = 10;
			}
			return TimeSpan.FromMinutes((int)result);
		}
	}

	internal HashRing HashRingInstance => hashRing;

	public VisioServiceLoadBalancer()
	{
	}

	public VisioServiceLoadBalancer(Uri serviceUri)
		: base(serviceUri)
	{
	}

	public override SPServiceLoadBalancerContext BeginOperation()
	{
		if (hashRing == null)
		{
			hashRing = HashRing.Update(hashRing, ((SPServiceLoadBalancer)this).EndpointAddresses);
		}
		return (SPServiceLoadBalancerContext)(object)new Context(this);
	}

	internal static void EndOperation(Context context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.Endpoint.Status = ((SPServiceLoadBalancerContext)context).Status;
	}

	protected override void OnEndpointAddressesChanged(object sender, EventArgs e)
	{
		((SPServiceLoadBalancer)this).OnEndpointAddressesChanged(sender, e);
		if (hashRing != null || SPKillSwitch.IsActivated(DeferHashRingUpdateOnEndpointAddressesChangedKillSwitch, "08/16/2016", "Visio_DeferHashRingUpdateOnEndpointAddressesChanged"))
		{
			hashRing = HashRing.Update(hashRing, ((SPServiceLoadBalancer)this).EndpointAddresses);
		}
	}
}
