using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC5 RID: 2757
	[Guid("FAAB7B01-10C6-4437-8D9C-9E44F993A6FD")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPChangeLogJobDefinition : SPNativeDatabaseJobDefinition
	{
		// Token: 0x060074A3 RID: 29859 RVA: 0x0035A4EB File Offset: 0x003586EB
		public SPChangeLogJobDefinition()
		{
		}

		// Token: 0x060074A4 RID: 29860 RVA: 0x0035A4F3 File Offset: 0x003586F3
		public SPChangeLogJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021CA RID: 8650
		// (get) Token: 0x060074A5 RID: 29861 RVA: 0x0035A4FD File Offset: 0x003586FD
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleChangeLog", new object[0]);
			}
		}

		// Token: 0x170021CB RID: 8651
		// (get) Token: 0x060074A6 RID: 29862 RVA: 0x0035A50F File Offset: 0x0035870F
		internal override SPJobTypeNative JobType
		{
			get
			{
				return SPJobTypeNative.ChangeLog;
			}
		}

		// Token: 0x170021CC RID: 8652
		// (get) Token: 0x060074A7 RID: 29863 RVA: 0x0035A512 File Offset: 0x00358712
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170021CD RID: 8653
		// (get) Token: 0x060074A8 RID: 29864 RVA: 0x0035A515 File Offset: 0x00358715
		public override string Description
		{
			get
			{
				return SPResource.GetString("ChangeLogJobDescription", new object[0]);
			}
		}

		// Token: 0x0400435C RID: 17244
		internal const string DefaultName = "job-change-log-expiration";
	}
}
