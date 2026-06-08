using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A6F RID: 2671
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebApplicationBuilder
	{
		// Token: 0x1700208B RID: 8331
		// (get) Token: 0x0600715E RID: 29022 RVA: 0x003492C3 File Offset: 0x003474C3
		// (set) Token: 0x0600715F RID: 29023 RVA: 0x003492CB File Offset: 0x003474CB
		public bool AutomaticallyResetDefaultsAfterCreation
		{
			get
			{
				return this.m_AutomaticallyResetDefaultsAfterCreation;
			}
			set
			{
				this.m_AutomaticallyResetDefaultsAfterCreation = value;
			}
		}

		// Token: 0x1700208C RID: 8332
		// (get) Token: 0x06007160 RID: 29024 RVA: 0x003492D4 File Offset: 0x003474D4
		// (set) Token: 0x06007161 RID: 29025 RVA: 0x003492DC File Offset: 0x003474DC
		public SPWebService WebService
		{
			get
			{
				return this.m_WebService;
			}
			set
			{
				this.m_WebService = value;
			}
		}

		// Token: 0x1700208D RID: 8333
		// (get) Token: 0x06007162 RID: 29026 RVA: 0x003492E5 File Offset: 0x003474E5
		// (set) Token: 0x06007163 RID: 29027 RVA: 0x003492ED File Offset: 0x003474ED
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x1700208E RID: 8334
		// (get) Token: 0x06007164 RID: 29028 RVA: 0x003492F6 File Offset: 0x003474F6
		// (set) Token: 0x06007165 RID: 29029 RVA: 0x003492FE File Offset: 0x003474FE
		public Uri DefaultZoneUri
		{
			get
			{
				return this.m_DefaultZoneUri;
			}
			set
			{
				this.m_DefaultZoneUri = value;
				this.m_DefaultZoneUriCustomized = true;
			}
		}

		// Token: 0x1700208F RID: 8335
		// (get) Token: 0x06007166 RID: 29030 RVA: 0x0034930E File Offset: 0x0034750E
		// (set) Token: 0x06007167 RID: 29031 RVA: 0x00349316 File Offset: 0x00347516
		public string ApplicationPoolId
		{
			get
			{
				return this.m_ApplicationPoolId;
			}
			set
			{
				this.m_ApplicationPoolId = value;
			}
		}

		// Token: 0x17002090 RID: 8336
		// (get) Token: 0x06007168 RID: 29032 RVA: 0x0034931F File Offset: 0x0034751F
		// (set) Token: 0x06007169 RID: 29033 RVA: 0x00349327 File Offset: 0x00347527
		public IdentityType IdentityType
		{
			get
			{
				return this.m_IdentityType;
			}
			set
			{
				this.m_IdentityType = value;
			}
		}

		// Token: 0x17002091 RID: 8337
		// (get) Token: 0x0600716A RID: 29034 RVA: 0x00349330 File Offset: 0x00347530
		// (set) Token: 0x0600716B RID: 29035 RVA: 0x00349338 File Offset: 0x00347538
		public SPManagedAccount ManagedAccount
		{
			get
			{
				return this.m_ManagedAccount;
			}
			set
			{
				this.m_ManagedAccount = value;
			}
		}

		// Token: 0x17002092 RID: 8338
		// (get) Token: 0x0600716C RID: 29036 RVA: 0x00349341 File Offset: 0x00347541
		// (set) Token: 0x0600716D RID: 29037 RVA: 0x00349349 File Offset: 0x00347549
		public string ApplicationPoolUsername
		{
			get
			{
				return this.m_ApplicationPoolUsername;
			}
			set
			{
				this.m_ApplicationPoolUsername = value;
			}
		}

		// Token: 0x17002093 RID: 8339
		// (get) Token: 0x0600716E RID: 29038 RVA: 0x00349352 File Offset: 0x00347552
		// (set) Token: 0x0600716F RID: 29039 RVA: 0x0034935A File Offset: 0x0034755A
		public SecureString ApplicationPoolPassword
		{
			get
			{
				return this.m_ApplicationPoolPassword;
			}
			set
			{
				this.m_ApplicationPoolPassword = value;
			}
		}

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x06007170 RID: 29040 RVA: 0x00349363 File Offset: 0x00347563
		// (set) Token: 0x06007171 RID: 29041 RVA: 0x0034936B File Offset: 0x0034756B
		public string ServerComment
		{
			get
			{
				return this.m_ServerComment;
			}
			set
			{
				this.m_ServerComment = value;
			}
		}

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x06007172 RID: 29042 RVA: 0x00349374 File Offset: 0x00347574
		// (set) Token: 0x06007173 RID: 29043 RVA: 0x0034937C File Offset: 0x0034757C
		public string HostHeader
		{
			get
			{
				return this.m_HostHeader;
			}
			set
			{
				this.m_HostHeader = value;
				this.ResetUri();
			}
		}

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x06007174 RID: 29044 RVA: 0x0034938B File Offset: 0x0034758B
		// (set) Token: 0x06007175 RID: 29045 RVA: 0x00349393 File Offset: 0x00347593
		public int Port
		{
			get
			{
				return this.m_Port;
			}
			set
			{
				this.m_Port = value;
				this.ResetUri();
			}
		}

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x06007176 RID: 29046 RVA: 0x003493A2 File Offset: 0x003475A2
		// (set) Token: 0x06007177 RID: 29047 RVA: 0x003493AA File Offset: 0x003475AA
		public bool AllowAnonymousAccess
		{
			get
			{
				return this.m_AllowAnonymousAccess;
			}
			set
			{
				this.m_AllowAnonymousAccess = value;
			}
		}

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x06007178 RID: 29048 RVA: 0x003493B3 File Offset: 0x003475B3
		// (set) Token: 0x06007179 RID: 29049 RVA: 0x003493BB File Offset: 0x003475BB
		public DirectoryInfo RootDirectory
		{
			get
			{
				return this.m_RootDirectory;
			}
			set
			{
				this.m_RootDirectory = value;
			}
		}

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x0600717A RID: 29050 RVA: 0x003493C4 File Offset: 0x003475C4
		// (set) Token: 0x0600717B RID: 29051 RVA: 0x003493CC File Offset: 0x003475CC
		public bool UseNTLMExclusively
		{
			get
			{
				return this.m_UseNTLMExclusively;
			}
			set
			{
				this.m_UseNTLMExclusively = value;
			}
		}

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x0600717C RID: 29052 RVA: 0x003493D5 File Offset: 0x003475D5
		// (set) Token: 0x0600717D RID: 29053 RVA: 0x003493DD File Offset: 0x003475DD
		public bool UseSecureSocketsLayer
		{
			get
			{
				return this.m_UseSecureSocketsLayer;
			}
			set
			{
				this.m_UseSecureSocketsLayer = value;
				this.ResetUri();
			}
		}

		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x0600717E RID: 29054 RVA: 0x003493EC File Offset: 0x003475EC
		// (set) Token: 0x0600717F RID: 29055 RVA: 0x003493F4 File Offset: 0x003475F4
		public bool CreateNewDatabase
		{
			get
			{
				return this.m_CreateNewDatabase;
			}
			set
			{
				this.m_CreateNewDatabase = value;
			}
		}

		// Token: 0x1700209C RID: 8348
		// (get) Token: 0x06007180 RID: 29056 RVA: 0x003493FD File Offset: 0x003475FD
		// (set) Token: 0x06007181 RID: 29057 RVA: 0x00349405 File Offset: 0x00347605
		public string DatabaseServer
		{
			get
			{
				return this.m_DatabaseServer;
			}
			set
			{
				this.m_DatabaseServer = value;
			}
		}

		// Token: 0x1700209D RID: 8349
		// (get) Token: 0x06007182 RID: 29058 RVA: 0x0034940E File Offset: 0x0034760E
		// (set) Token: 0x06007183 RID: 29059 RVA: 0x00349416 File Offset: 0x00347616
		public string DatabaseName
		{
			get
			{
				return this.m_DatabaseName;
			}
			set
			{
				this.m_DatabaseName = value;
			}
		}

		// Token: 0x1700209E RID: 8350
		// (get) Token: 0x06007184 RID: 29060 RVA: 0x0034941F File Offset: 0x0034761F
		// (set) Token: 0x06007185 RID: 29061 RVA: 0x00349427 File Offset: 0x00347627
		public string DatabaseUsername
		{
			get
			{
				return this.m_DatabaseUsername;
			}
			set
			{
				this.m_DatabaseUsername = value;
			}
		}

		// Token: 0x1700209F RID: 8351
		// (get) Token: 0x06007186 RID: 29062 RVA: 0x00349430 File Offset: 0x00347630
		// (set) Token: 0x06007187 RID: 29063 RVA: 0x00349438 File Offset: 0x00347638
		public string DatabasePassword
		{
			get
			{
				return this.m_DatabasePassword;
			}
			set
			{
				this.m_DatabasePassword = value;
			}
		}

		// Token: 0x170020A0 RID: 8352
		// (get) Token: 0x06007188 RID: 29064 RVA: 0x00349441 File Offset: 0x00347641
		// (set) Token: 0x06007189 RID: 29065 RVA: 0x00349449 File Offset: 0x00347649
		public SPSearchServiceInstance SearchServiceInstance
		{
			get
			{
				return this.m_SearchServiceInstance;
			}
			set
			{
				this.m_SearchServiceInstance = value;
			}
		}

		// Token: 0x0600718A RID: 29066 RVA: 0x00349452 File Offset: 0x00347652
		public SPWebApplicationBuilder(SPFarm farm)
		{
			if (farm == null)
			{
				throw new ArgumentNullException();
			}
			this.m_Farm = farm;
			this.ResetDefaults();
		}

		// Token: 0x0600718B RID: 29067 RVA: 0x00349480 File Offset: 0x00347680
		public SPWebApplication Create()
		{
			SPWebApplication spwebApplication;
			if (null != this.ManagedAccount)
			{
				SPProcessAccount spprocessAccount = new SPProcessAccount(this.ManagedAccount);
				spwebApplication = SPWebApplication.CreateDefaultInstance(this.WebService, this.Id, this.ApplicationPoolId, spprocessAccount, this.ServerComment, this.UseSecureSocketsLayer, this.HostHeader, this.Port, this.AllowAnonymousAccess, this.RootDirectory, this.DefaultZoneUri, this.UseNTLMExclusively, this.CreateNewDatabase, this.DatabaseServer, this.DatabaseName, this.DatabaseUsername, this.DatabasePassword, this.SearchServiceInstance, true);
			}
			else
			{
				spwebApplication = SPWebApplication.CreateDefaultInstance(this.WebService, this.Id, this.ApplicationPoolId, this.IdentityType, this.ApplicationPoolUsername, this.ApplicationPoolPassword, this.ServerComment, this.UseSecureSocketsLayer, this.HostHeader, this.Port, this.AllowAnonymousAccess, this.RootDirectory, this.DefaultZoneUri, this.UseNTLMExclusively, this.CreateNewDatabase, this.DatabaseServer, this.DatabaseName, this.DatabaseUsername, this.DatabasePassword, this.SearchServiceInstance, true);
			}
			if (this.AutomaticallyResetDefaultsAfterCreation)
			{
				this.ResetDefaults();
			}
			return spwebApplication;
		}

		// Token: 0x0600718C RID: 29068 RVA: 0x003495A8 File Offset: 0x003477A8
		public void ResetDefaults()
		{
			this.m_Port = SPGlobalAdmin.GenerateRandomPort();
			this.m_HostHeader = string.Empty;
			string text = string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[] { this.m_HostHeader, this.m_Port });
			this.m_ServerComment = text;
			this.m_AllowAnonymousAccess = false;
			this.m_RootDirectory = new DirectoryInfo(SPAdministrationServiceUtilities.VdirPath + this.m_HostHeader + this.m_Port);
			this.m_UseNTLMExclusively = false;
			this.m_UseSecureSocketsLayer = false;
			this.m_DefaultZoneUriCustomized = false;
			this.m_WebService = this.m_Farm.Services.GetValue<SPWebService>();
			this.m_Id = Guid.NewGuid();
			this.ResetUri();
			this.m_ApplicationPoolId = text;
			this.m_IdentityType = IdentityType.NetworkService;
			this.m_ApplicationPoolUsername = null;
			this.m_ApplicationPoolPassword = null;
			this.m_CreateNewDatabase = true;
			this.m_DatabaseServer = SPSqlConnectionString.GetNormalizedDataSource(this.m_WebService.DefaultDatabaseInstance.Server.Name, this.m_WebService.DefaultDatabaseInstance.Instance);
			this.m_DatabaseName = text;
			this.m_DatabaseUsername = this.m_WebService.DefaultDatabaseUsername;
			this.m_DatabasePassword = this.m_WebService.DefaultDatabasePassword;
			this.SearchServiceInstance = this.FindAvailableSearchServiceInstance();
		}

		// Token: 0x0600718D RID: 29069 RVA: 0x003496F4 File Offset: 0x003478F4
		private void ResetUri()
		{
			if (!this.m_DefaultZoneUriCustomized)
			{
				this.m_DefaultZoneUri = new UriBuilder
				{
					Scheme = (this.m_UseSecureSocketsLayer ? Uri.UriSchemeHttps : Uri.UriSchemeHttp),
					Host = (string.IsNullOrEmpty(this.m_HostHeader) ? Environment.MachineName : this.m_HostHeader),
					Port = this.m_Port
				}.Uri;
			}
		}

		// Token: 0x0600718E RID: 29070 RVA: 0x00349764 File Offset: 0x00347964
		private SPSearchServiceInstance FindAvailableSearchServiceInstance()
		{
			SPSearchService value = this.m_Farm.Services.GetValue<SPSearchService>("SPSearch4");
			if (value != null)
			{
				SPServiceInstanceDependencyCollection instances = value.Instances;
				foreach (SPServiceInstance spserviceInstance in instances)
				{
					if (!(spserviceInstance as SPSearchServiceInstance == null) && spserviceInstance.Status == SPObjectStatus.Online)
					{
						return (SPSearchServiceInstance)spserviceInstance;
					}
				}
			}
			return null;
		}

		// Token: 0x040041CD RID: 16845
		private SPFarm m_Farm;

		// Token: 0x040041CE RID: 16846
		private bool m_AutomaticallyResetDefaultsAfterCreation = true;

		// Token: 0x040041CF RID: 16847
		private SPWebService m_WebService;

		// Token: 0x040041D0 RID: 16848
		private Guid m_Id;

		// Token: 0x040041D1 RID: 16849
		private bool m_DefaultZoneUriCustomized;

		// Token: 0x040041D2 RID: 16850
		private Uri m_DefaultZoneUri;

		// Token: 0x040041D3 RID: 16851
		private string m_ApplicationPoolId;

		// Token: 0x040041D4 RID: 16852
		private IdentityType m_IdentityType;

		// Token: 0x040041D5 RID: 16853
		private SPManagedAccount m_ManagedAccount;

		// Token: 0x040041D6 RID: 16854
		private string m_ApplicationPoolUsername;

		// Token: 0x040041D7 RID: 16855
		private SecureString m_ApplicationPoolPassword;

		// Token: 0x040041D8 RID: 16856
		private string m_ServerComment;

		// Token: 0x040041D9 RID: 16857
		private string m_HostHeader;

		// Token: 0x040041DA RID: 16858
		private int m_Port;

		// Token: 0x040041DB RID: 16859
		private bool m_AllowAnonymousAccess;

		// Token: 0x040041DC RID: 16860
		private DirectoryInfo m_RootDirectory;

		// Token: 0x040041DD RID: 16861
		private bool m_UseNTLMExclusively;

		// Token: 0x040041DE RID: 16862
		private bool m_UseSecureSocketsLayer;

		// Token: 0x040041DF RID: 16863
		private bool m_CreateNewDatabase;

		// Token: 0x040041E0 RID: 16864
		private string m_DatabaseServer;

		// Token: 0x040041E1 RID: 16865
		private string m_DatabaseName;

		// Token: 0x040041E2 RID: 16866
		private string m_DatabaseUsername;

		// Token: 0x040041E3 RID: 16867
		private string m_DatabasePassword;

		// Token: 0x040041E4 RID: 16868
		private SPSearchServiceInstance m_SearchServiceInstance;
	}
}
