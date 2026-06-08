using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A70 RID: 2672
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("4011FE03-0881-4211-8709-4BABC8A50EA2")]
	internal class SPWebDMSRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x170020A1 RID: 8353
		// (get) Token: 0x0600718F RID: 29071 RVA: 0x003497F4 File Offset: 0x003479F4
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleWebDMSRefresh", new object[0]);
			}
		}

		// Token: 0x170020A2 RID: 8354
		// (get) Token: 0x06007190 RID: 29072 RVA: 0x00349806 File Offset: 0x00347A06
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWebDMSRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06007191 RID: 29073 RVA: 0x00349818 File Offset: 0x00347A18
		public SPWebDMSRefreshJobDefinition()
		{
		}

		// Token: 0x06007192 RID: 29074 RVA: 0x00349820 File Offset: 0x00347A20
		public SPWebDMSRefreshJobDefinition(SPWebApplication webapp)
			: base("job-webdms-refresh", webapp, null, SPJobLockType.Job)
		{
		}

		// Token: 0x06007193 RID: 29075 RVA: 0x00349830 File Offset: 0x00347A30
		public override void Execute(Guid targetInstanceId)
		{
			using (SecurityContext.RevertToSelf())
			{
				foreach (object obj in base.WebApplication.Sites)
				{
					SPSite spsite = (SPSite)obj;
					try
					{
						spsite.RefreshEmailEnabledObjects();
					}
					finally
					{
						spsite.Dispose();
					}
				}
			}
		}

		// Token: 0x040041E5 RID: 16869
		internal const string DefaultName = "job-webdms-refresh";
	}
}
