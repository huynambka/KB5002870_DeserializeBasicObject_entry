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

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001999 RID: 6553
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPULSRetriever
	{
		// Token: 0x1700524B RID: 21067
		// (get) Token: 0x06010934 RID: 67892 RVA: 0x0065CC38 File Offset: 0x0065AE38
		// (set) Token: 0x06010935 RID: 67893 RVA: 0x0065CC40 File Offset: 0x0065AE40
		public int ForwardCheckTimeInMinutes { get; set; }

		// Token: 0x1700524C RID: 21068
		// (get) Token: 0x06010936 RID: 67894 RVA: 0x0065CC49 File Offset: 0x0065AE49
		// (set) Token: 0x06010937 RID: 67895 RVA: 0x0065CC51 File Offset: 0x0065AE51
		public int MaximumEntries { get; set; }

		// Token: 0x1700524D RID: 21069
		// (get) Token: 0x06010938 RID: 67896 RVA: 0x0065CC5A File Offset: 0x0065AE5A
		// (set) Token: 0x06010939 RID: 67897 RVA: 0x0065CC62 File Offset: 0x0065AE62
		public DateTime StartTime { get; set; }

		// Token: 0x0601093A RID: 67898 RVA: 0x0065CC6B File Offset: 0x0065AE6B
		public SPULSRetriever()
			: this(5, 1000, DateTime.MinValue)
		{
		}

		// Token: 0x0601093B RID: 67899 RVA: 0x0065CC7E File Offset: 0x0065AE7E
		public SPULSRetriever(int forwardCheckTimeInMinutes, int maxEntries, DateTime startTime)
		{
			this.ForwardCheckTimeInMinutes = forwardCheckTimeInMinutes;
			this.MaximumEntries = maxEntries;
			this.StartTime = startTime;
		}

		// Token: 0x0601093C RID: 67900 RVA: 0x0065CC9C File Offset: 0x0065AE9C
		public HashSet<string> GetMachinesFromScopes(IList<SPMonitoredScopeData> scopes)
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (scopes != null && scopes.Count > 0)
			{
				foreach (SPMonitoredScopeData spmonitoredScopeData in scopes)
				{
					if (!hashSet.Contains(spmonitoredScopeData.Machine))
					{
						hashSet.Add(spmonitoredScopeData.Machine.ToUpperInvariant());
					}
					foreach (string text in this.GetMachinesFromScopes(spmonitoredScopeData.Children))
					{
						if (!hashSet.Contains(text))
						{
							hashSet.Add(text.ToUpperInvariant());
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0601093D RID: 67901 RVA: 0x0065CD88 File Offset: 0x0065AF88
		public IList<LogFileEntry> GetULSEntries(Guid correlationId)
		{
			CorrelationId correlationId2 = new CorrelationId(correlationId);
			List<LogFileEntry> list = new List<LogFileEntry>();
			SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
			List<SPServer> list2 = new List<SPServer>();
			HashSet<string> hashSet = new HashSet<string>();
			if (local != null && local.DataStore != null)
			{
				hashSet = this.GetMachinesFromScopes(local.DataStore.Get(correlationId));
			}
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				if (hashSet.Contains(spserver.Name) || spserver.EncodedServerId == correlationId2.MachineId)
				{
					list2.Add(spserver);
				}
			}
			if (list2.Count == 0)
			{
				list2.Add(SPServer.Local);
			}
			list.AddRange(this.GetULSEntriesFromServers(correlationId2, list2));
			if (hashSet.Count > 1)
			{
				list.Sort((LogFileEntry entry1, LogFileEntry entry2) => Comparer<DateTime>.Default.Compare(entry1.Timestamp, entry2.Timestamp));
			}
			return list;
		}

		// Token: 0x0601093E RID: 67902 RVA: 0x0065CE98 File Offset: 0x0065B098
		private IList<LogFileEntry> GetULSEntriesFromServers(CorrelationId correlationId, IList<SPServer> servers)
		{
			List<LogFileEntry> list = new List<LogFileEntry>();
			foreach (SPServer spserver in servers)
			{
				try
				{
					List<LogFileEntry> list2;
					if (spserver.EncodedServerId == SPServer.RegistryEncodedServerId)
					{
						list2 = this.GetULSFromLocal(correlationId);
					}
					else
					{
						list2 = this.GetULSEntriesFromRemoteServer(correlationId, spserver);
					}
					list.AddRange(list2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1708418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot access ULS share on \\\\{0}\\logs. Error {1}", new object[] { spserver.Name, ex.Message });
				}
			}
			return list;
		}

		// Token: 0x0601093F RID: 67903 RVA: 0x0065CF54 File Offset: 0x0065B154
		private List<LogFileEntry> GetULSFromLocal(CorrelationId correlationId)
		{
			return this.GetEntriesFromLocation(correlationId, ULSLogFileProcessor.GetTraceDirectory());
		}

		// Token: 0x06010940 RID: 67904 RVA: 0x0065CF64 File Offset: 0x0065B164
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

		// Token: 0x06010941 RID: 67905 RVA: 0x0065CFA3 File Offset: 0x0065B1A3
		private List<LogFileEntry> GetULSEntriesFromRemoteServer(CorrelationId correlationId, SPServer server)
		{
			return this.GetEntriesFromLocation(correlationId, "\\\\" + server.Name + "\\" + this.GetULSLogShareName());
		}

		// Token: 0x06010942 RID: 67906 RVA: 0x0065CFC8 File Offset: 0x0065B1C8
		private List<LogFileEntry> GetEntriesFromLocation(CorrelationId correlationId, string location)
		{
			DateTime dateTime = this.StartTime;
			if (correlationId.IsGeneratedFromServer)
			{
				dateTime = correlationId.Timestamp.AddSeconds(-1.0);
				if (dateTime < this.StartTime)
				{
					dateTime = this.StartTime;
				}
			}
			ULSLogFileProcessor.Configuration configuration;
			configuration.File = null;
			configuration.Directory = location;
			configuration.ContextKey = null;
			configuration.AssembleMessages = true;
			configuration.ForwardScan = true;
			configuration.Filter = new ULSLogFileProcessor.FilterDefinition
			{
				StartTime = dateTime,
				Correlation = new Guid[] { correlationId.Guid },
				EndTime = dateTime.AddMinutes((double)this.ForwardCheckTimeInMinutes),
				ExcludeNestedCorrelation = true,
				Level = ULSLogFileProcessor.TraceLevel.VerboseEx,
				EventIDIncluded = null,
				EventIDExcluded = null
			};
			ULSLogFileProcessor ulslogFileProcessor = new ULSLogFileProcessor(configuration);
			IEnumerator<LogFileEntry> enumerator = ulslogFileProcessor.GetRecords().GetEnumerator();
			int num = 0;
			List<LogFileEntry> list = new List<LogFileEntry>();
			while (enumerator.MoveNext() && num < this.MaximumEntries)
			{
				list.Add(enumerator.Current);
				num++;
			}
			if (list.Count == 0)
			{
				ULS.SendTraceTag(8730502U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "GetEntriesFromLocation returns 0 entries. Location:{0}", new object[] { location });
			}
			return list;
		}

		// Token: 0x06010943 RID: 67907 RVA: 0x0065D128 File Offset: 0x0065B328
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
			return new WebChannelFactory<IDiagnosticsDataservice>(webHttpBinding, new UriBuilder("http", server.Address)
			{
				Path = "_vti_bin/diagnosticsdata.svc"
			}.Uri)
			{
				Credentials = 
				{
					Windows = 
					{
						AllowedImpersonationLevel = TokenImpersonationLevel.Impersonation
					}
				},
				Endpoint = 
				{
					Behaviors = 
					{
						new WebHttpBehavior()
					}
				}
			}.CreateChannel();
		}

		// Token: 0x0400A938 RID: 43320
		private const int DEFAULTFORWARDCHECKTIMEINMINUTES = 5;

		// Token: 0x0400A939 RID: 43321
		private const int DEFAULTMAXIMUMENTRIES = 1000;
	}
}
