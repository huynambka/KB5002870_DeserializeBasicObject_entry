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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPEvaluatorModeProvisioning : IEnumerable
{
	public const int MinimumAutomaticRandomPort = 1024;

	public const int MaximumAutomaticRandomPort = 49151;

	internal const string WWWService = "W3SVC";

	internal const int MinimumPort = 1;

	internal const int MaximumPort = 65535;

	internal const string DefaultApplicationPoolUser = "NetworkService";

	internal const int DefaultPort = 80;

	internal const string DefaultSiteTemplate = "STS";

	internal const string DefaultApplicationPool = null;

	internal const string DefaultWebSiteName = "SharePoint";

	private List<int> excludedPorts;

	private Dictionary<string, SPEvaluatorModeProvisioner> provisionersDictionary;

	private ArrayList provisionersArray;

	private SPEvaluatorModeProvisioner siteProvisioner;

	public SPEvaluatorModeProvisioner SiteProvisioner => siteProvisioner;

	public int Count => provisionersArray.Count;

	internal List<int> ExcludedPorts => excludedPorts;

	public SPEvaluatorModeProvisioning(TraceListener listener)
	{
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		Tracer.Listener = listener;
		Tracer.Enter("SPEvaluatorModeProvisioning.SPEvaluatorModeProvisioning");
		excludedPorts = new List<int>();
		provisionersDictionary = new Dictionary<string, SPEvaluatorModeProvisioner>(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		provisionersArray = new ArrayList();
		EnsureIIS();
		Tracer.Leave("SPEvaluatorModeProvisioning.SPEvaluatorModeProvisioning");
	}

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
			Tracer.TraceLogInfo("Setting provisioner {0} as the site provisioner", provisioner.Name);
			this.siteProvisioner = provisioner;
		}
		Tracer.TraceLogInfo("Adding the provisioner {0} to the provisioning collection", provisioner.Name);
		provisionersDictionary.Add(provisioner.Name, provisioner);
		provisionersArray.Add(provisioner);
		Tracer.Leave("SPEvaluatorModeProvisioning.AddProvisioner");
	}

	public void Provision()
	{
		Tracer.Enter("SPEvaluatorModeProvisioning.Provision");
		foreach (SPEvaluatorModeProvisioner item in provisionersArray)
		{
			Tracer.TraceLogInfo("Provisioning provisioner {0}", item.Name);
			item.Provision();
		}
		Tracer.Leave("SPEvaluatorModeProvisioning.Provision");
	}

	public bool TryGetIsSiteProvisioned(string template, string relativePath, int? port, out SPSite provisionedSite, out SPWeb provisionedWeb, out Uri provisionedUri)
	{
		Tracer.Enter("SPEvaluatorModeProvisioning.TryGetIsSiteProvisioned");
		bool flag = false;
		provisionedSite = null;
		provisionedWeb = null;
		provisionedUri = null;
		if (null == SPFarm.Local)
		{
			Tracer.TraceLogInfo("No farm found, so not provisioned");
		}
		else if (null == SPServer.Local)
		{
			Tracer.TraceLogInfo("No server found, so not provisioned");
		}
		else if (null == SPWebService.ContentService)
		{
			Tracer.TraceLogInfo("No content service found, so not provisioned");
		}
		else if (null == SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>())
		{
			Tracer.TraceLogInfo("No content service instance found, so not provisioned");
		}
		else
		{
			Tracer.TraceLogInfo("Retrieved the content service and content service instance, now enum the web applications to see if there is a match with template {0}", template);
			bool flag2 = false;
			if (string.IsNullOrEmpty(relativePath))
			{
				flag2 = false;
			}
			flag2 = ((string.Compare(relativePath, "/", ignoreCase: true, CultureInfo.InvariantCulture) != 0) ? true : false);
			foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
			{
				if (webApplication.UseClaimsAuthentication)
				{
					Tracer.TraceLogInfo("Found a web application using claims authentication. Assuming that the farm is customized enough that a default site doesn't need to be created.");
					flag = true;
					break;
				}
				Uri uri = webApplication.GetResponseUri(SPUrlZone.Default);
				if (flag2)
				{
					uri = new UriBuilder(uri.Scheme, uri.Host, uri.Port, relativePath).Uri;
				}
				try
				{
					SPSite sPSite = new SPSite(SPFarm.Local, uri, contextSite: false);
					Tracer.TraceLogInfo("Site with uri {0}, port {1} was found", uri.ToString(), uri.Port);
					SPWeb sPWeb = new SPWeb(sPSite, new UriBuilder(uri).ToString(), bExactWebUrl: true);
					Tracer.TraceLogInfo("Site with uri {0}, port {1} with template {2} was found", uri.ToString(), uri.Port, sPWeb.WebTemplate);
					if (!port.HasValue)
					{
						goto IL_0236;
					}
					Tracer.TraceLogInfo("Port selected is {0}, site found has port {1}.  If they don't match then ignore this site", port.Value, uri.Port);
					if (port.Value == uri.Port)
					{
						goto IL_0236;
					}
					Tracer.TraceLogInfo("Ports don't match so ignore this site");
					goto end_IL_014e;
					IL_0236:
					Tracer.TraceLogInfo("Compareing template {0} with template {1} now", sPWeb.WebTemplate, template);
					if (string.Compare(sPWeb.WebTemplate, template, ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.IsNullOrEmpty(template))
					{
						Tracer.TraceLogInfo("Templates match");
						if (ValidateSite(sPSite))
						{
							flag = true;
							provisionedUri = uri;
							provisionedSite = sPSite;
							provisionedWeb = sPWeb;
							break;
						}
					}
					else
					{
						Tracer.TraceLogInfo("Templates DO NOT match");
					}
					end_IL_014e:;
				}
				catch (FileNotFoundException ex)
				{
					Tracer.TraceLogInfo("Site with uri {0} and port {1} and template {2} could not be found", uri.ToString(), uri.Port, template);
					Tracer.TraceLogInfo(ex.Message);
					flag = false;
				}
			}
		}
		if (!flag)
		{
			Tracer.TraceLogInfo("Cannot find a site matching template {0}", template);
		}
		else
		{
			Tracer.TraceLogInfo("Found a site matching template {0}.", template);
		}
		Tracer.Leave("SPEvaluatorModeProvisioning.TryGetIsSiteProvisioned");
		return flag;
	}

	public bool IsProvisioned()
	{
		bool result = true;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPEvaluatorModeProvisioner sPEvaluatorModeProvisioner = (SPEvaluatorModeProvisioner)enumerator.Current;
				if (!sPEvaluatorModeProvisioner.IsProvisioned())
				{
					result = false;
				}
			}
			return result;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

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
			Tracer.TraceLogInfo("Trying to see if port {0} is free on machine {1}.  Min tries is {2}, Max tries is {3}", num2, machineName, minimumPort, maximumPort);
			try
			{
				tcpClient = new TcpClient(machineName, num2);
				flag2 = true;
			}
			catch (SocketException ex)
			{
				Tracer.TraceLogInfo("A SocketException was thrown with SocketError {0}", ex.SocketErrorCode);
				if (ex.SocketErrorCode.Equals(SocketError.ConnectionRefused))
				{
					Tracer.TraceLogInfo("Connect has been refused for port {0}, so we will consider this a free port.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", num2, ex.Message, ex.GetType().ToString(), ex.Source, ex.StackTrace);
					flag = true;
				}
				else
				{
					Tracer.TraceLogInfo("We are going to ignore all SocketExceptions that are not SocketError.ConnectionRefused.  Port that failed was {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", num2, ex.Message, ex.GetType().ToString(), ex.Source, ex.StackTrace);
				}
			}
			catch (Exception ex2)
			{
				Tracer.TraceLogInfo("A unknown exception other than SocketException was thrown.  We will ignore this exception.  Port that failed was {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.", num2, ex2.Message, ex2.GetType().ToString(), ex2.Source, ex2.StackTrace);
			}
			finally
			{
				if (flag2)
				{
					tcpClient.Close();
					flag2 = false;
				}
			}
			if (flag && (excludedPorts.Contains(num2) || 80 == num2))
			{
				Tracer.TraceLogInfo("Excluding port {0}", num2);
				flag = false;
			}
			num++;
			if (!flag)
			{
				num2 = random.Next(minimumPort, maximumPort);
				Tracer.TraceLogInfo("Have not found a free port yet.  Number of tries is {0}.  Min tries is {1}, Max tries is {2}", num, minimumPort, maximumPort);
			}
		}
		if (!flag)
		{
			Tracer.TraceLogError("Failed to find a free port.  Throwing a FileNotFoundException now");
			throw new FileNotFoundException();
		}
		Tracer.TraceLogInfo("Adding port {0} to the exclusion list so it is not chosen again", num2);
		AddExcludedPort(num2);
		Tracer.Leave("SPEvaluatorModeProvisioning.GenerateUniquePort");
		return num2;
	}

	public Uri GenerateUniqueUri()
	{
		Tracer.Enter("SPEvaluatorModeProvisioning.GenerateUniqueUri");
		int num = 0;
		try
		{
			num = GenerateUniquePort(100, 1024, 49151);
		}
		catch (FileNotFoundException)
		{
			Tracer.TraceLogError("Failed to find a free port between {0} and {1} inclusively.", 1024, 49151, num);
			throw;
		}
		UriBuilder uriBuilder = new UriBuilder("http:", Environment.MachineName, num);
		Tracer.TraceLogInfo("The url generated is {0}", uriBuilder.Uri.ToString());
		Tracer.Leave("SPEvaluatorModeProvisioning.GenerateUniqueUri");
		return uriBuilder.Uri;
	}

	public IEnumerator GetEnumerator()
	{
		return provisionersArray.GetEnumerator();
	}

	internal void AddExcludedPort(int port)
	{
		Tracer.Enter("SPEvaluatorModeProvisioning.AddExcludedPort");
		if (!excludedPorts.Contains(port))
		{
			excludedPorts.Add(port);
		}
		Tracer.Leave("SPEvaluatorModeProvisioning.AddExcludedPort");
	}

	internal void EnsureIIS()
	{
		Tracer.Enter("SPEvaluatorModeProvisioning.EnsureIIS");
		SPAdvApi32.StartService("W3SVC");
		Tracer.Leave("SPEvaluatorModeProvisioning.EnsureIIS");
	}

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
		using (SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(name))
		{
			if (sPIisApplicationPool.Exists)
			{
				Tracer.TraceLogInfo("Found application pool {0}", name);
				flag = true;
			}
			else
			{
				Tracer.TraceLogInfo("The application pool {0} does not exist.", name);
				flag = false;
			}
		}
		if (flag)
		{
			int instanceId = 0;
			if (SPIisWebSite.LookupByServerComment(site.IisSettings.ServerComment, out instanceId))
			{
				Tracer.TraceLogInfo("Found virtual server for site {0}, port {1}, comment {2}", uri.ToString(), uri.Port, site.IisSettings.ServerComment);
				using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
				if (SPIisWebSite.SPIisServerState.Started != sPIisWebSite.ServerState)
				{
					Tracer.TraceLogInfo("Trying to start virtual server for site {0}, port {1}, comment {2}", uri.ToString(), uri.Port, site.IisSettings.ServerComment);
					sPIisWebSite.Start();
				}
				flag = true;
			}
			else
			{
				Tracer.TraceLogInfo("Could not find virtual server for site {0}, port {1}", uri.ToString(), uri.Port);
				flag = false;
			}
		}
		if (!flag)
		{
			AddExcludedPort(uri.Port);
		}
		Tracer.Leave("SPEvaluatorModeProvisioning.ValidateSite");
		return flag;
	}
}
