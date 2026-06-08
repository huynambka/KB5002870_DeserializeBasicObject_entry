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

namespace Microsoft.SharePoint
{
	// Token: 0x02000C82 RID: 3202
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPEvaluatorModeProvisioner
	{
		// Token: 0x06008964 RID: 35172 RVA: 0x003CE5C8 File Offset: 0x003CC7C8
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
			this.parent = provisioningParent;
			this.name = provisionerName;
			this.siteTemplate = "STS";
			this.ApplyDefaults();
			Tracer.Leave("SPEvaluatorModeProvisioner.SPEvaluatorModeProvisioning");
		}

		// Token: 0x17002901 RID: 10497
		// (get) Token: 0x06008965 RID: 35173 RVA: 0x003CE660 File Offset: 0x003CC860
		public SPEvaluatorModeProvisioning Owner
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17002902 RID: 10498
		// (get) Token: 0x06008966 RID: 35174 RVA: 0x003CE668 File Offset: 0x003CC868
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17002903 RID: 10499
		// (get) Token: 0x06008967 RID: 35175 RVA: 0x003CE670 File Offset: 0x003CC870
		// (set) Token: 0x06008968 RID: 35176 RVA: 0x003CE678 File Offset: 0x003CC878
		public int? Port
		{
			get
			{
				return this.port;
			}
			set
			{
				if (value != null)
				{
					this.SetSiteSettings(value);
					return;
				}
				this.port = value;
			}
		}

		// Token: 0x17002904 RID: 10500
		// (get) Token: 0x06008969 RID: 35177 RVA: 0x003CE692 File Offset: 0x003CC892
		// (set) Token: 0x0600896A RID: 35178 RVA: 0x003CE69A File Offset: 0x003CC89A
		public string ProvisioningAssemblyTemplate
		{
			get
			{
				return this.provisioningAssemblyTemplate;
			}
			set
			{
				this.provisioningAssemblyTemplate = value;
			}
		}

		// Token: 0x17002905 RID: 10501
		// (get) Token: 0x0600896B RID: 35179 RVA: 0x003CE6A3 File Offset: 0x003CC8A3
		// (set) Token: 0x0600896C RID: 35180 RVA: 0x003CE6AB File Offset: 0x003CC8AB
		public string SiteTemplate
		{
			get
			{
				return this.siteTemplate;
			}
			set
			{
				this.siteTemplate = value;
			}
		}

		// Token: 0x17002906 RID: 10502
		// (get) Token: 0x0600896D RID: 35181 RVA: 0x003CE6B4 File Offset: 0x003CC8B4
		// (set) Token: 0x0600896E RID: 35182 RVA: 0x003CE6BC File Offset: 0x003CC8BC
		public string SiteTitle
		{
			get
			{
				return this.siteTitle;
			}
			set
			{
				this.siteTitle = value;
			}
		}

		// Token: 0x17002907 RID: 10503
		// (get) Token: 0x0600896F RID: 35183 RVA: 0x003CE6C5 File Offset: 0x003CC8C5
		// (set) Token: 0x06008970 RID: 35184 RVA: 0x003CE6CD File Offset: 0x003CC8CD
		public string SiteOwnerAccount
		{
			get
			{
				return this.siteOwnerAccount;
			}
			set
			{
				this.siteOwnerAccount = value;
			}
		}

		// Token: 0x17002908 RID: 10504
		// (get) Token: 0x06008971 RID: 35185 RVA: 0x003CE6D6 File Offset: 0x003CC8D6
		// (set) Token: 0x06008972 RID: 35186 RVA: 0x003CE6DE File Offset: 0x003CC8DE
		public string DatabaseInstanceName
		{
			get
			{
				return this.databaseInstance;
			}
			set
			{
				this.databaseInstance = value;
			}
		}

		// Token: 0x17002909 RID: 10505
		// (get) Token: 0x06008973 RID: 35187 RVA: 0x003CE6E7 File Offset: 0x003CC8E7
		// (set) Token: 0x06008974 RID: 35188 RVA: 0x003CE6EF File Offset: 0x003CC8EF
		public string ApplicationPoolName
		{
			get
			{
				return this.siteApplicationPoolName;
			}
			set
			{
				this.siteApplicationPoolName = value;
			}
		}

