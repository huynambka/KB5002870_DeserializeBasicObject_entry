using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088C RID: 2188
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDatabaseException : Exception
	{
		// Token: 0x060059B3 RID: 22963 RVA: 0x002B21B8 File Offset: 0x002B03B8
		public SPDatabaseException(string message)
			: base(message)
		{
		}

		// Token: 0x060059B4 RID: 22964 RVA: 0x002B21C1 File Offset: 0x002B03C1
		public SPDatabaseException()
		{
		}

		// Token: 0x060059B5 RID: 22965 RVA: 0x002B21C9 File Offset: 0x002B03C9
		public SPDatabaseException(string error, Exception e)
			: base(error, e)
		{
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x002B21D3 File Offset: 0x002B03D3
		internal SPDatabaseException(string message, int hr)
			: base(message)
		{
			base.HResult = hr;
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x060059B7 RID: 22967 RVA: 0x002B21E3 File Offset: 0x002B03E3
		internal int ErrorCode
		{
			get
			{
				return base.HResult;
			}
		}
	}
}
