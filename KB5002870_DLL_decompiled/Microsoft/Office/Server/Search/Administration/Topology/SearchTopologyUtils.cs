using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.HostController.WcfClient;
using Microsoft.Ceres.HostController.WcfTypes;
using Microsoft.Ceres.Monitoring.SearchTopology.Log;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTopologyUtils
{
	public static TimeSpan NodeActionTimeout = TimeSpan.FromMinutes(5.0);

	public static TimeSpan NodeActionSleep = TimeSpan.FromSeconds(5.0);

	private static readonly Guid JunoMultipleConstellationsKillSwitch = new Guid("2fcd3283-f235-4fe4-83af-0ce73f6dc3b7");

	private static readonly Guid PreferPrimaryAdminAsHost = new Guid("c82163f4-e495-41aa-bac5-99686419c0cf");

	internal static ISharePointConfigurationPersistenceLayer ConfigPersistenceLayerOverride { private get; set; }

	internal static bool IsSearchTopologyMainJobEnabled => SearchAdminUtils.IsSpo();

	internal static bool IsTopologySynchronizationInfoEnabled => SearchAdminUtils.IsSpo();

	public static WcfHostControllerClient ConnectHostController(string serverName)
	{
		return ConnectHostController(serverName, NodeActionTimeout, NodeActionSleep);
	}

	public static WcfHostControllerClient ConnectHostController(string serverName, TimeSpan nodeActionTimeout, TimeSpan nodeActionSleep, TimeSpan? wcfTimeout = null)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		Uri uri = new Uri(string.Format("net.tcp://{0}/ceres/hostcontroller/nettcp", serverName, 17001));
		SharePointServiceConfigurator sharePointServiceConfigurator = new SharePointServiceConfigurator();
		DuplexChannelFactory<IHostController> duplexChannelFactory = ((!wcfTimeout.HasValue) ? WcfClientConfiguration.CreateDefaultChannelFactory(uri, true) : WcfClientConfiguration.CreateDefaultChannelFactory(uri, true, wcfTimeout.Value, wcfTimeout.Value));
		SearchRuntimeService service = SearchRuntimeService.GetService(SPFarm.Local);
		EndpointAddress endpointAddress = ((!((SPPersistedObject)(object)service != (SPPersistedObject)null) || !((SPPersistedObject)(object)((SPWindowsService)service).ProcessIdentity != (SPPersistedObject)null) || ((SPWindowsService)service).ProcessIdentity.Username == null) ? new EndpointAddress(uri) : new EndpointAddress(uri, EndpointIdentity.CreateUpnIdentity(((SPWindowsService)service).ProcessIdentity.Username)));
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			WcfHostControllerClient val = null;
			bool flag = true;
			try
			{
				val = new WcfHostControllerClient(duplexChannelFactory, (WcfServiceConfigurator)(object)sharePointServiceConfigurator, endpointAddress, TimeSpan.FromMinutes(1.0));
				IHostController hostController = val.HostController;
				hostController.GetHostInformation();
				flag = false;
				return val;
			}
			catch (CommunicationException)
			{
				if (stopwatch.ElapsedMilliseconds > nodeActionTimeout.Milliseconds)
				{
					ULS.SendTraceTag(34451468u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Timed out after [{0}] seconds connecting to HostController at [{1}]", nodeActionTimeout.TotalSeconds, serverName);
					throw;
				}
				Thread.Sleep(nodeActionSleep.Milliseconds);
			}
			finally
			{
				if (val != null && flag)
				{
					val.Dispose();
				}
			}
		}
	}

	public static bool DeleteAllActiveNodes(SearchServiceApplication searchApp)
	{
		return DeleteAllActiveNodes(searchApp, GenerateSystemName(searchApp.ApplicationName), ignoreFlights: true);
	}

	public static bool DeleteAllActiveNodes(SearchServiceApplication searchApp, string systemName, bool ignoreFlights = false)
	{
		if (!ignoreFlights && IsSearchTopologyMainJobEnabled)
		{
			return RequestAndWaitForRemovalAllJunoNodes(searchApp, systemName);
		}
		bool result = true;
		try
		{
			IEnumerable<SPServer> searchTopologyServers = GetSearchTopologyServers(searchApp, systemName);
			result = RemoveAllNodes(searchTopologyServers, systemName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(590177557u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DeleteAllActiveNodes failed for {0}. Exception : {1}", systemName, ex);
		}
		return result;
	}

	internal static bool RequestAndWaitForRemovalAllJunoNodes(SearchServiceApplication searchApp, string systemName)
	{
		if (!(searchApp.Topologies.FirstOrDefault((ISearchTopology t) => t.ConstellationName.Equals(systemName) && t.TopologyId != default(Guid)) is SearchTopology searchTopology))
		{
			string text = $"There is no topology with constellationName: {systemName} and non empty TopologyId. Removal operation aborted.";
			ULS.SendExceptionTag(20739159u, ULSCat.msoulscat_SEARCH_Admin, null, text);
			throw new InvalidTopologyOperationException(text);
		}
		Guid removalOperationId = searchTopology.RequestRemoval(string.Empty);
		SharepointJobUtilities.RunOperationWithRetries($"Waiting for RequestedTopologyRemoval-{removalOperationId}", () => searchApp.SearchTopologyManager.IsSearchTopologyOperationFinished(removalOperationId, systemName), TimeSpan.FromMinutes(30.0), TimeSpan.FromSeconds(10.0));
		SearchTopologyMainJobData instance = SearchTopologyMainJobData.GetInstance(searchApp, JobOperationType.TopologyRemoveAllNodes, systemName);
		if (instance.GetJobResult("cleanupCompletelySuccessful") == null)
		{
			string text2 = $"RemoveAllJuno nodes finished unexpectedly, there is no JobResult for constellation: {systemName}. Futher operations aborted.";
			ULS.SendExceptionTag(20739160u, ULSCat.msoulscat_SEARCH_Admin, null, text2);
			throw new InvalidTopologyOperationException(text2);
		}
		bool flag = Convert.ToBoolean(instance.GetJobResult("cleanupCompletelySuccessful"));
		ULS.SendTraceTag(20739161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RequestAndWaitForRemovalAllJunoNodes for System Name {0} finished with result {1}", systemName, flag);
		return flag;
	}

	public static bool RemoveAllNodes(Guid operationId, SearchServiceApplication application, IEnumerable<SPServer> farmServers, string constellationName)
	{
		bool result = false;
		try
		{
			ISearchTopologyOperationStatus instance = SearchSynchronizationProxy.GetInstance(application, constellationName);
			instance.UpdateOperationState(TopologyOperationState.InProgress, operationId, force: true);
			result = RemoveAllNodes(farmServers, constellationName);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20739162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology RemoveAllNodes failed for Constellation {0}. Re-throw Exception : {1}", constellationName, ex3);
			throw;
		}
		finally
		{
			ISearchTopologyOperationStatus instance2 = SearchSynchronizationProxy.GetInstance(application, constellationName);
			instance2.ClearOperation();
			ISearchTopologyOperationsQueue instance3 = SearchTopologyOperationsQueue.GetInstance(application, constellationName);
			instance3.RemoveOperation(operationId);
		}
		return result;
	}

	internal static bool RemoveAllNodes(IEnumerable<SPServer> farmServers, string systemName)
	{
		ULS.SendTraceTag(1861572u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing all nodes under system '{0}'", systemName);
		bool cleanupCompletelySuccessful = true;
		ULS.SendTraceTag(1861573u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Timer-RunCleanupAllActiveNodes - Trying to acquire lock [SearchTopology.StaticMutex]");
		lock (SearchTopology.StaticMutex)
		{
			ULS.SendTraceTag(1861574u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Timer-RunCleanupAllActiveNodes - Got the lock [SearchTopology.StaticMutex]");
			Parallel.ForEach(farmServers, delegate(SPServer farmServer)
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				try
				{
					SearchRuntimeServiceInstance serviceInstanceOnServer = SearchAdminUtils.GetServiceInstanceOnServer<SearchRuntimeServiceInstance>(((SPPersistedObject)farmServer).Name);
					if ((SPPersistedObject)(object)serviceInstanceOnServer == (SPPersistedObject)null || (int)((SPPersistedObject)serviceInstanceOnServer).Status != 0)
					{
						ULS.SendTraceTag(1861575u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HostController Service not found or not provisioned in server {0}", ((SPPersistedObject)farmServer).Name);
						return;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1861576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not find HostController Service in server {0}. Skipping the server. {1}", ((SPPersistedObject)farmServer).Name, ex);
					return;
				}
				ULS.SendTraceTag(1861577u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connecting to Server {0}", ((SPPersistedObject)farmServer).Name);
				WcfHostControllerClient val = null;
				try
				{
					val = ConnectHostController(((SPPersistedObject)farmServer).Name);
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendExceptionTag(1861582u, ULSCat.msoulscat_SEARCH_Admin, ex4, "Failed to connect to Host Controller in server {0}", ((SPPersistedObject)farmServer).Name);
					cleanupCompletelySuccessful = false;
				}
				try
				{
					if (val != null)
					{
						IHostController hostController = val.HostController;
						hostController.RemoveSystem(systemName);
					}
					else
					{
						cleanupCompletelySuccessful = false;
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex7)
				{
					ULS.SendExceptionTag(2412562u, ULSCat.msoulscat_SEARCH_Admin, ex7, "Failed to completely remove all node folders in the system {0} in server {1}", systemName, ((SPPersistedObject)farmServer).Name);
					cleanupCompletelySuccessful = false;
				}
				finally
				{
					if (val != null)
					{
						val.Dispose();
					}
				}
			});
		}
		ULS.SendTraceTag(1861583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Timer-RunCleanupAllActiveNodes - Released the lock [SearchTopology.StaticMutex]");
		return cleanupCompletelySuccessful;
	}

	internal static IEnumerable<SPServer> GetSearchTopologyServers(SearchServiceApplication searchApp, string constellationName)
	{
		ULS.SendTraceTag(19011225u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Searching servers that contain/contained topology components for constellation : {0}", constellationName);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ISearchTopology item in searchApp.Topologies.Where((ISearchTopology topology) => topology.ConstellationName.Equals(constellationName)))
		{
			foreach (string item2 in from t in item.GetComponents()
				select t.ServerName)
			{
				if (!string.IsNullOrEmpty(item2) && !hashSet.Contains(item2))
				{
					hashSet.Add(item2);
				}
			}
		}
		ULS.SendTraceTag(19011226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found {1} servers that are used/using by constellation : {0}", constellationName, hashSet.Count);
		ULS.SendTraceTag(19011227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Servers ({1}) that belong to constellation : {0}", constellationName, string.Join("; ", hashSet));
		return hashSet.Select((string serverName) => ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverName));
	}

	public static void DeleteMainJob(SearchServiceApplication searchApp, ISearchTopology topology)
	{
		SearchTopologyMainJobDefinition existingJob = SearchTopologyMainJobDefinition.GetExistingJob(searchApp, topology.ConstellationName);
		if ((SPPersistedObject)(object)existingJob != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(23458310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Deleted mainjob [{0}]", existingJob);
			((SPPersistedObject)existingJob).Delete();
		}
		else
		{
			ULS.SendTraceTag(23458311u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No mainjob exists for constellation [{0}]", topology.ConstellationName);
		}
	}

	public static void RelocateTopologyOperation(SearchServiceApplication searchApp, ISearchTopology topology)
	{
		ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(searchApp, topology.ConstellationName);
		SearchTopologyOperation searchTopologyOperation = instance.PeekOperation();
		string hostname = searchTopologyOperation.Hostname;
		SearchTopologyOperation searchTopologyOperation2 = searchTopologyOperation.CloneWithNewIdentifiedHost(searchApp);
		string hostname2 = searchTopologyOperation2.Hostname;
		if (hostname2 != hostname)
		{
			instance.RequeueOperation(searchTopologyOperation.OperationId, searchTopologyOperation2);
			ULS.SendTraceTag(23458312u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Moved job [{0}] from [{1}] to [{2}]", searchTopologyOperation2, hostname, hostname2);
		}
		else
		{
			ULS.SendTraceTag(23458313u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Job [{0}] was recreated on same server [{1}]. Consider excluding [{1}]", searchTopologyOperation, hostname);
		}
	}

	internal static List<SPServer> GetAppropriateServersForTopologyOperations()
	{
		List<SPServer> list = ((IEnumerable<SPServer>)SPFarm.Local.Servers).Where(delegate(SPServer s)
		{
			IEnumerable<SPServiceInstance> enumerable = ((IEnumerable<SPServiceInstance>)s.ServiceInstances).Where((SPServiceInstance ssi) => (int)((SPPersistedObject)ssi).Status == 0);
			bool flag = false;
			bool flag2 = false;
			foreach (SPServiceInstance item in enumerable)
			{
				if (((SPPersistedObject)item.Service).Name.Equals("SPTimerV4"))
				{
					flag = true;
				}
				else if (((SPPersistedObject)item.Service).Name.Equals("SPSearchHostController"))
				{
					flag2 = true;
				}
				else if (flag && flag2)
				{
					break;
				}
			}
			return flag && flag2;
		}).ToList();
		ULS.SendTraceTag(20739163u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Servers available for topology operations : {0}", string.Join("; ", list.Select((SPServer s) => s.Address)));
		return list;
	}

	internal static string GetPrimaryAdmin(ISearchTopology topology)
	{
		string text = null;
		try
		{
			SystemClient systemClient = topology.GetSystemClient();
			try
			{
				text = ((AbstractSystemClient)systemClient).SystemManagerLocations.First().Host;
				text = text.ToUpper();
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34927827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to Find Primary Admin for ConstellationName: {0} with Exception: {1}", topology.ConstellationName, ex.Message);
		}
		return text;
	}

	internal static List<string> GetPrioritisedServersForTopologyOperations(ISearchTopology topology)
	{
		List<string> list = new List<string>();
		foreach (ISearchComponent component in topology.GetComponents())
		{
			string serverName = component.ServerName;
			if (!string.IsNullOrWhiteSpace(serverName) && !list.Contains(serverName))
			{
				if (component is AdminComponent)
				{
					list.Insert(0, serverName);
				}
				else
				{
					list.Add(serverName);
				}
			}
		}
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			string address = item.Address;
			if (!list.Contains(address) && !string.IsNullOrWhiteSpace(address))
			{
				list.Add(address);
			}
		}
		if (!SPKillSwitch.IsActivated(PreferPrimaryAdminAsHost, "9/1/2018", "Fast_TWS_SBC_hkbrten Prefer Primary Admin for Topology Operations"))
		{
			string primaryAdmin = GetPrimaryAdmin(topology);
			ULS.SendTraceTag(34927828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Prioritizing primary admin [{0}]", primaryAdmin);
			if (!string.IsNullOrWhiteSpace(primaryAdmin))
			{
				list.Remove(primaryAdmin);
				list.Insert(0, primaryAdmin);
			}
		}
		return list;
	}

	public static void CleanupOrphanNodesInSystem(SearchServiceApplication searchApp)
	{
		CleanupOrphanNodesInSystem(searchApp, searchApp.ActiveTopology);
	}

	public static void CleanupOrphanNodesInSystem(SearchServiceApplication searchApp, ISearchTopology searchTopology)
	{
		lock (SearchTopology.StaticMutex)
		{
			IEnumerable<string> nodesInConstellation = GetConstellationNodeNames(searchApp.SearchTopologyManager, searchTopology.ConstellationName);
			string systemName = searchTopology.ConstellationName;
			ULS.SendTraceTag(2412686u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Cleaning up Orphan nodes in system : {0}", systemName);
			Parallel.ForEach((IEnumerable<SPServer>)SPFarm.Local.Servers, delegate(SPServer farmServer)
			{
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				try
				{
					SearchRuntimeServiceInstance serviceInstanceOnServer = SearchAdminUtils.GetServiceInstanceOnServer<SearchRuntimeServiceInstance>(((SPPersistedObject)farmServer).Name);
					if ((SPPersistedObject)(object)serviceInstanceOnServer == (SPPersistedObject)null)
					{
						ULS.SendTraceTag(2412687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HostController Service not found in server {0}", ((SPPersistedObject)farmServer).Name);
						return;
					}
					if ((int)((SPPersistedObject)serviceInstanceOnServer).Status != 0)
					{
						ULS.SendTraceTag(2412688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HostController Service not online in server {0}", ((SPPersistedObject)farmServer).Name);
						return;
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2412689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not find HostController Service in server {0}. Skipping the server. Exception : {1}", ((SPPersistedObject)farmServer).Name, ex3);
					return;
				}
				ULS.SendTraceTag(2412690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connecting to Server {0}", ((SPPersistedObject)farmServer).Name);
				WcfHostControllerClient val = null;
				try
				{
					val = ConnectHostController(((SPPersistedObject)farmServer).Name, TimeSpan.FromSeconds(3.0), TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(5.0));
					IHostController hostController = val.HostController;
					ICollection<string> nodeNames = ((INodeManagement)hostController).GetNodeNames(systemName);
					ULS.SendTraceTag(2412692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format("[ HostController ] Nodes : {0}", string.Join(", ", nodeNames)));
					List<string> nodesInTopology = (from components in searchTopology.GetComponents()
						where components.ServerId.Equals(((SPPersistedObject)farmServer).Id) && components.GetType() != typeof(CrawlComponent)
						select components.Name).ToList();
					ULS.SendTraceTag(2412693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format("[ SearchTopology ] Nodes : {0}", string.Join(", ", nodesInTopology)));
					ULS.SendTraceTag(2412694u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format("[ Constellation ] Nodes : {0}", string.Join(", ", nodesInConstellation)));
					IEnumerable<string> enumerable = nodeNames.Where((string x) => !nodesInTopology.Any((string text) => text.Equals(x)) && !nodesInConstellation.Contains(x));
					if (enumerable.Count() > 0)
					{
						ULS.SendTraceTag(2412695u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} orphan nodes detected in server {1}. Orphan nodes : [ {2} ]", enumerable.Count(), ((SPPersistedObject)farmServer).Name, string.Join(", ", enumerable));
					}
					foreach (string item in enumerable)
					{
						ULS.SendTraceTag(2412696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing Orphan node {0} from server {1} under system {2}", item, ((SPPersistedObject)farmServer).Name, systemName);
						try
						{
							((INodeManagement)hostController).KillNode(systemName, item);
							((INodeManagement)hostController).RemoveNode(systemName, item);
						}
						catch (Exception)
						{
							ULS.SendTraceTag(2412697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to remove Orphan node {0} from server {1} under system {2}", item, ((SPPersistedObject)farmServer).Name, systemName);
						}
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(2412691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to connect to Host controller in Server : {0}. Exception : {1}", ((SPPersistedObject)farmServer).Name, ex7);
				}
				finally
				{
					if (val != null)
					{
						val.Dispose();
					}
				}
			});
			ULS.SendTraceTag(2412698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Cleanup of orphan nodes completed in system : {0}", systemName);
		}
	}

	public static void CleanupOrphanSystem(SearchServiceInstance searchServiceInstance)
	{
		ULS.SendTraceTag(18384912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Will not run CleanupOrphanSystem when JunoMultipleConstellations is enabled to avoid creating high SQL load");
	}

	public static IEnumerable<string> GetAllSystemNames()
	{
		List<string> list = new List<string>();
		foreach (SearchServiceApplication searchServiceApplication in SearchService.GetService(SPFarm.Local).SearchServiceApplications)
		{
			list.AddRange(searchServiceApplication.ActiveTopologies.Select((ISearchTopology c) => c.ConstellationName).ToList());
		}
		return list;
	}

	public static IEnumerable<string> GetConstellationNodeNames(ISearchTopologyManager manager)
	{
		return GetConstellationNodeNames(manager, manager.SystemName);
	}

	public static IEnumerable<string> GetConstellationNodeNames(ISearchTopologyManager manager, string constellationName)
	{
		List<string> list = new List<string>();
		ISharePointConfigurationPersistenceLayer configPersistenceLayer = GetConfigPersistenceLayer(manager.SearchApplicationAccessor.ApplicationName, constellationName);
		long highestVersionNumber = configPersistenceLayer.GetHighestVersionNumber("AdminComponent", "Constellation");
		string text = configPersistenceLayer.RetrieveConfigurationFromDatabaseAsString("AdminComponent", highestVersionNumber, "Constellation");
		if (text == null)
		{
			return list;
		}
		using XmlReader reader = CreateNonResolvingXmlReaderReadingFromString(text);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("node");
		for (int i = 0; i < elementsByTagName.Count; i++)
		{
			XmlNode xmlNode = elementsByTagName[i];
			if (xmlNode != null && xmlNode.Attributes != null)
			{
				list.Add(xmlNode.Attributes["name"].Value);
			}
		}
		return list;
	}

	internal static void ValidateMultipleConstellationNameAndType(string name, ConstellationTypes type)
	{
		if (type != ConstellationTypes.Index && name.StartsWith("i", ignoreCase: false, CultureInfo.InvariantCulture))
		{
			string message = "A non-Index type topology can not have a name starting with 'i'. ConstellationName:" + name;
			throw new InvalidTopologyException(message);
		}
		if (type == ConstellationTypes.Index && !name.StartsWith("i", ignoreCase: false, CultureInfo.InvariantCulture))
		{
			string message2 = "An Index type topology must have a name starting with 'i'. ConstellationName:" + name;
			throw new InvalidTopologyException(message2);
		}
	}

	private static ISharePointConfigurationPersistenceLayer GetConfigPersistenceLayer(string applicationName, string constellationName)
	{
		return ConfigPersistenceLayerOverride ?? new SharePointConfigurationPersistenceLayer(applicationName, constellationName);
	}

	private static XmlReader CreateNonResolvingXmlReaderReadingFromString(string constellationData)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.CloseInput = true;
		XmlReaderSettings settings = xmlReaderSettings;
		return XmlReader.Create(new StringReader(constellationData), settings);
	}

	public static string GenerateSystemName(string searchAppName)
	{
		using HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA256");
		byte[] bytes = Encoding.UTF8.GetBytes(searchAppName);
		byte[] array = hashAlgorithm.ComputeHash(bytes);
		return BitConverter.ToString(array, 1, 3).Replace("-", "");
	}

	public static bool IsServerAlive(string serverName)
	{
		Ping ping = new Ping();
		PingOptions pingOptions = new PingOptions();
		pingOptions.DontFragment = true;
		string s = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		int timeout = 120;
		PingReply pingReply = ping.Send(serverName, timeout, bytes, pingOptions);
		if (pingReply != null)
		{
			return pingReply.Status == IPStatus.Success;
		}
		return false;
	}

	internal static void ValidateHostControllerStatusOnSearchHosts(List<Component> components)
	{
		List<string> list = new List<string>();
		foreach (string item in components.Select((Component component) => component.ServerName).Distinct())
		{
			if (ApplicationAdminLayer.IsHostControllerRunningOnServer(item))
			{
				ULS.SendTraceTag(2397789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Successfully connect to Hostcontroller on server {0}.", item);
				continue;
			}
			StartHostControllerOnServer(item, force: true);
			if (!ApplicationAdminLayer.IsHostControllerRunningOnServer(item))
			{
				ULS.SendTraceTag(2397790u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Can't connect to Hostcontroller on server {0} after explicitly provisioning the service instance.", item);
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			if (!AdminNodesHostsReadyForRestore(components, list))
			{
				throw new InvalidOperationException("Hostcontroller services in all Admin nodes hosts can’t be accessed.");
			}
			if (!IndexNodesHostsReadyForRestore(components, list))
			{
				throw new InvalidOperationException("All Hostcontroller services in one or more index cluster can't be accessed.");
			}
		}
	}

	internal static void ValidateHostControllerStatusForConfigOnlyRestore(string serverName)
	{
		if (serverName == null)
		{
			throw new ArgumentNullException(serverName);
		}
		if (ApplicationAdminLayer.IsHostControllerRunningOnServer(serverName))
		{
			ULS.SendTraceTag(2397791u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Successfully connect to Hostcontroller on server {0}.", serverName);
			return;
		}
		StartHostControllerOnServer(serverName, force: true);
		if (!ApplicationAdminLayer.IsHostControllerRunningOnServer(serverName))
		{
			throw new InvalidOperationException("Can't connect to Hostcontroller on Admin component machine.");
		}
		ULS.SendTraceTag(2397792u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Successfully connect to Hostcontroller on server {0} after explicitly provisioning the service instance.", serverName);
	}

	private static void StartHostControllerOnServer(string serverName, bool force)
	{
		try
		{
			ApplicationAdminLayer.StartHostControllerOnServer(serverName, force);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2397793u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to provision SearchRuntimeServiceInstance on host {0}.\n{1}", serverName, ex3);
		}
	}

	private static bool AdminNodesHostsReadyForRestore(List<Component> components, List<string> unResponsiveHosts)
	{
		foreach (Component item in components.Where((Component component) => component.GetType() == typeof(AdminComponent)))
		{
			if (unResponsiveHosts.Contains(item.ServerName))
			{
				ULS.SendTraceTag(2397794u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not connect to Hostcontroller on Admin node host {0}.", item.ServerName);
				continue;
			}
			return true;
		}
		return false;
	}

	private static bool IndexNodesHostsReadyForRestore(List<Component> components, List<string> unResponsiveHosts)
	{
		IEnumerable<Component> enumerable = components.Where((Component component) => component.GetType() == typeof(IndexComponent));
		IEnumerable<string> enumerable2 = enumerable.Select((Component indexComponent) => indexComponent.Properties["IndexPartitionOrdinal"]).Distinct();
		bool flag = false;
		foreach (string item in enumerable2)
		{
			foreach (Component item2 in enumerable)
			{
				if (item2.Properties["IndexPartitionOrdinal"].Equals(item))
				{
					if (!unResponsiveHosts.Contains(item2.ServerName))
					{
						flag = true;
						break;
					}
					flag = false;
					ULS.SendTraceTag(2397795u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not connect to Hostcontroller in Index node host {0} : Index cluster {1}.", item2.ServerName, item);
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(2397824u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not connect to any Hostcontroller in Index cluster {0}.", item);
				return false;
			}
		}
		return flag;
	}

	public static IEnumerable<Component> GetDiff(ISearchTopology topologyA, ISearchTopology topologyB)
	{
		List<Component> source = topologyA.GetComponents().Cast<Component>().ToList();
		List<Component> previousTopologyComponents = topologyB.GetComponents().Cast<Component>().ToList();
		return source.Where((Component x) => !previousTopologyComponents.Any(x.EqualsDeployment));
	}

	internal static void StartSearchQueryAndSiteSettingsServiceInstance(string serverName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SearchQueryAndSiteSettingsServiceInstance serviceInstanceOnServer = SearchAdminUtils.GetServiceInstanceOnServer<SearchQueryAndSiteSettingsServiceInstance>(serverName);
			if ((SPPersistedObject)(object)serviceInstanceOnServer != (SPPersistedObject)null && (int)((SPPersistedObject)serviceInstanceOnServer).Status != 0)
			{
				List<SearchQueryAndSiteSettingsServiceInstance> list = new List<SearchQueryAndSiteSettingsServiceInstance>();
				list.Add(serviceInstanceOnServer);
				SearchAdminUtils.StartServiceInstanceProvisioning<SearchQueryAndSiteSettingsServiceInstance>((IEnumerable<SearchQueryAndSiteSettingsServiceInstance>)list);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4495494u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Got exception when attempting to start Search Query and Site Settings Service instance on server {0}: {1}", serverName, ex);
		}
	}

	internal static void SynchronizeSearchTopologyCommonInner(SearchTopology targetTopology, SearchServiceApplication application, List<Exception> exceptions, BootstrapReliabilityMonitor existingMonitor = null, SearchTopologyEvent existingEvent = null)
	{
		if (targetTopology == null)
		{
			throw new InvalidTopologyException("The search topology instance is null for : " + ((SPPersistedObject)application).DisplayName);
		}
		int count = exceptions.Count;
		ULS.SendTraceTag(20739164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopology common operations started for : {0} with  Constellation {1}. Errors before sync started : {2}.", ((SPPersistedObject)application).DisplayName, targetTopology.ConstellationName, count);
		SearchTopologyEvent searchTopologyMonitorEvent = ((existingEvent != null) ? existingEvent : SearchTopologyDescriptiveMonitoringUtil.CreateSearchTopologyEvent(targetTopology));
		BootstrapReliabilityMonitor val = ((existingMonitor != null) ? existingMonitor : SearchTopologyDescriptiveMonitoringUtil.GetSynchronizeScenario().StartMonitor());
		try
		{
			try
			{
				targetTopology.RetryPendingRollback();
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20739165u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Topology Rollback failed as part of SynchronizeSearchTopologyCommon. Will try again. Meanwhile, topology activation will not be possible, constellation {0}: {1}", targetTopology.ConstellationName, ex2);
				exceptions.Add(ex2);
				SearchTopologyDescriptiveMonitoringUtil.UnexpectedFailure(val, searchTopologyMonitorEvent, SearchTopologyDescriptiveMonitoringUtil.SynchronizeRollback, targetTopology);
			}
			try
			{
				if (targetTopology.ComponentCount <= 0)
				{
					ULS.SendTraceTag(20739166u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping Topology Synchronize as part of SynchronizeSearchTopologyCommon. The active topology does not have any Components, constellation {0}.", targetTopology.ConstellationName);
					SearchTopologyDescriptiveMonitoringUtil.UnexpectedFailure(val, searchTopologyMonitorEvent, SearchTopologyDescriptiveMonitoringUtil.NoComponents, targetTopology);
				}
				else if (targetTopology.State == SearchTopologyState.Active)
				{
					targetTopology.Synchronize();
				}
				else
				{
					ULS.SendTraceTag(20739167u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not performing search topology synchronize as part of SynchronizeSearchTopologyCommon for application '{0}' with non-active topology '{1}'", ((SPPersistedObject)application).DisplayName, targetTopology);
					SearchTopologyDescriptiveMonitoringUtil.UnexpectedFailure(val, searchTopologyMonitorEvent, SearchTopologyDescriptiveMonitoringUtil.NotActive, targetTopology);
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(20739168u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to synchronize Search Topology as part of SynchronizeSearchTopologyCommon, constellation {0}: {1}", targetTopology.ConstellationName, ex5);
				exceptions.Add(ex5);
				SearchTopologyDescriptiveMonitoringUtil.UnexpectedFailure(val, searchTopologyMonitorEvent, SearchTopologyDescriptiveMonitoringUtil.SynchronizeActivate, targetTopology);
			}
			try
			{
				CleanupOrphanNodesInSystem(application, targetTopology);
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(20739169u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to cleanup orphan nodes as part of SynchronizeSearchTopologyCommon, constellation {0}: {1}", targetTopology.ConstellationName, ex7);
				exceptions.Add(ex7);
				SearchTopologyDescriptiveMonitoringUtil.UnexpectedFailure(val, searchTopologyMonitorEvent, SearchTopologyDescriptiveMonitoringUtil.SynchronizeCleanupOrphanNode, targetTopology);
			}
			if (exceptions.Count == count && val != existingMonitor)
			{
				SearchTopologyDescriptiveMonitoringUtil.Success(val, searchTopologyMonitorEvent, targetTopology);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(20739170u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopology common operations finished for : {0} with  Constellation {1}. Errors occured during sync : {2}.", ((SPPersistedObject)application).DisplayName, targetTopology.ConstellationName, exceptions.Count - count);
	}

	internal static void SynchronizeSearchTopologyCommon(SearchTopology targetTopology, SearchServiceApplication application, List<Exception> exceptions, Guid operationId, bool clearOperationWhenFinished = false)
	{
		try
		{
			ISearchTopologyOperationStatus instance = SearchSynchronizationProxy.GetInstance(application, targetTopology.ConstellationName);
			instance.UpdateOperationState(TopologyOperationState.InProgress, operationId, force: true);
			SynchronizeSearchTopologyCommonInner(targetTopology, application, exceptions);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20739171u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Topology SynchronizeSearchTopologyCommon failed for Topology ID : {0}, constellation {1}. Re-throwing Exception : {2}", targetTopology.TopologyId, targetTopology.ConstellationName, ex3);
			throw;
		}
		finally
		{
			if (clearOperationWhenFinished)
			{
				ISearchTopologyOperationStatus instance2 = SearchSynchronizationProxy.GetInstance(application, targetTopology.ConstellationName);
				instance2.ClearOperation();
				ISearchTopology searchTopology = application.ActiveTopologies.First((ISearchTopology t) => t.ConstellationName.Equals(targetTopology.ConstellationName));
				ISearchTopologyOperationsQueue instance3 = SearchTopologyOperationsQueue.GetInstance(application, searchTopology.ConstellationName);
				if (searchTopology.VerifyIfSynchronizeShouldExecute())
				{
					SearchTopologySyncOperation operationToAdd = new SearchTopologySyncOperation(searchTopology, string.Empty);
					instance3.RequeueOperation(operationId, operationToAdd);
				}
				else
				{
					instance3.RemoveOperation(operationId);
				}
			}
		}
	}

	internal static void SynchronizeFullSearchTopology(SearchTopology targetTopology, SearchServiceApplication application, List<Exception> exceptions, Guid operationId)
	{
		try
		{
			ISearchTopologyOperationStatus instance = SearchSynchronizationProxy.GetInstance(application, targetTopology.ConstellationName);
			instance.UpdateOperationState(TopologyOperationState.InProgress, operationId, force: true);
			SynchronizeFullSearchTopologyInner(targetTopology, application, exceptions);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20739200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Topology SynchronizeFullSearchTopology failed for Topology ID : {0}, constellation {1}. Re-throwing Exception : {2}", targetTopology.TopologyId, targetTopology.ConstellationName, ex3);
			throw;
		}
		finally
		{
			ISearchTopologyOperationStatus instance2 = SearchSynchronizationProxy.GetInstance(application, targetTopology.ConstellationName);
			instance2.ClearOperation();
			ISearchTopology searchTopology = application.ActiveTopologies.First((ISearchTopology t) => t.ConstellationName.Equals(targetTopology.ConstellationName));
			ISearchTopologyOperationsQueue instance3 = SearchTopologyOperationsQueue.GetInstance(application, searchTopology.ConstellationName);
			if (searchTopology.VerifyIfSynchronizeShouldExecute())
			{
				SearchTopologySyncOperation operationToAdd = new SearchTopologySyncOperation(searchTopology, string.Empty);
				instance3.RequeueOperation(operationId, operationToAdd);
			}
			else
			{
				instance3.RemoveOperation(operationId);
			}
		}
	}

	internal static void SynchronizeFullSearchTopologyInner(SearchTopology activeTopology, SearchServiceApplication application, List<Exception> exceptions)
	{
		if (activeTopology == null)
		{
			throw new InvalidTopologyException("The search topology instance is null for : " + ((SPPersistedObject)application).DisplayName);
		}
		int count = exceptions.Count;
		ULS.SendTraceTag(20739201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SynchronizeFullSearchTopology started for : {0} with  Constellation {1}. Errors before sync started : {2}.", ((SPPersistedObject)application).DisplayName, activeTopology.ConstellationName, count);
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
		SearchTopologyEvent val = SearchTopologyDescriptiveMonitoringUtil.CreateSearchTopologyEvent(activeTopology, 0, 0, null, value);
		BootstrapReliabilityMonitor val2 = SearchTopologyDescriptiveMonitoringUtil.GetSynchronizeScenario().StartMonitor();
		try
		{
			if (activeTopology.State == SearchTopologyState.Active)
			{
				try
				{
					SynchronizeLegacyAdministrationComponent(application, activeTopology, value, value.DefaultIndexLocation);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20739202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to synchronize legacy admin as part of Synchronize Full SearchTopology: {0}", ex);
				}
			}
			else
			{
				ULS.SendTraceTag(20739203u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin synchronize as part of Synchronize Full SearchTopology, because the system has a Full topology in State {0} instead of Active", activeTopology.State);
			}
			SynchronizeSearchTopologyCommonInner(activeTopology, application, exceptions, val2, val);
			if (application.AdminComponent.Initialized && (SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)(object)value)
			{
				if (SearchRuntimeService.GetService(SPFarm.Local).PrimaryHostURL == null)
				{
					ULS.SendTraceTag(20739204u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Synchronize Full SearchTopology did not find any primary HostController set in the system.");
					ULS.SendMappedEventTag(20739205u, (ULSEventBase)(object)ULSEvent.eventSearch_PrimaryHostControllerUrlInvalid, new object[0]);
				}
				ULS.SendTraceTag(20739206u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SynchronizeFullSearchTopology finished for : {0} with  Constellation {1}. Errors occurred during sync : {2}.", ((SPPersistedObject)application).DisplayName, activeTopology.ConstellationName, exceptions.Count - count);
			}
			else
			{
				ULS.SendTraceTag(20739207u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No sync actions were performed for : {0} with Full Constellation {1} because AdminComponent is not initialized.", ((SPPersistedObject)application).DisplayName, activeTopology);
			}
			if (exceptions.Count == count)
			{
				SearchTopologyDescriptiveMonitoringUtil.Success(val2, val, activeTopology, 0, 0, value);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void SynchronizeLegacyAdministrationComponent(SearchServiceApplication ssa, SearchTopology activeTopology, SearchServiceInstance searchServiceInstance, string indexLocation)
	{
		ULS.SendTraceTag(20739208u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Synchronizing legacy admin");
		if (ssa.SystemManagerLocations == null)
		{
			ULS.SendTraceTag(20739209u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin sync as there is no system manager location set");
			return;
		}
		SPServer localServer = ((SPServiceInstance)searchServiceInstance).Server;
		IEnumerable<AdminComponent> source = activeTopology.GetComponents().OfType<AdminComponent>();
		if (source.Count() <= 0)
		{
			ULS.SendTraceTag(20739210u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin sync as there is no admin components in the active topology");
			return;
		}
		if (!source.Any((AdminComponent x) => x.ServerId == ((SPPersistedObject)localServer).Id))
		{
			ULS.SendTraceTag(20739211u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin sync as there is no admin component running in this server");
			return;
		}
		SystemClient primarySystemManager = ssa.GetSystemClient();
		AdminComponent adminComponent;
		try
		{
			adminComponent = source.FirstOrDefault((AdminComponent x) => string.Equals(x.Name, ((AbstractSystemClient)primarySystemManager).NodeName, StringComparison.OrdinalIgnoreCase));
			if (adminComponent == null)
			{
				throw new InvalidOperationException("Could not find primary Admin component");
			}
		}
		finally
		{
			if (primarySystemManager != null)
			{
				((IDisposable)primarySystemManager).Dispose();
			}
		}
		if (((SPPersistedObject)localServer).Id != adminComponent.ServerId)
		{
			ULS.SendTraceTag(20739212u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin sync as primary admin is NOT in this server");
			return;
		}
		Microsoft.Office.Server.Search.Administration.AdminComponent adminComponent2 = ssa.AdminComponent;
		if (adminComponent2.ServerId == adminComponent.ServerId)
		{
			if (!adminComponent2.IsSearchAdminWebServiceInstanceRunning(SPServer.Local))
			{
				try
				{
					adminComponent2.EnsureAdminServiceInstance(SPServer.Local);
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(20739213u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SyncAdmin : SearchAdminWebServiceInstance could not be started in box : {0}", ((SPPersistedObject)SPServer.Local).Name);
					throw;
				}
			}
			ULS.SendTraceTag(20739214u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Skipping legacy admin sync as the legacy admin and primary admin are in the same server");
			return;
		}
		ULS.SendTraceTag(20739215u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Legacy admin not in the same server as primary admin. Moving legacy admin component from [{0}] to [{1}] where primary admin component is running", adminComponent2.ServerName, adminComponent.ServerName);
		if (!string.IsNullOrEmpty(adminComponent2.ServerName) && !IsServerAlive(adminComponent2.ServerName))
		{
			ULS.SendTraceTag(20739216u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The server {0} which had the legacy admin is not reachable.", adminComponent2.ServerName);
			ssa.SettingsSearchApi.ReportAdminComponentState(null, Guid.Empty, null, settingsInRegistry: true);
		}
		adminComponent2.RequestMove(searchServiceInstance, indexLocation);
		ULS.SendTraceTag(20739217u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Legacy admin moved to server {0} sucessfully.", adminComponent.ServerName);
	}

	public static void EnsureSearchQueryAndSiteSettingsServiceInstanceRunsOnHosts(IEnumerable<Component> components)
	{
		foreach (Component component in components)
		{
			StartSearchQueryAndSiteSettingsServiceInstance(component.ServerName);
		}
	}
}