		// Token: 0x1700290A RID: 10506
		// (get) Token: 0x06008975 RID: 35189 RVA: 0x003CE6F8 File Offset: 0x003CC8F8
		// (set) Token: 0x06008976 RID: 35190 RVA: 0x003CE700 File Offset: 0x003CC900
		public string ApplicationPoolUser
		{
			get
			{
				return this.applicationPoolUser;
			}
			set
			{
				this.applicationPoolUser = value;
			}
		}

		// Token: 0x1700290B RID: 10507
		// (get) Token: 0x06008977 RID: 35191 RVA: 0x003CE709 File Offset: 0x003CC909
		// (set) Token: 0x06008978 RID: 35192 RVA: 0x003CE711 File Offset: 0x003CC911
		public SecureString ApplicationPoolPassword
		{
			private get
			{
				return this.applicationPoolPassword;
			}
			set
			{
				this.applicationPoolPassword = value;
			}
		}

		// Token: 0x1700290C RID: 10508
		// (get) Token: 0x06008979 RID: 35193 RVA: 0x003CE71A File Offset: 0x003CC91A
		// (set) Token: 0x0600897A RID: 35194 RVA: 0x003CE724 File Offset: 0x003CC924
		public string SiteRelativeUrl
		{
			get
			{
				return this.siteRelativeUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.siteRelativeUrl = "/";
					return;
				}
				if (!value.StartsWith("/", true, CultureInfo.InvariantCulture))
				{
					this.siteRelativeUrl = "/" + value;
					return;
				}
				this.siteRelativeUrl = value;
			}
		}

		// Token: 0x1700290D RID: 10509
		// (get) Token: 0x0600897B RID: 35195 RVA: 0x003CE771 File Offset: 0x003CC971
		// (set) Token: 0x0600897C RID: 35196 RVA: 0x003CE779 File Offset: 0x003CC979
		public string WebSiteName
		{
			get
			{
				return this.webSiteName;
			}
			set
			{
				this.webSiteName = value;
			}
		}

		// Token: 0x1700290E RID: 10510
		// (get) Token: 0x0600897D RID: 35197 RVA: 0x003CE782 File Offset: 0x003CC982
		public Uri ProvisionedUri
		{
			get
			{
				return this.provisionedUri;
			}
		}

		// Token: 0x1700290F RID: 10511
		// (get) Token: 0x0600897E RID: 35198 RVA: 0x003CE78A File Offset: 0x003CC98A
		public SPSite ProvisionedSite
		{
			get
			{
				return this.site;
			}
		}

		// Token: 0x17002910 RID: 10512
		// (get) Token: 0x0600897F RID: 35199 RVA: 0x003CE792 File Offset: 0x003CC992
		public SPWeb ProvisionedWeb
		{
			get
			{
				return this.web;
			}
		}

		// Token: 0x06008980 RID: 35200 RVA: 0x003CE79C File Offset: 0x003CC99C
		public virtual bool IsProvisioned()
		{
			Tracer.Enter("SPEvaluatorModeProvisioner.IsProvisioned");
			SPSite spsite = null;
			SPWeb spweb = null;
			Uri uri = null;
			this.ApplyDefaults();
			bool flag = this.parent.TryGetIsSiteProvisioned(this.siteTemplate, this.siteRelativeUrl, null, out spsite, out spweb, out uri);
			if (flag)
			{
				this.port = new int?(uri.Port);
				this.databaseInstance = spsite.ContentDatabase.Server;
				this.siteTitle = spweb.Title;
				this.provisionedUri = uri;
				this.siteTemplate = spweb.WebTemplate;
				this.siteApplicationPoolName = spsite.WebApplication.ApplicationPool.Name;
				this.webSiteName = spsite.IisSettings.ServerComment;
				this.site = spsite;
				this.web = spweb;
			}
			Tracer.Leave("SPEvaluatorModeProvisioner.IsProvisioned");
			return flag;
		}

		// Token: 0x06008981 RID: 35201 RVA: 0x003CE870 File Offset: 0x003CCA70
		public virtual void Provision()
		{
			Tracer.Enter("SPEvaluatorModeProvisioner.Provision");
			this.ApplyDefaults();
			if (!this.IsProvisioned())
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin();
				Tracer.TraceLogInfo("The default site url is {0}, port {1}", new object[]
				{
					this.provisionedUri.ToString(),
					this.provisionedUri.Port
				});
				text = this.SiteOwnerAccount;
				if (string.IsNullOrEmpty(text))
				{
					Tracer.TraceLogError("The owner account is null or empty.", new object[0]);
					throw new ArgumentNullException("ownerAccount");
				}
				Tracer.TraceLogInfo("The owner account for the default site is {0}", new object[] { text });
				try
				{
					SPUtility.GetNTFullNameandEmailfromLogin(spglobalAdmin, text, out text3, out text2);
				}
				catch (SPException ex)
				{
					Tracer.TraceLogInfo("SPUtility.GetNTFullNameandEmailfromLogin failed to get display and email for {0}.  Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.  We are going to ignore because this stuff is optional", new object[]
					{
						text,
						ex.Message,
						ex.GetType().ToString(),
						ex.Source,
						ex.StackTrace
					});
				}
				catch (Win32Exception ex2)
				{
					Tracer.TraceLogInfo("SPUtility.GetNTFullNameandEmailfromLogin failed to get display and email for {0}.  Win32Exception thrown was SPException.  Exception message {1}, Exception type {2}, Exception source {3}, Exception stack {4}.  We are going to ignore because this stuff is optional", new object[]
					{
						text,
						ex2.Message,
						ex2.GetType().ToString(),
						ex2.Source,
						ex2.StackTrace
					});
				}
				if (text2 == null || text2.Length == 0)
				{
					text2 = SPResource.GetString("SomeoneExampleCom", new object[0]);
				}
				Tracer.TraceLogInfo("The owner email for the default site is {0}", new object[] { text2 });
				if (SPWebService.ContentService == null)
				{
					Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService is null.", new object[0]);
					throw new ArgumentNullException("SPWebService.ContentService");
				}
				if (SPWebService.ContentService.DefaultDatabaseInstance == null)
				{
					Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService.DefaultDatabaseInstance is null.", new object[0]);
					throw new ArgumentNullException("SPWebService.ContentService.DefaultDatabaseInstance");
				}
				string normalizedDataSource = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
				if (string.IsNullOrEmpty(normalizedDataSource))
				{
					Tracer.TraceLogError("SPEvaluatorModeProvisioner.Provision failed: SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource is null.", new object[0]);
					throw new ArgumentNullException("SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource");
				}
				Tracer.TraceLogInfo("The db server for the default site is {0}", new object[] { normalizedDataSource });
				string text4;
				if (!string.IsNullOrEmpty(this.provisioningAssemblyTemplate))
				{
					text4 = this.provisioningAssemblyTemplate;
				}
				else
				{
					text4 = this.siteTemplate;
				}
				SPWebApplication spwebApplication = SPWebApplication.Lookup(this.provisionedUri);
				SPSite spsite;
				if (null == spwebApplication)
				{
					Tracer.TraceLogInfo("Calling SPGlobalAdmin.ExtendVirtualServer()", new object[0]);
					SPVirtualServer spvirtualServer = spglobalAdmin.ExtendVirtualServerCore(true, true, normalizedDataSource, null, null, null, this.provisionedUri, this.webSiteName, true, this.siteApplicationPoolName, SPProcessIdentity.GetIdentityType(this.ApplicationPoolUser) == IdentityType.SpecificUser, this.ApplicationPoolUser, this.ApplicationPoolPassword, false, Guid.NewGuid(), false, false);
					Tracer.TraceLogInfo("SPGlobalAdmin.ExtendVirtualServer() succeeded.  Now, creating the site using the {0} template", new object[] { text4 });
					spsite = spvirtualServer.Sites.Add(new UriBuilder(this.provisionedUri.Scheme, this.provisionedUri.Host, this.provisionedUri.Port).ToString(), this.siteTitle, null, 0U, text4, text, text3, text2);
				}
				else
				{
					spsite = spwebApplication.Sites.Add(new UriBuilder(this.provisionedUri.Scheme, this.provisionedUri.Host, this.provisionedUri.Port).ToString(), this.siteTitle, null, 0U, text4, text, text3, text2);
				}
				Tracer.TraceLogInfo("Successfully created the default content site. Now, creating default SharePoint groups.", new object[0]);
				SPWeb rootWeb = spsite.RootWeb;
				SPUtilityInternal.CreateDefaultSharePointGroups(rootWeb);
				Tracer.TraceLogInfo("Default sharepoint groups were created.", new object[0]);
				rootWeb.Close();
				spsite.Close();
				this.site = spsite;
				this.web = rootWeb;
			}
			else
			{
				Tracer.TraceLogInfo("A default content site already exists on this server, so we will not re-create it", new object[0]);
			}
			SPWebService contentService = SPWebService.ContentService;
			if (null == contentService)
			{
				Tracer.TraceLogError("This server does not have a content service installed.  This server should have been created when joined to a farm", new object[0]);
				throw new SPException(SPResource.GetString("NoFarmObject", null));
			}
			SPWebServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>();
			if (null == value)
			{
				Tracer.TraceLogError("This content service does not have a content service instance.  One has not been created yet.", new object[0]);
				throw new SPException(SPResource.GetString("NoFarmObject", null));
			}
			Tracer.TraceLogInfo("Status of the content service instance is {0}", new object[] { value.Status });
			value.Status = SPObjectStatus.Online;
			Tracer.TraceLogInfo("Changed status of the content service instance to {0}", new object[] { SPObjectStatus.Online });
			Tracer.Leave("SPEvaluatorModeProvisioner.Provision");
		}

		// Token: 0x06008982 RID: 35202 RVA: 0x003CED20 File Offset: 0x003CCF20
		private void ApplyDefaults()
		{
			Tracer.Enter("SPEvaluatorModeProvisioner.ApplyDefaults");
			if (string.IsNullOrEmpty(this.siteApplicationPoolName))
			{
				this.siteApplicationPoolName = null;
			}
			if (string.IsNullOrEmpty(this.siteOwnerAccount))
			{
				string environmentVariable = Environment.GetEnvironmentVariable("USERDOMAIN");
				string environmentVariable2 = Environment.GetEnvironmentVariable("USERNAME");
				if (string.IsNullOrEmpty(environmentVariable2))
				{
					Tracer.TraceLogInfo("Environment.GetEnvironmentVariable returned empty user name for SiteOwnerAccount.", new object[0]);
					this.siteOwnerAccount = null;
				}
				else if (string.IsNullOrEmpty(environmentVariable))
				{
					Tracer.TraceLogInfo("Environment.GetEnvironmentVariable returned empty user domain for SiteOwnerAccount.", new object[0]);
					this.siteOwnerAccount = environmentVariable2;
				}
				else
				{
					this.siteOwnerAccount = environmentVariable + "\\" + environmentVariable2;
				}
			}
			if (string.IsNullOrEmpty(this.databaseInstance))
			{
				if (SPUtility.UseWYukon)
				{
					this.databaseInstance = "Microsoft##SSEE";
				}
				else
				{
					this.databaseInstance = "Sharepoint";
				}
			}
			this.SetSiteSettings(this.port);
			Tracer.Leave("SPEvaluatorModeProvisioner.ApplyDefaults");
		}

		// Token: 0x06008983 RID: 35203 RVA: 0x003CEE04 File Offset: 0x003CD004
		private void SetSiteSettings(int? newPort)
		{
			Tracer.Enter("SPEvaluatorModeProvisioner.SetSiteSettings");
			if (newPort == null)
			{
				if (this.parent.ExcludedPorts.Contains(80))
				{
					Tracer.TraceLogWarn("The default port {0} is has already been chosen.  Multiple provisioners may have chosen the same port but only one provisioner will be creating a default site thus there should not be a port collision.", new object[0]);
				}
				Tracer.TraceLogInfo("Using the default port of {0}.  This means that if there is already a virtual server using port {1}, then it will be stopped", new object[] { 80, 80 });
				this.provisionedUri = new UriBuilder("http:", Environment.MachineName, 80).Uri;
				this.port = new int?(80);
				this.parent.AddExcludedPort(this.port.Value);
			}
			else if (2147483647 == newPort.Value)
			{
				this.provisionedUri = this.parent.GenerateUniqueUri();
				this.port = new int?(this.provisionedUri.Port);
			}
			else
			{
				if (newPort.Value > 65535 || newPort.Value < 1)
				{
					throw new SPException(SPResource.GetString("NumberFieldRangeError", new object[]
					{
						1.ToString(CultureInfo.InvariantCulture),
						65535.ToString(CultureInfo.InvariantCulture)
					}));
				}
				if (newPort.Value == this.port.Value)
				{
					Tracer.TraceLogInfo("The port {0} is already set, so will not change it", new object[] { this.port.Value });
				}
				else if (this.parent.ExcludedPorts.Contains(newPort.Value))
				{
					Tracer.TraceLogWarn("Port {0} has already been chosen.  Multiple provisioners may have chosen the same port but only one provisioner will be creating a default site thus there should not be a port collision.", new object[] { newPort.Value });
					this.provisionedUri = new UriBuilder("http:", Environment.MachineName, newPort.Value).Uri;
					this.port = newPort;
				}
				else
				{
					this.provisionedUri = new UriBuilder("http:", Environment.MachineName, newPort.Value).Uri;
					this.port = newPort;
					this.parent.AddExcludedPort(this.port.Value);
				}
			}
			if (string.IsNullOrEmpty(this.webSiteName))
			{
				Tracer.TraceLogInfo("Web site name is null", new object[0]);
				this.webSiteName = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[]
				{
					"SharePoint",
					this.port.Value
				});
			}
			else
			{
				Regex regex = new Regex("(( ){1}(-){1}( ){1}[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
				if (regex.IsMatch(this.webSiteName))
				{
					Tracer.TraceLogInfo("Found a match for the port at the end of the website", new object[0]);
					string text = string.Format(CultureInfo.InvariantCulture, " - {0}", new object[] { this.port.Value });
					this.webSiteName = regex.Replace(this.webSiteName, text, 1);
				}
				else
				{
					Tracer.TraceLogInfo("Did not find a match for the port at the end of the website so we are adding it", new object[0]);
				}
			}
			Tracer.TraceLogInfo("Website name is {0}", new object[] { this.webSiteName });
			Tracer.Leave("SPEvaluatorModeProvisioner.SetSiteSettings");
		}

		// Token: 0x04004D66 RID: 19814
		protected Uri provisionedUri;

		// Token: 0x04004D67 RID: 19815
		private string siteOwnerAccount;

		// Token: 0x04004D68 RID: 19816
		private string name;

		// Token: 0x04004D69 RID: 19817
		private string databaseInstance;

		// Token: 0x04004D6A RID: 19818
		private string provisioningAssemblyTemplate;

		// Token: 0x04004D6B RID: 19819
		private string siteTitle;

		// Token: 0x04004D6C RID: 19820
		private string siteTemplate;

		// Token: 0x04004D6D RID: 19821
		private string siteRelativeUrl = "/";

		// Token: 0x04004D6E RID: 19822
		private string siteApplicationPoolName;

		// Token: 0x04004D6F RID: 19823
		private SPSite site;

		// Token: 0x04004D70 RID: 19824
		private SPWeb web;

		// Token: 0x04004D71 RID: 19825
		private SPEvaluatorModeProvisioning parent;

		// Token: 0x04004D72 RID: 19826
		private string webSiteName;

		// Token: 0x04004D73 RID: 19827
		private int? port;

		// Token: 0x04004D74 RID: 19828
		private string applicationPoolUser = "NetworkService";

		// Token: 0x04004D75 RID: 19829
		private SecureString applicationPoolPassword;
	}
}
