using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000893 RID: 2195
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPDuplicateObjectException : ArgumentException
	{
		// Token: 0x060059C1 RID: 22977 RVA: 0x002B2364 File Offset: 0x002B0564
		internal SPDuplicateObjectException(SPPersistedObject obj)
			: this(SPResource.GetString("AdminObjectExists", new object[]
			{
				obj.GetType().ToString(),
				obj.Name,
				obj.Parent.GetType(),
				obj.Parent.Name,
				obj.Id
			}))
		{
		}

		// Token: 0x060059C2 RID: 22978 RVA: 0x002B23CA File Offset: 0x002B05CA
		public SPDuplicateObjectException()
		{
		}

		// Token: 0x060059C3 RID: 22979 RVA: 0x002B23D2 File Offset: 0x002B05D2
		public SPDuplicateObjectException(string error)
			: base(error)
		{
		}

		// Token: 0x060059C4 RID: 22980 RVA: 0x002B23DB File Offset: 0x002B05DB
		public SPDuplicateObjectException(string error, Exception e)
			: base(error, e)
		{
		}
	}
}
