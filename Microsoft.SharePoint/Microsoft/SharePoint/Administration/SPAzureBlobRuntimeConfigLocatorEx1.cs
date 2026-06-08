using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200075D RID: 1885
	[Guid("965D7B51-B026-48A2-8297-B3B4531FC87B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPAzureBlobRuntimeConfigLocatorEx1 : SPAzureBlobRuntimeConfigLocatorBase
	{
		// Token: 0x0600495F RID: 18783 RVA: 0x0023F55B File Offset: 0x0023D75B
		public SPAzureBlobRuntimeConfigLocatorEx1()
			: base(SPAzureBlobRuntimeConfigLocatorEx1.GetPersistedObjectName(), SPFarm.Local)
		{
		}

		// Token: 0x06004960 RID: 18784 RVA: 0x0023F56D File Offset: 0x0023D76D
		protected override bool UpdateConfigNow()
		{
			return true;
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x0023F570 File Offset: 0x0023D770
		protected override string GetLocatorRegValueName()
		{
			return "AzureBlobRuntimeConfigLocatorEx";
		}

		// Token: 0x06004962 RID: 18786 RVA: 0x0023F577 File Offset: 0x0023D777
		internal static string GetPersistedObjectName()
		{
			return "AzureBlobRuntimeConfigLocatorEx1";
		}

		// Token: 0x04002DC5 RID: 11717
		[Persisted]
		public bool UpdateContentPoolsWithDelay;
	}
}
