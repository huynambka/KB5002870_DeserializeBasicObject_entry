using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200084B RID: 2123
	[Guid("90366CC7-06B5-4e15-A616-2FD806648522")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseService : SPWindowsService
	{
		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x06005707 RID: 22279 RVA: 0x002A0BC5 File Offset: 0x0029EDC5
		// (set) Token: 0x06005708 RID: 22280 RVA: 0x002A0BCD File Offset: 0x0029EDCD
		public int ConnectionTimeout
		{
			get
			{
				return this.m_ConnectionTimeout;
			}
			set
			{
				this.m_ConnectionTimeout = value;
			}
		}

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x06005709 RID: 22281 RVA: 0x002A0BD6 File Offset: 0x0029EDD6
		// (set) Token: 0x0600570A RID: 22282 RVA: 0x002A0BDE File Offset: 0x0029EDDE
		public int CommandTimeout
		{
			get
			{
				return this.m_CommandTimeout;
			}
			set
			{
				this.m_CommandTimeout = value;
			}
		}

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x0600570B RID: 22283 RVA: 0x002A0BE7 File Offset: 0x0029EDE7
		// (set) Token: 0x0600570C RID: 22284 RVA: 0x002A0BEF File Offset: 0x0029EDEF
		internal bool SqlTraceEnabled
		{
			get
			{
				return this.m_bSqlTraceEnabled;
			}
			set
			{
				this.m_bSqlTraceEnabled = value;
			}
		}

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x0600570D RID: 22285 RVA: 0x002A0BF8 File Offset: 0x0029EDF8
		// (set) Token: 0x0600570E RID: 22286 RVA: 0x002A0C00 File Offset: 0x0029EE00
		public int MaximumPoolSize
		{
			get
			{
				return this.m_maxPoolSize;
			}
			set
			{
				this.m_maxPoolSize = value;
			}
		}

		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x0600570F RID: 22287 RVA: 0x002A0C09 File Offset: 0x0029EE09
		// (set) Token: 0x06005710 RID: 22288 RVA: 0x002A0C11 File Offset: 0x0029EE11
		public int MinimumPoolSize
		{
			get
			{
				return this.m_minPoolSize;
			}
			set
			{
				this.m_minPoolSize = value;
			}
		}

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x06005711 RID: 22289 RVA: 0x002A0C1A File Offset: 0x0029EE1A
		// (set) Token: 0x06005712 RID: 22290 RVA: 0x002A0C22 File Offset: 0x0029EE22
		internal bool UsePooling
		{
			get
			{
				return this.m_usePooling;
			}
			set
			{
				this.m_usePooling = value;
			}
		}

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x06005713 RID: 22291 RVA: 0x002A0C2B File Offset: 0x0029EE2B
		// (set) Token: 0x06005714 RID: 22292 RVA: 0x002A0C33 File Offset: 0x0029EE33
		public int PacketSize
		{
			get
			{
				return this.m_packetSize;
			}
			set
			{
				if (value > 32768 || value < 512)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_packetSize = value;
			}
		}

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x06005715 RID: 22293 RVA: 0x002A0C52 File Offset: 0x0029EE52
		// (set) Token: 0x06005716 RID: 22294 RVA: 0x002A0C5F File Offset: 0x0029EE5F
		public TimeSpan QueryLoggingThreshold
		{
			get
			{
				return TimeSpan.FromMilliseconds(this.m_QueryLoggingThreshold);
			}
			set
			{
				this.m_QueryLoggingThreshold = value.TotalMilliseconds;
			}
		}

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x06005717 RID: 22295 RVA: 0x002A0C6E File Offset: 0x0029EE6E
		// (set) Token: 0x06005718 RID: 22296 RVA: 0x002A0C76 File Offset: 0x0029EE76
		public bool AllowDatabaseWithHigherSchemaVersion
		{
			get
			{
				return this.m_AllowDatabaseWithHigherSchemaVersion;
			}
			set
			{
				this.m_AllowDatabaseWithHigherSchemaVersion = value;
			}
		}

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x06005719 RID: 22297 RVA: 0x002A0C7F File Offset: 0x0029EE7F
		internal override bool IsMonitorable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x002A0C82 File Offset: 0x0029EE82
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x0600571B RID: 22299 RVA: 0x002A0C85 File Offset: 0x0029EE85
		internal static SPDatabaseService Local
		{
			get
			{
				return SPFarm.LocalOrThrow.Services.GetValue<SPDatabaseService>();
			}
		}

		// Token: 0x0600571C RID: 22300 RVA: 0x002A0C96 File Offset: 0x0029EE96
		public SPDatabaseService()
		{
		}

		// Token: 0x0600571D RID: 22301 RVA: 0x002A0CD0 File Offset: 0x0029EED0
		public SPDatabaseService(string name, SPFarm farm)
			: base(name, farm)
		{
			base.ProcessIdentity.IsCredentialUpdateEnabled = false;
			base.ProcessIdentity.IsCredentialDeploymentEnabled = false;
		}

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x0600571E RID: 22302 RVA: 0x002A0D2E File Offset: 0x0029EF2E
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("DatabaseServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x0600571F RID: 22303 RVA: 0x002A0D40 File Offset: 0x0029EF40
		public override string Description
		{
			get
			{
				return SPResource.GetString("DatabaseServiceDescription", new object[0]);
			}
		}

		// Token: 0x06005720 RID: 22304 RVA: 0x002A0D52 File Offset: 0x0029EF52
		public override void Update()
		{
			this.UpdateRegistryDsn();
			base.Update();
			SqlQueryData.MonitorableDuration = this.m_QueryLoggingThreshold;
		}

		// Token: 0x06005721 RID: 22305 RVA: 0x002A0D6B File Offset: 0x0029EF6B
		protected override void OnPreCreate()
		{
		}

		// Token: 0x06005722 RID: 22306 RVA: 0x002A0D6D File Offset: 0x0029EF6D
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.UpdateRegistryDsn();
			SqlQueryData.MonitorableDuration = this.m_QueryLoggingThreshold;
		}

		// Token: 0x06005723 RID: 22307 RVA: 0x002A0D88 File Offset: 0x0029EF88
		private void UpdateRegistryDsn()
		{
			try
			{
				string registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
				if (!string.IsNullOrEmpty(registryConnectionString))
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(registryConnectionString);
					if (sqlConnectionStringBuilder.ConnectTimeout != this.ConnectionTimeout)
					{
						sqlConnectionStringBuilder.ConnectTimeout = this.ConnectionTimeout;
						SPConfigurationDatabase.RegistryConnectionString = sqlConnectionStringBuilder.ToString();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04003503 RID: 13571
		[Persisted]
		private int m_ConnectionTimeout = 60;

		// Token: 0x04003504 RID: 13572
		[Persisted]
		private int m_CommandTimeout;

		// Token: 0x04003505 RID: 13573
		[Persisted]
		private int m_maxPoolSize = 100;

		// Token: 0x04003506 RID: 13574
		[Persisted]
		private int m_minPoolSize;

		// Token: 0x04003507 RID: 13575
		[Persisted]
		private bool m_usePooling = true;

		// Token: 0x04003508 RID: 13576
		[Persisted]
		private int m_packetSize = 8000;

		// Token: 0x04003509 RID: 13577
		[Persisted]
		private bool m_bSqlTraceEnabled;

		// Token: 0x0400350A RID: 13578
		[Persisted]
		private bool m_AllowDatabaseWithHigherSchemaVersion;

		// Token: 0x0400350B RID: 13579
		[Persisted]
		private double m_QueryLoggingThreshold = 5000.0;
	}
}
