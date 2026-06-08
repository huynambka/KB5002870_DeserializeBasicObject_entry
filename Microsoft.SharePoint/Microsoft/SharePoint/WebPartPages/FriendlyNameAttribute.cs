using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DEE RID: 11758
	[AttributeUsage(AttributeTargets.Property)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FriendlyNameAttribute : Attribute
	{
		// Token: 0x0601C81D RID: 116765 RVA: 0x009BCCB2 File Offset: 0x009BAEB2
		public FriendlyNameAttribute(string name)
		{
			this.propertyName = name;
		}

		// Token: 0x1700941E RID: 37918
		// (get) Token: 0x0601C81E RID: 116766 RVA: 0x009BCCC1 File Offset: 0x009BAEC1
		public string FriendlyName
		{
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04017C48 RID: 97352
		private string propertyName;
	}
}
