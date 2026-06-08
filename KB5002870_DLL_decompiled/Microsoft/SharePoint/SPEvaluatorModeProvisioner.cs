using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPEvaluatorModeProvisioner
{
	protected Uri provisionedUri;

	private string siteOwnerAccount;

	private string name;

	private string databaseInstance;

	private string provisioningAssemblyTemplate;

	private string siteTitle;

	private string siteTemplate;

	private string siteRelativeUrl = "/";

	private string siteApplicationPoolName;

	private SPSite site;

	private SPWeb web;

	private SPEvaluatorModeProvisioning parent;

	private string webSiteName;

	private int? port;

	private string applicationPoolUser = "NetworkService";

	private SecureString applicationPoolPassword;

	public SPEvaluatorModeProvisioning Owner => parent;

	public string Name => name;

	public int? Port
	{
		get
		{
			return port;
		}
		set
		{
			if (value.HasValue)
			{
				SetSiteSettings(value);
			}
			else
			{
				port = value;
			}
		}
	}

	public string ProvisioningAssemblyTemplate
	{
		get
		{
			return provisioningAssemblyTemplate;
		}
		set
		{
			provisioningAssemblyTemplate = value;
		}
	}

	public string SiteTemplate
	{
		get
		{
			return siteTemplate;
		}
		set
		{
			siteTemplate = value;
		}
	}

	public string SiteTitle
	{
		get
		{
			return siteTitle;
		}
		set
		{
			siteTitle = value;
		}
	}

	public string SiteOwnerAccount
	{
		get
		{
			return siteOwnerAccount;
		}
		set
		{
			siteOwnerAccount = value;
		}
	}

	public string DatabaseInstanceName
	{
		get
		{
			return databaseInstance;
		}
		set
		{
			databaseInstance = value;
		}
	}

	public string ApplicationPoolName
	{
		get
		{
			return siteApplicationPoolName;
		}
		set
		{
			siteApplicationPoolName = value;
		}
	}

	public string ApplicationPoolUser
	{
		get
		{
			return applicationPoolUser;
		}
		set
		{
			applicationPoolUser = value;
		}
	}

	public SecureString ApplicationPoolPassword
	{
		private get
		{
			return applicationPoolPassword;
		}
		set
		{
			applicationPoolPassword = value;
		}
	}

	public string SiteRelativeUrl
	{
		get
		{
			return siteRelativeUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				siteRelativeUrl = "/";
			}
			else if (!value.StartsWith("/", ignoreCase: true, CultureInfo.InvariantCulture))
			{
				siteRelativeUrl = "/" + value;
			}
			else
			{
				siteRelativeUrl = value;
			}
		}
	}

	public string WebSiteName
	{
		get
		{
			return webSiteName;
		}
		set
		{
			webSiteName = value;
		}
	}

	public Uri ProvisionedUri => provisionedUri;

	public SPSite ProvisionedSite => site;

	public SPWeb ProvisionedWeb => web;

	public SPEvaluatorModeProvisioner(string provisionerName, SPEvaluatorModeProvisioning provisioningParent, TraceListener listener)
	{
		if (string.IsNullOrEmpty(provisionerName))
		{
			throw new ArgumentNullException("provisionerName");
		}
		if (provisioningParent == null)
		{
			throw new ArgumentNullException("provisioningParent");
		}
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		if (Tracer.Listener == null)
		{
			Tracer.Listener = listener;
		}
		Tracer.Enter("SPEvaluatorModeProvisioner.SPEvaluatorModeProvisioning");
		parent = provisioningParent;
		name = provisionerName;
		siteTemplate = "STS";
		ApplyDefaults();
		Tracer.Leave("SPEvaluatorModeProvisioner.SPEvaluatorModeProvisioning");
	}

	public virtual bool IsProvisioned()
	{
		Tracer.Enter("SPEvaluatorModeProvisioner.IsProvisioned");
		bool flag = false;
		SPSite provisionedSite = null;
		SPWeb provisionedWeb = null;
		Uri uri = null;
		ApplyDefaults();
		flag = parent.TryGetIsSiteProvisioned(siteTemplate, siteRelativeUrl, null, out provisionedSite, out provisionedWeb, out uri);
		if (flag)
		{
			port = uri.Port;
			databaseInstance = provisionedSite.ContentDatabase.Server;
			siteTitle = provisionedWeb.Title;
			provisionedUri = uri;
			siteTemplate = provisionedWeb.WebTemplate;
			siteApplicationPoolName = provisionedSite.WebApplication.ApplicationPool.Name;
			webSiteName = provisionedSite.IisSettings.ServerComment;
			site = provisionedSite;
			web = provisionedWeb;
		}
		Tracer.Leave("SPEvaluatorModeProvisioner.IsProvisioned");
		return flag;
	}

	public virtual void Provision()
	{
		Tracer.Enter("SPEvaluatorModeProvisioner.Provision");
		ApplyDefaults();
		if (!IsProvisioned())
		{
			string text = null;
			string text2 = null;
			string email = null;
			string displayName = null;
			SPGlobalAdmin sPGlobalAdmin = new SPGlobalAdmin();
			string text3 = null;
			Tracer.TraceLogInfo("The default site url is {0}, port {1}", provisionedUri.ToString(), provisionedUri.Port);
			text2 = SiteOwnerAccount;
			if (string.IsNullOrEmpty(text2))
			{
				Tracer.TraceLogError("The owner account is null or empty.");
				throw new ArgumentNullException("ownerAccount");
			}
			Tracer.TraceLogInfo("The owner account for the default site is {0}", text2);
			try
			{
				SPUtility.GetNTFullNameandEmailfromLogin(sPGlobalAdmin, text2, out displayName, out email);
			}
			catch (SPException ex)
			{
				Tracer.TraceLogInfo("SPUtility.GetNTFullNameandEmailfromLogin failed to get display and email for {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.  We are going to ignore because this stuff is optional", text2, ex.Message, ex.GetType().ToString(), ex.Source, ex.StackTrace);
			}
			catch (Win32Exception ex2)
			{
				Tracer.TraceLogInfo("SPUtility.GetNTFullNameandEmailfromLogin failed to get display and email for {0}.  Win32Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.  We are going to ignore because this stuff is optional", text2, ex2.Message, ex2.GetType().ToString(), ex2.Source, ex2.StackTrace);
			}
			if (email == null || email.Length == 0)
			{
				email = SPResource.GetString("SomeoneExampleCom");
			}
			Tracer.TraceLogInfo("The owner email for the default site is {0}", email);
			if (SPWebService.ContentService == null)
			{
				Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService is null.");
				throw new ArgumentNullException("SPWebService.ContentService");
			}
			if (SPWebService.ContentService.DefaultDatabaseInstance == null)
			{
				Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService.DefaultDatabaseInstance is null.");
				throw new ArgumentNullException("SPWebService.ContentService.DefaultDatabaseInstance");
			}
			text = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
			if (string.IsNullOrEmpty(text))
			{
				Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource is null.");
				throw new ArgumentNullException("SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource");
			}
			Tracer.TraceLogInfo("The db server for the default site is {0}", text);
			text3 = (string.IsNullOrEmpty(provisioningAssemblyTemplate) ? siteTemplate : provisioningAssemblyTemplate);
			SPSite sPSite = null;
			SPWebApplication sPWebApplication = SPWebApplication.Lookup(provisionedUri);
			if (null == sPWebApplication)
			{
				Tracer.TraceLogInfo("Calling SPGlobalAdmin.ExtendVirtualServer()");
				SPVirtualServer sPVirtualServer = sPGlobalAdmin.ExtendVirtualServerCore(bCreateContentDatabase: true, bUseClaimsAuthentication: true, text, null, null, null, provisionedUri, webSiteName, bCreateNewAppPool: true, siteApplicationPoolName, SPProcessIdentity.GetIdentityType(ApplicationPoolUser) == IdentityType.SpecificUser, ApplicationPoolUser, ApplicationPoolPassword, bAllowAnonymous: false, Guid.NewGuid(), bEnsureNTLM: false, bindHostHeaderInIis: false);
				Tracer.TraceLogInfo("SPGlobalAdmin.ExtendVirtualServer() succeeded.  Now, creating the site using the {0} template", text3);
				sPSite = sPVirtualServer.Sites.Add(new UriBuilder(provisionedUri.Scheme, provisionedUri.Host, provisionedUri.Port).ToString(), siteTitle, null, 0u, text3, text2, displayName, email);
			}
			else
			{
				sPSite = sPWebApplication.Sites.Add(new UriBuilder(provisionedUri.Scheme, provisionedUri.Host, provisionedUri.Port).ToString(), siteTitle, null, 0u, text3, text2, displayName, email);
			}
			Tracer.TraceLogInfo("Successfully created the default content site. Now, creating default SharePoint groups.");
			SPWeb rootWeb = sPSite.RootWeb;
			SPUtilityInternal.CreateDefaultSharePointGroups(rootWeb);
			Tracer.TraceLogInfo("Default sharepoint groups were created.");
			rootWeb.Close();
			sPSite.Close();
			site = sPSite;
			web = rootWeb;
		}
		else
		{
			Tracer.TraceLogInfo("A default content site already exists on this server, so we will not re-create it");
		}
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			Tracer.TraceLogError("This server does not have a content service installed.  This server should have been created when joined to a farm");
			throw new SPException(SPResource.GetString("NoFarmObject", null));
		}
		SPWebServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>();
		if (null == value)
		{
			Tracer.TraceLogError("This content service does not have a content service instance.  One has not been created yet.");
			throw new SPException(SPResource.GetString("NoFarmObject", null));
		}
		Tracer.TraceLogInfo("Status of the content service instance is {0}", value.Status);
		value.Status = SPObjectStatus.Online;
		Tracer.TraceLogInfo("Changed status of the content service instance to {0}", SPObjectStatus.Online);
		Tracer.Leave("SPEvaluatorModeProvisioner.Provision");
	}

	private void ApplyDefaults()
	{
		Tracer.Enter("SPEvaluatorModeProvisioner.ApplyDefaults");
		if (string.IsNullOrEmpty(siteApplicationPoolName))
		{
			siteApplicationPoolName = null;
		}
		if (string.IsNullOrEmpty(siteOwnerAccount))
		{
			string environmentVariable = Environment.GetEnvironmentVariable("USERDOMAIN");
			string environmentVariable2 = Environment.GetEnvironmentVariable("USERNAME");
			if (string.IsNullOrEmpty(environmentVariable2))
			{
				Tracer.TraceLogInfo("Environment.GetEnvironmentVariable returned empty user name for SiteOwnerAccount.");
				siteOwnerAccount = null;
			}
			else if (string.IsNullOrEmpty(environmentVariable))
			{
				Tracer.TraceLogInfo("Environment.GetEnvironmentVariable returned empty user domain for SiteOwnerAccount.");
				siteOwnerAccount = environmentVariable2;
			}
			else
			{
				siteOwnerAccount = environmentVariable + "\\" + environmentVariable2;
			}
		}
		if (string.IsNullOrEmpty(databaseInstance))
		{
			if (SPUtility.UseWYukon)
			{
				databaseInstance = "Microsoft##SSEE";
			}
			else
			{
				databaseInstance = "Sharepoint";
			}
		}
		SetSiteSettings(port);
		Tracer.Leave("SPEvaluatorModeProvisioner.ApplyDefaults");
	}

	private void SetSiteSettings(int? newPort)
	{
		Tracer.Enter("SPEvaluatorModeProvisioner.SetSiteSettings");
		if (!newPort.HasValue)
		{
			if (parent.ExcludedPorts.Contains(80))
			{
				Tracer.TraceLogWarn("The default port {0} is has already been chosen.  Multiple provisioners may have chosen the same port but only one provisioner will be creating a default site thus there should not be a port collision.");
			}
			Tracer.TraceLogInfo("Using the default port of {0}.  This means that if there is already a virtual server using port {1}, then it will be stopped", 80, 80);
			provisionedUri = new UriBuilder("http:", Environment.MachineName, 80).Uri;
			port = 80;
			parent.AddExcludedPort(port.Value);
		}
		else if (int.MaxValue == newPort.Value)
		{
			provisionedUri = parent.GenerateUniqueUri();
			port = provisionedUri.Port;
		}
		else
		{
			if (newPort.Value > 65535 || newPort.Value < 1)
			{
				throw new SPException(SPResource.GetString("NumberFieldRangeError", 1.ToString(CultureInfo.InvariantCulture), 65535.ToString(CultureInfo.InvariantCulture)));
			}
			if (newPort.Value == port.Value)
			{
				Tracer.TraceLogInfo("The port {0} is already set, so will not change it", port.Value);
			}
			else if (parent.ExcludedPorts.Contains(newPort.Value))
			{
				Tracer.TraceLogWarn("Port {0} has already been chosen.  Multiple provisioners may have chosen the same port but only one provisioner will be creating a default site thus there should not be a port collision.", newPort.Value);
				provisionedUri = new UriBuilder("http:", Environment.MachineName, newPort.Value).Uri;
				port = newPort;
			}
			else
			{
				provisionedUri = new UriBuilder("http:", Environment.MachineName, newPort.Value).Uri;
				port = newPort;
				parent.AddExcludedPort(port.Value);
			}
		}
		if (string.IsNullOrEmpty(webSiteName))
		{
			Tracer.TraceLogInfo("Web site name is null");
			webSiteName = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { "SharePoint", port.Value });
		}
		else
		{
			Regex regex = new Regex("(( ){1}(-){1}( ){1}[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			if (regex.IsMatch(webSiteName))
			{
				Tracer.TraceLogInfo("Found a match for the port at the end of the website");
				string replacement = string.Format(CultureInfo.InvariantCulture, " - {0}", new object[1] { port.Value });
				webSiteName = regex.Replace(webSiteName, replacement, 1);
			}
			else
			{
				Tracer.TraceLogInfo("Did not find a match for the port at the end of the website so we are adding it");
			}
		}
		Tracer.TraceLogInfo("Website name is {0}", webSiteName);
		Tracer.Leave("SPEvaluatorModeProvisioner.SetSiteSettings");
	}
}
