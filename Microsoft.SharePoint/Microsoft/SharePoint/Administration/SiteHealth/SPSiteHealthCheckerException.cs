using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200308D RID: 12429
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPSiteHealthCheckerException : Exception
	{
		// Token: 0x0601E155 RID: 123221 RVA: 0x00A66A34 File Offset: 0x00A64C34
		public SPSiteHealthCheckerException(string s)
			: base(s)
		{
		}

		// Token: 0x0601E156 RID: 123222 RVA: 0x00A66A3D File Offset: 0x00A64C3D
		public SPSiteHealthCheckerException(string s, Exception e)
			: base(s, e)
		{
		}

		// Token: 0x0601E157 RID: 123223 RVA: 0x00A66A47 File Offset: 0x00A64C47
		protected SPSiteHealthCheckerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
