using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A68 RID: 6760
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ADException : ApplicationException
	{
		// Token: 0x06010F16 RID: 69398 RVA: 0x00691286 File Offset: 0x0068F486
		public ADException(string msg)
			: this(msg, null)
		{
		}

		// Token: 0x06010F17 RID: 69399 RVA: 0x00691290 File Offset: 0x0068F490
		public ADException(string msg, Exception ex)
			: base(msg, ex)
		{
			base.Source = Assembly.GetAssembly(base.GetType()).GetName().Name;
		}

		// Token: 0x06010F18 RID: 69400 RVA: 0x006912B5 File Offset: 0x0068F4B5
		public ADException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context)
		{
		}
	}
}
