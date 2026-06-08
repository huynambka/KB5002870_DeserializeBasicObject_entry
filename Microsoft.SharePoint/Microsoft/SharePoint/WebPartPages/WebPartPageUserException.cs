using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02000FAF RID: 4015
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class WebPartPageUserException : ApplicationException
	{
		// Token: 0x0600A349 RID: 41801 RVA: 0x0041F46C File Offset: 0x0041D66C
		public WebPartPageUserException()
		{
		}

		// Token: 0x0600A34A RID: 41802 RVA: 0x0041F474 File Offset: 0x0041D674
		public WebPartPageUserException(string s)
			: base(s)
		{
		}

		// Token: 0x0600A34B RID: 41803 RVA: 0x0041F47D File Offset: 0x0041D67D
		public WebPartPageUserException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0600A34C RID: 41804 RVA: 0x0041F487 File Offset: 0x0041D687
		public WebPartPageUserException(string s, Exception inner)
			: base(s, inner)
		{
		}
	}
}
