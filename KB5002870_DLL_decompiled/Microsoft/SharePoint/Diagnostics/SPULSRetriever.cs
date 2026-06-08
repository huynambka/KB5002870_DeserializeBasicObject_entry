using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPULSRetriever
{
	private const int DEFAULTFORWARDCHECKTIMEINMINUTES = 5;

	private const int DEFAULTMAXIMUMENTRIES = 1000;

	public int ForwardCheckTimeInMinutes { get; set; }

	public int MaximumEntries { get; set; }

	public DateTime StartTime { get; set; }

	public SPULSRetriever()
		: this(5, 1000, DateTime.MinValue)
	{
	}

	public SPULSRetriever(int forwardCheckTimeInMinutes, int maxEntries, DateTime startTime)
	{
		ForwardCheckTimeInMinutes = forwardCheckTimeInMinutes;
		MaximumEntries = maxEntries;
		StartTime = startTime;
	}

	public HashSet<string> GetMachinesFromScopes(IList<SPMonitoredScopeData> scopes)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (scopes != null && scopes.Count > 0)
		{
			foreach (SPMonitoredScopeData scope in scopes)
			{
				if (!hashSet.Contains(scope.Machine))
				{
					hashSet.Add(scope.Machine.ToUpperInvariant());
				}
				foreach (string machinesFromScope in GetMachinesFromScopes(scope.Children))
				{
					if (!hashSet.Contains(machinesFromScope))
					{
						hashSet.Add(machinesFromScope.ToUpperInvariant());
					}
				}
			}
		}
		return hashSet;
	}

	public IList<LogFileEntry> GetULSEntries(Guid correlationId)
	{
		CorrelationId correlationId2 = new CorrelationId(correlationId);
		List<LogFileEntry> list = new List<LogFileEntry>();
		SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
		List<SPServer> list2 = new List<SPServer>();
		HashSet<string> hashSet = new HashSet<string>();
		if (local != null && local.DataStore != null)
		{
			hashSet = GetMachinesFromScopes(local.DataStore.Get(correlationId));
		}
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			if (hashSet.Contains(server.Name) || server.EncodedServerId == correlationId2.MachineId)
			{
				list2.Add(server);
			}
		}
		if (list2.Count == 0)
		{
			list2.Add(SPServer.Local);
		}
		list.AddRange(GetULSEntriesFromServers(correlationId2, list2));
		if (hashSet.Count > 1)
		{
			list.Sort((LogFileEntry entry1, LogFileEntry entry2) => Comparer<DateTime>.Default.Compare(entry1.Timestamp, entry2.Timestamp));
		}
		return list;
	}

	private IList<LogFileEntry> GetULSEntriesFromServers(CorrelationId correlationId, IList<SPServer> servers)
	{
		List<LogFileEntry> list = new List<LogFileEntry>();
		foreach (SPServer server in servers)
		{
			try
			{
				List<LogFileEntry> collection = ((server.EncodedServerId != SPServer.RegistryEncodedServerId) ? GetULSEntriesFromRemoteServer(correlationId, server) : GetULSFromLocal(correlationId));
				list.AddRange(collection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1708418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot access ULS share on \\\\{0}\\logs. Error {1}", server.Name, ex.Message);
			}
		}
		return list;
	}

	private List<LogFileEntry> GetULSFromLocal(CorrelationId correlationId)
	{
		return GetEntriesFromLocation(correlationId, ULSLogFileProcessor.GetTraceDirectory());
	}

	private string GetULSLogShareName()
	{
		string text = string.Empty;
		SPWebService contentService = SPWebService.ContentService;
		SPDeveloperDashboardSettings developerDashboardSettings = contentService.DeveloperDashboardSettings;
		if (developerDashboardSettings != null)
		{
			text = developerDashboardSettings.ULSLogShare;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "Logs\\ULS";
		}
		return text;
	}

	private List<LogFileEntry> GetULSEntriesFromRemoteServer(CorrelationId correlationId, SPServer server)
	{
		return GetEntriesFromLocation(correlationId, "\\\\" + server.Name + "\\" + GetULSLogShareName());
	}

	private List<LogFileEntry> GetEntriesFromLocation(CorrelationId correlationId, string location)
	{
		DateTime dateTime = StartTime;
		if (correlationId.IsGeneratedFromServer)
		{
			dateTime = correlationId.Timestamp.AddSeconds(-1.0);
			if (dateTime < StartTime)
			{
				dateTime = StartTime;
			}
		}
		ULSLogFileProcessor.Configuration config = default(ULSLogFileProcessor.Configuration);
		config.File = null;
		config.Directory = location;
		config.ContextKey = null;
		config.AssembleMessages = true;
		config.ForwardScan = true;
		config.Filter = new ULSLogFileProcessor.FilterDefinition
		{
			StartTime = dateTime,
			Correlation = new Guid[1] { correlationId.Guid },
			EndTime = dateTime.AddMinutes(ForwardCheckTimeInMinutes),
			ExcludeNestedCorrelation = true,
			Level = ULSLogFileProcessor.TraceLevel.VerboseEx,
			EventIDIncluded = null,
			EventIDExcluded = null
		};
		ULSLogFileProcessor uLSLogFileProcessor = new ULSLogFileProcessor(config);
		IEnumerator<LogFileEntry> enumerator = uLSLogFileProcessor.GetRecords().GetEnumerator();
		int num = 0;
		List<LogFileEntry> list = new List<LogFileEntry>();
		while (enumerator.MoveNext() && num < MaximumEntries)
		{
			list.Add(enumerator.Current);
			num++;
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(8730502u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "GetEntriesFromLocation returns 0 entries. Location:{0}", location);
		}
		return list;
	}

	public IDiagnosticsDataservice GetChannel(SPServer server)
	{
		WebHttpBinding webHttpBinding = new WebHttpBinding();
		webHttpBinding.MaxReceivedMessageSize = 16777216L;
		webHttpBinding.Security.Mode = WebHttpSecurityMode.TransportCredentialOnly;
		string authenticationType = OperationContext.Current.ServiceSecurityContext.PrimaryIdentity.AuthenticationType;
		if (authenticationType.Equals("Negotiate", StringComparison.OrdinalIgnoreCase))
		{
			webHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
		}
		else if (authenticationType.Equals("Ntlm", StringComparison.OrdinalIgnoreCase))
		{
			webHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
		}
		UriBuilder uriBuilder = new UriBuilder("http", server.Address);
		uriBuilder.Path = "_vti_bin/diagnosticsdata.svc";
		WebChannelFactory<IDiagnosticsDataservice> webChannelFactory = new WebChannelFactory<IDiagnosticsDataservice>(webHttpBinding, uriBuilder.Uri);
		webChannelFactory.Credentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Impersonation;
		webChannelFactory.Endpoint.Behaviors.Add(new WebHttpBehavior());
		return webChannelFactory.CreateChannel();
	}
}
