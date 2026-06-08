using System;
using System.Net;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider
{
	// Token: 0x02001D64 RID: 7524
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ProvisionedDatabaseContext
	{
		// Token: 0x060129B2 RID: 76210 RVA: 0x00722E69 File Offset: 0x00721069
		public ProvisionedDatabaseContext(DatabaseContext databaseContext)
			: this(databaseContext, null)
		{
		}

		// Token: 0x060129B3 RID: 76211 RVA: 0x00722E73 File Offset: 0x00721073
		public ProvisionedDatabaseContext(DatabaseContext databaseContext, NetworkCredential dboCredential)
			: this(databaseContext, dboCredential, null, null)
		{
		}

		// Token: 0x060129B4 RID: 76212 RVA: 0x00722E80 File Offset: 0x00721080
		public ProvisionedDatabaseContext(DatabaseContext databaseContext, NetworkCredential dboCredential, NetworkCredential loginCredential, string accessAccount)
		{
			if (databaseContext == null)
			{
				throw new ArgumentNullException("databaseContext");
			}
			this.DatabaseContext = databaseContext;
			this.DboCredential = dboCredential;
			this.AccessAccount = accessAccount;
			this.LoginCredential = loginCredential;
			if (dboCredential != null)
			{
				this.Password = dboCredential.Password;
			}
			if (loginCredential != null)
			{
				this.LoginPassword = loginCredential.Password;
			}
		}

		// Token: 0x17005A3D RID: 23101
		// (get) Token: 0x060129B5 RID: 76213 RVA: 0x00722EDC File Offset: 0x007210DC
		// (set) Token: 0x060129B6 RID: 76214 RVA: 0x00722EE4 File Offset: 0x007210E4
		public DatabaseContext DatabaseContext { get; set; }

		// Token: 0x17005A3E RID: 23102
		// (get) Token: 0x060129B7 RID: 76215 RVA: 0x00722EED File Offset: 0x007210ED
		// (set) Token: 0x060129B8 RID: 76216 RVA: 0x00722EF5 File Offset: 0x007210F5
		public NetworkCredential DboCredential { get; set; }

		// Token: 0x17005A3F RID: 23103
		// (get) Token: 0x060129B9 RID: 76217 RVA: 0x00722EFE File Offset: 0x007210FE
		// (set) Token: 0x060129BA RID: 76218 RVA: 0x00722F06 File Offset: 0x00721106
		public NetworkCredential LoginCredential { get; set; }

		// Token: 0x17005A40 RID: 23104
		// (get) Token: 0x060129BB RID: 76219 RVA: 0x00722F0F File Offset: 0x0072110F
		// (set) Token: 0x060129BC RID: 76220 RVA: 0x00722F17 File Offset: 0x00721117
		public string AccessAccount { get; set; }

		// Token: 0x17005A41 RID: 23105
		// (get) Token: 0x060129BD RID: 76221 RVA: 0x00722F20 File Offset: 0x00721120
		// (set) Token: 0x060129BE RID: 76222 RVA: 0x00722F28 File Offset: 0x00721128
		public string Password { get; set; }

		// Token: 0x17005A42 RID: 23106
		// (get) Token: 0x060129BF RID: 76223 RVA: 0x00722F31 File Offset: 0x00721131
		// (set) Token: 0x060129C0 RID: 76224 RVA: 0x00722F39 File Offset: 0x00721139
		public string LoginPassword { get; set; }

		// Token: 0x060129C1 RID: 76225 RVA: 0x00722F42 File Offset: 0x00721142
		private ProvisionedDatabaseContext()
		{
		}
	}
}
