using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003562 RID: 13666
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class BusinessDataException : Exception
	{
		// Token: 0x0601FCC4 RID: 130244 RVA: 0x00B03828 File Offset: 0x00B01A28
		public BusinessDataException()
		{
		}

		// Token: 0x0601FCC5 RID: 130245 RVA: 0x00B03830 File Offset: 0x00B01A30
		public BusinessDataException(string message)
			: base(message)
		{
		}

		// Token: 0x0601FCC6 RID: 130246 RVA: 0x00B03839 File Offset: 0x00B01A39
		public BusinessDataException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601FCC7 RID: 130247 RVA: 0x00B03843 File Offset: 0x00B01A43
		protected BusinessDataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
