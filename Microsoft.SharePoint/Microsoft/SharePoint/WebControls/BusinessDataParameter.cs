using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002402 RID: 9218
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class BusinessDataParameter : Parameter
	{
		// Token: 0x06016A40 RID: 92736 RVA: 0x008A6A23 File Offset: 0x008A4C23
		public BusinessDataParameter()
		{
			base.ConvertEmptyStringToNull = false;
			this.op = FilterOperator.Equals;
		}

		// Token: 0x17006C7E RID: 27774
		// (get) Token: 0x06016A41 RID: 92737 RVA: 0x008A6A39 File Offset: 0x008A4C39
		// (set) Token: 0x06016A42 RID: 92738 RVA: 0x008A6A41 File Offset: 0x008A4C41
		public FilterOperator Operator
		{
			get
			{
				return this.op;
			}
			set
			{
				this.op = value;
			}
		}

		// Token: 0x0400E7EA RID: 59370
		private FilterOperator op;
	}
}
