using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02000C81 RID: 3201
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPEvaluatorModeProvisioning : IEnumerable
	{
		// Token: 0x06008956 RID: 35158 RVA: 0x003CDA3C File Offset: 0x003CBC3C
		public SPEvaluatorModeProvisioning(TraceListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			Tracer.Listener = listener;
			Tracer.Enter("SPEvaluatorModeProvisioning.SPEvaluatorModeProvisioning");
			this.excludedPorts = new List<int>();
			this.provisionersDictionary = new Dictionary<string, SPEvaluatorModeProvisioner>(StringComparer.Create(CultureInfo.InvariantCulture, true));
			this.provisionersArray = new ArrayList();
			this.EnsureIIS();
			Tracer.Leave("SPEvaluatorModeProvisioning.SPEvaluatorModeProvisioning");
		}

		// Token: 0x170028FE RID: 10494
		// (get) Token: 0x06008957 RID: 35159 RVA: 0x003CDAA9 File Offset: 0x003CBCA9
		public SPEvaluatorModeProvisioner SiteProvisioner
		{
			get
			{
				return this.siteProvisioner;
			}
		}

		// Token: 0x170028FF RID: 10495
		// (get) Token: 0x06008958 RID: 35160 RVA: 0x003CDAB1 File Offset: 0x003CBCB1
		public int Count
		{
			get
			{
				return this.provisionersArray.Count;
			}
		}

		// Token: 0x06008959 RID: 35161 RVA: 0x003CDAC0 File Offset: 0x003CBCC0
		public void AddProvisioner(SPEvaluatorModeProvisioner provisioner, bool siteProvisioner)
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.AddProvisioner");
			if (provisioner == null)
			{
				throw new ArgumentNullException("provisioner");
			}
			if (siteProvisioner && this.siteProvisioner != null)
			{
				throw new ArgumentException("siteProvisioner");
			}
			if (siteProvisioner)
			{
				Tracer.TraceLogInfo("Setting provisioner {0} as the site provisioner", new object[] { provisioner.Name });
				this.siteProvisioner = provisioner;
			}
			Tracer.TraceLogInfo("Adding the provisioner {0} to the provisioning collection", new object[] { provisioner.Name });
			this.provisionersDictionary.Add(provisioner.Name, provisioner);
			this.provisionersArray.Add(provisioner);
			Tracer.Leave("SPEvaluatorModeProvisioning.AddProvisioner");
		}

		// Token: 0x0600895A RID: 35162 RVA: 0x003CDB64 File Offset: 0x003CBD64
		public void Provision()
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.Provision");
			foreach (object obj in this.provisionersArray)
			{
				SPEvaluatorModeProvisioner spevaluatorModeProvisioner = (SPEvaluatorModeProvisioner)obj;
				Tracer.TraceLogInfo("Provisioning provisioner {0}", new object[] { spevaluatorModeProvisioner.Name });
				spevaluatorModeProvisioner.Provision();
			}
			Tracer.Leave("SPEvaluatorModeProvisioning.Provision");
		}

		// Token: 0x0600895B RID: 35163 RVA: 0x003CDBEC File Offset: 0x003CBDEC
		public bool TryGetIsSiteProvisioned(string template, string relativePath, int? port, out SPSite provisionedSite, out SPWeb provisionedWeb, out Uri provisionedUri)
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.TryGetIsSiteProvisioned");
			bool flag = false;
			provisionedSite = null;
			provisionedWeb = null;
			provisionedUri = null;
			if (null == SPFarm.Local)
			{
				Tracer.TraceLogInfo("No farm found, so not provisioned", new object[0]);
			}
			else if (null == SPServer.Local)
			{
				Tracer.TraceLogInfo("No server found, so not provisioned", new object[0]);
			}
			else if (null == SPWebService.ContentService)
			{
				Tracer.TraceLogInfo("No content service found, so not provisioned", new object[0]);
			}
			else if (null == SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>())
			{
				Tracer.TraceLogInfo("No content service instance found, so not provisioned", new object[0]);
			}
			else
			{
				Tracer.TraceLogInfo("Retrieved the content service and content service instance, now enum the web applications to see if there is a match with template {0}", new object[] { template });
				bool flag2 = false;
				if (string.IsNullOrEmpty(relativePath))
				{
					flag2 = false;
				}
				flag2 = string.Compare(relativePath, "/", true, CultureInfo.InvariantCulture) != 0;
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					if (spwebApplication.UseClaimsAuthentication)
					{
						Tracer.TraceLogInfo("Found a web application using claims authentication. Assuming that the farm is customized enough that a default site doesn't need to be created.", new object[0]);
						flag = true;
						break;
					}
					Uri uri = spwebApplication.GetResponseUri(SPUrlZone.Default);
					if (flag2)
					{
						uri = new UriBuilder(uri.Scheme, uri.Host, uri.Port, relativePath).Uri;
					}
					try
					{
						SPSite spsite = new SPSite(SPFarm.Local, uri, false);
						Tracer.TraceLogInfo("Site with uri {0}, port {1} was found", new object[]
						{
							uri.ToString(),
							uri.Port
						});
						SPWeb spweb = new SPWeb(spsite, new UriBuilder(uri).ToString(), true);
						Tracer.TraceLogInfo("Site with uri {0}, port {1} with template {2} was found", new object[]
						{
							uri.ToString(),
							uri.Port,
							spweb.WebTemplate
						});
						if (port != null)
						{
							Tracer.TraceLogInfo("Port selected is {0}, site found has port {1}.  If they don't match then ignore this site", new object[] { port.Value, uri.Port });
							if (port.Value != uri.Port)
							{
								Tracer.TraceLogInfo("Ports don't match so ignore this site", new object[0]);
								continue;
							}
						}
						Tracer.TraceLogInfo("Compareing template {0} with template {1} now", new object[] { spweb.WebTemplate, template });
						if (string.Compare(spweb.WebTemplate, template, true, CultureInfo.InvariantCulture) == 0 || string.IsNullOrEmpty(template))
						{
							Tracer.TraceLogInfo("Templates match", new object[0]);
							if (this.ValidateSite(spsite))
							{
								flag = true;
								provisionedUri = uri;
								provisionedSite = spsite;
								provisionedWeb = spweb;
								break;
							}
						}
						else
						{
							Tracer.TraceLogInfo("Templates DO NOT match", new object[0]);
						}
					}
					catch (FileNotFoundException ex)
					{
						Tracer.TraceLogInfo("Site with uri {0} and port {1} and template {2} could not be found", new object[]
						{
							uri.ToString(),
							uri.Port,
							template
						});
						Tracer.TraceLogInfo(ex.Message, new object[0]);
						flag = false;
					}
				}
			}
			if (!flag)
			{
				Tracer.TraceLogInfo("Cannot find a site matching template {0}", new object[] { template });
			}
			else
			{
				Tracer.TraceLogInfo("Found a site matching template {0}.", new object[] { template });
			}
			Tracer.Leave("SPEvaluatorModeProvisioning.TryGetIsSiteProvisioned");
			return flag;
		}

		// Token: 0x0600895C RID: 35164 RVA: 0x003CDF88 File Offset: 0x003CC188
		public bool IsProvisioned()
		{
			bool flag = true;
			foreach (object obj in this)
			{
				SPEvaluatorModeProvisioner spevaluatorModeProvisioner = (SPEvaluatorModeProvisioner)obj;
				if (!spevaluatorModeProvisioner.IsProvisioned())
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600895D RID: 35165 RVA: 0x003CDFE4 File Offset: 0x003CC1E4
		public int GenerateUniquePort(int maxTries, int minimumPort, int maximumPort)
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.GenerateUniquePort");
			if (0 >= maxTries || 0 >= minimumPort || 0 >= maximumPort)
			{
				throw new ArgumentOutOfRangeException();
			}
			string machineName = Environment.MachineName;
			bool flag = false;
			int num = 0;
			Random random = new Random();
			int num2 = random.Next(minimumPort, maximumPort);
			while (num <= maxTries && !flag)
			{
				TcpClient tcpClient = null;
				bool flag2 = false;
				Tracer.TraceLogInfo("Trying to see if port {0} is free on machine {1}.  Min tries is {2}, Max tries is {3}", new object[] { num2, machineName, minimumPort, maximumPort });
				try
				{
					tcpClient = new TcpClient(machineName, num2);
					flag2 = true;
				}
				catch (SocketException ex)
				{
					Tracer.TraceLogInfo("A SocketException was thrown with SocketError {0}", new object[] { ex.SocketErrorCode });
					if (ex.SocketErrorCode.Equals(SocketError.ConnectionRefused))
					{
						Tracer.TraceLogInfo("Connect has been refused for port {0}, so we will consider this a free port.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", new object[]
						{
							num2,
							ex.Message,
							ex.GetType().ToString(),
							ex.Source,
							ex.StackTrace
						});
						flag = true;
					}
					else
					{
						Tracer.TraceLogInfo("We are going to ignore all SocketExceptions that are not SocketError.ConnectionRefused.  Port that failed was {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", new object[]
						{
							num2,
							ex.Message,
							ex.GetType().ToString(),
							ex.Source,
							ex.StackTrace
						});
					}
				}
				catch (Exception ex2)
				{
					Tracer.TraceLogInfo("A unknown exception other than SocketException was thrown.  We will ignore this exception.  Port that failed was {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", new object[]
					{
						num2,
						ex2.Message,
						ex2.GetType().ToString(),
						ex2.Source,
						ex2.StackTrace
					});
				}
				finally
				{
					if (flag2)
					{
						tcpClient.Close();
						flag2 = false;
					}
				}
				if (flag && (this.excludedPorts.Contains(num2) || 80 == num2))
				{
					Tracer.TraceLogInfo("Excluding port {0}", new object[] { num2 });
					flag = false;
				}
				num++;
				if (!flag)
				{
					num2 = random.Next(minimumPort, maximumPort);
					Tracer.TraceLogInfo("Have not found a free port yet.  Number of tries is {0}.  Min tries is {1}, Max tries is {2}", new object[] { num, minimumPort, maximumPort });
				}
			}
			if (!flag)
			{
				Tracer.TraceLogError("Failed to find a free port.  Throwing a FileNotFoundException now", new object[0]);
				throw new FileNotFoundException();
			}
			Tracer.TraceLogInfo("Adding port {0} to the exclusion list so it is not chosen again", new object[] { num2 });
			this.AddExcludedPort(num2);
			Tracer.Leave("SPEvaluatorModeProvisioning.GenerateUniquePort");
			return num2;
		}

		// Token: 0x0600895E RID: 35166 RVA: 0x003CE2E8 File Offset: 0x003CC4E8
		public Uri GenerateUniqueUri()
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.GenerateUniqueUri");
			int num = 0;
			try
			{
				num = this.GenerateUniquePort(100, 1024, 49151);
			}
			catch (FileNotFoundException)
			{
				Tracer.TraceLogError("Failed to find a free port between {0} and {1} inclusively.", new object[] { 1024, 49151, num });
				throw;
			}
			UriBuilder uriBuilder = new UriBuilder("http:", Environment.MachineName, num);
			Tracer.TraceLogInfo("The url generated is {0}", new object[] { uriBuilder.Uri.ToString() });
			Tracer.Leave("SPEvaluatorModeProvisioning.GenerateUniqueUri");
			return uriBuilder.Uri;
		}

		// Token: 0x0600895F RID: 35167 RVA: 0x003CE3A0 File Offset: 0x003CC5A0
		public IEnumerator GetEnumerator()
		{
			return this.provisionersArray.GetEnumerator();
		}

		// Token: 0x17002900 RID: 10496
		// (get) Token: 0x06008960 RID: 35168 RVA: 0x003CE3AD File Offset: 0x003CC5AD
		internal List<int> ExcludedPorts
		{
			get
			{
				return this.excludedPorts;
			}
		}

		// Token: 0x06008961 RID: 35169 RVA: 0x003CE3B5 File Offset: 0x003CC5B5
		internal void AddExcludedPort(int port)
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.AddExcludedPort");
			if (!this.excludedPorts.Contains(port))
			{
				this.excludedPorts.Add(port);
			}
			Tracer.Leave("SPEvaluatorModeProvisioning.AddExcludedPort");
		}

		// Token: 0x06008962 RID: 35170 RVA: 0x003CE3E5 File Offset: 0x003CC5E5
		internal void EnsureIIS()
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.EnsureIIS");
			SPAdvApi32.StartService("W3SVC");
			Tracer.Leave("SPEvaluatorModeProvisioning.EnsureIIS");
		}

		// Token: 0x06008963 RID: 35171 RVA: 0x003CE408 File Offset: 0x003CC608
		internal bool ValidateSite(SPSite site)
		{
			Tracer.Enter("SPEvaluatorModeProvisioning.ValidateSite");
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			string name = site.WebApplication.ApplicationPool.Name;
			Uri uri = new Uri(site.Url);
			bool flag = false;
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(name))
			{
				if (spiisApplicationPool.Exists)
				{
					Tracer.TraceLogInfo("Found application pool {0}", new object[] { name });
					flag = true;
				}
				else
				{
					Tracer.TraceLogInfo("The application pool {0} does not exist.", new object[] { name });
					flag = false;
				}
			}
			if (flag)
			{
				int num = 0;
				if (SPIisWebSite.LookupByServerComment(site.IisSettings.ServerComment, out num))
				{
					Tracer.TraceLogInfo("Found virtual server for site {0}, port {1}, comment {2}", new object[]
					{
						uri.ToString(),
						uri.Port,
						site.IisSettings.ServerComment
					});
					using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
					{
						if (SPIisWebSite.SPIisServerState.Started != spiisWebSite.ServerState)
						{
							Tracer.TraceLogInfo("Trying to start virtual server for site {0}, port {1}, comment {2}", new object[]
							{
								uri.ToString(),
								uri.Port,
								site.IisSettings.ServerComment
							});
							spiisWebSite.Start();
						}
						flag = true;
						goto IL_017C;
					}
				}
				Tracer.TraceLogInfo("Could not find virtual server for site {0}, port {1}", new object[]
				{
					uri.ToString(),
					uri.Port
				});
				flag = false;
			}
			IL_017C:
			if (!flag)
			{
				this.AddExcludedPort(uri.Port);
			}
			Tracer.Leave("SPEvaluatorModeProvisioning.ValidateSite");
			return flag;
		}

		// Token: 0x04004D58 RID: 19800
		public const int MinimumAutomaticRandomPort = 1024;

		// Token: 0x04004D59 RID: 19801
		public const int MaximumAutomaticRandomPort = 49151;

		// Token: 0x04004D5A RID: 19802
		internal const string WWWService = "W3SVC";

		// Token: 0x04004D5B RID: 19803
		internal const int MinimumPort = 1;

		// Token: 0x04004D5C RID: 19804
		internal const int MaximumPort = 65535;

		// Token: 0x04004D5D RID: 19805
		internal const string DefaultApplicationPoolUser = "NetworkService";

		// Token: 0x04004D5E RID: 19806
		internal const int DefaultPort = 80;

		// Token: 0x04004D5F RID: 19807
		internal const string DefaultSiteTemplate = "STS";

		// Token: 0x04004D60 RID: 19808
		internal const string DefaultApplicationPool = null;

		// Token: 0x04004D61 RID: 19809
		internal const string DefaultWebSiteName = "SharePoint";

		// Token: 0x04004D62 RID: 19810
		private List<int> excludedPorts;

		// Token: 0x04004D63 RID: 19811
		private Dictionary<string, SPEvaluatorModeProvisioner> provisionersDictionary;

		// Token: 0x04004D64 RID: 19812
		private ArrayList provisionersArray;

		// Token: 0x04004D65 RID: 19813
		private SPEvaluatorModeProvisioner siteProvisioner;
	}
}
