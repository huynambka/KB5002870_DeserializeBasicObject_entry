using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider
{
	// Token: 0x02001D62 RID: 7522
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class DatabaseContext
	{
		// Token: 0x06012985 RID: 76165 RVA: 0x00722B54 File Offset: 0x00720D54
		[Obsolete("Specify the installationLocaleId parameter.")]
		public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize)
			: this(serverContext, databaseName, packageSource, packageType, collation, 1033, siteId, siteSubscriptionId, appInstanceId, timeZoneId, databaseSize)
		{
		}

		// Token: 0x06012986 RID: 76166 RVA: 0x00722B80 File Offset: 0x00720D80
		public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize)
			: this(serverContext, databaseName, packageSource, packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, databaseSize, Guid.NewGuid(), new Version(1, 0, 0, 0), string.Empty, Guid.NewGuid(), false)
		{
		}

		// Token: 0x06012987 RID: 76167 RVA: 0x00722BC0 File Offset: 0x00720DC0
		public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize, Guid productId, Version version, string appTitle, Guid dacId, bool reserved)
		{
			this.m_appProperties = new Dictionary<string, string>();
			base..ctor();
			if (serverContext == null)
			{
				throw new ArgumentNullException("serverContext");
			}
			if (string.IsNullOrEmpty(databaseName))
			{
				throw new ArgumentNullException("databaseName");
			}
			this.Server = serverContext;
			this.DatabaseName = databaseName;
			this.PackageSource = packageSource;
			this.PackageType = packageType;
			this.Collation = collation;
			this.InstallationLocaleId = installationLocaleId;
			this.SiteId = siteId;
			this.SiteSubscriptionId = siteSubscriptionId;
			this.AppInstanceId = appInstanceId;
			this.TimeZone = timeZoneId;
			this.DatabaseSize = databaseSize;
			this.ProductId = productId;
			this.AppVersion = version;
			this.AppTitle = appTitle;
			this.DacId = dacId;
			this.Reserved = reserved;
		}

		// Token: 0x17005A2A RID: 23082
		// (get) Token: 0x06012988 RID: 76168 RVA: 0x00722C7C File Offset: 0x00720E7C
		// (set) Token: 0x06012989 RID: 76169 RVA: 0x00722C84 File Offset: 0x00720E84
		public ServerContext Server { get; set; }

		// Token: 0x17005A2B RID: 23083
		// (get) Token: 0x0601298A RID: 76170 RVA: 0x00722C8D File Offset: 0x00720E8D
		// (set) Token: 0x0601298B RID: 76171 RVA: 0x00722C95 File Offset: 0x00720E95
		public string DatabaseName { get; set; }

		// Token: 0x17005A2C RID: 23084
		// (get) Token: 0x0601298C RID: 76172 RVA: 0x00722C9E File Offset: 0x00720E9E
		// (set) Token: 0x0601298D RID: 76173 RVA: 0x00722CA6 File Offset: 0x00720EA6
		public PackageSource PackageSource { get; set; }

		// Token: 0x17005A2D RID: 23085
		// (get) Token: 0x0601298E RID: 76174 RVA: 0x00722CAF File Offset: 0x00720EAF
		// (set) Token: 0x0601298F RID: 76175 RVA: 0x00722CB7 File Offset: 0x00720EB7
		public string PackageType { get; set; }

		// Token: 0x17005A2E RID: 23086
		// (get) Token: 0x06012990 RID: 76176 RVA: 0x00722CC0 File Offset: 0x00720EC0
		// (set) Token: 0x06012991 RID: 76177 RVA: 0x00722CC8 File Offset: 0x00720EC8
		public string Collation { get; set; }

		// Token: 0x17005A2F RID: 23087
		// (get) Token: 0x06012992 RID: 76178 RVA: 0x00722CD1 File Offset: 0x00720ED1
		// (set) Token: 0x06012993 RID: 76179 RVA: 0x00722CD9 File Offset: 0x00720ED9
		public int InstallationLocaleId { get; set; }

		// Token: 0x17005A30 RID: 23088
		// (get) Token: 0x06012994 RID: 76180 RVA: 0x00722CE2 File Offset: 0x00720EE2
		// (set) Token: 0x06012995 RID: 76181 RVA: 0x00722CEA File Offset: 0x00720EEA
		public Guid SiteId { get; set; }

		// Token: 0x17005A31 RID: 23089
		// (get) Token: 0x06012996 RID: 76182 RVA: 0x00722CF3 File Offset: 0x00720EF3
		// (set) Token: 0x06012997 RID: 76183 RVA: 0x00722CFB File Offset: 0x00720EFB
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x17005A32 RID: 23090
		// (get) Token: 0x06012998 RID: 76184 RVA: 0x00722D04 File Offset: 0x00720F04
		// (set) Token: 0x06012999 RID: 76185 RVA: 0x00722D0C File Offset: 0x00720F0C
		public Guid AppInstanceId { get; set; }

		// Token: 0x17005A33 RID: 23091
		// (get) Token: 0x0601299A RID: 76186 RVA: 0x00722D15 File Offset: 0x00720F15
		// (set) Token: 0x0601299B RID: 76187 RVA: 0x00722D1D File Offset: 0x00720F1D
		public string TimeZone { get; set; }

		// Token: 0x17005A34 RID: 23092
		// (get) Token: 0x0601299C RID: 76188 RVA: 0x00722D26 File Offset: 0x00720F26
		// (set) Token: 0x0601299D RID: 76189 RVA: 0x00722D2E File Offset: 0x00720F2E
		public string DatabaseSize { get; set; }

		// Token: 0x17005A35 RID: 23093
		// (get) Token: 0x0601299E RID: 76190 RVA: 0x00722D37 File Offset: 0x00720F37
		// (set) Token: 0x0601299F RID: 76191 RVA: 0x00722D3F File Offset: 0x00720F3F
		public Guid ProductId { get; set; }

		// Token: 0x17005A36 RID: 23094
		// (get) Token: 0x060129A0 RID: 76192 RVA: 0x00722D48 File Offset: 0x00720F48
		// (set) Token: 0x060129A1 RID: 76193 RVA: 0x00722D50 File Offset: 0x00720F50
		public Guid DacId { get; set; }

		// Token: 0x17005A37 RID: 23095
		// (get) Token: 0x060129A2 RID: 76194 RVA: 0x00722D59 File Offset: 0x00720F59
		// (set) Token: 0x060129A3 RID: 76195 RVA: 0x00722D61 File Offset: 0x00720F61
		public Version AppVersion { get; set; }

		// Token: 0x17005A38 RID: 23096
		// (get) Token: 0x060129A4 RID: 76196 RVA: 0x00722D6A File Offset: 0x00720F6A
		// (set) Token: 0x060129A5 RID: 76197 RVA: 0x00722D72 File Offset: 0x00720F72
		public string AppTitle { get; set; }

		// Token: 0x17005A39 RID: 23097
		// (get) Token: 0x060129A6 RID: 76198 RVA: 0x00722D7B File Offset: 0x00720F7B
		// (set) Token: 0x060129A7 RID: 76199 RVA: 0x00722D83 File Offset: 0x00720F83
		public bool Reserved { get; set; }

		// Token: 0x17005A3A RID: 23098
		// (get) Token: 0x060129A8 RID: 76200 RVA: 0x00722D8C File Offset: 0x00720F8C
		public Dictionary<string, string> AppProperties
		{
			get
			{
				return this.m_appProperties;
			}
		}

		// Token: 0x060129A9 RID: 76201 RVA: 0x00722D94 File Offset: 0x00720F94
		public void AddProperties(Dictionary<string, string> properties)
		{
			foreach (KeyValuePair<string, string> keyValuePair in properties)
			{
				this.AppProperties[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x060129AA RID: 76202 RVA: 0x00722DF4 File Offset: 0x00720FF4
		private DatabaseContext()
		{
			this.m_appProperties = new Dictionary<string, string>();
			base..ctor();
		}

		// Token: 0x0400C3D4 RID: 50132
		private readonly Dictionary<string, string> m_appProperties;
	}
}
