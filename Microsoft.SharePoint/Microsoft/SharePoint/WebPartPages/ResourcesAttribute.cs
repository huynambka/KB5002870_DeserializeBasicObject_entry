using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB6 RID: 11958
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ResourcesAttribute : Attribute
	{
		// Token: 0x0601CEB3 RID: 118451 RVA: 0x009E32DB File Offset: 0x009E14DB
		public ResourcesAttribute(string propName, string category, string description)
		{
			this.name = propName;
			this.cat = category;
			this.desc = description;
		}

		// Token: 0x0601CEB4 RID: 118452 RVA: 0x009E32F8 File Offset: 0x009E14F8
		public ResourcesAttribute()
			: this("", "", "")
		{
		}

		// Token: 0x170095B3 RID: 38323
		// (get) Token: 0x0601CEB5 RID: 118453 RVA: 0x009E330F File Offset: 0x009E150F
		// (set) Token: 0x0601CEB6 RID: 118454 RVA: 0x009E3317 File Offset: 0x009E1517
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170095B4 RID: 38324
		// (get) Token: 0x0601CEB7 RID: 118455 RVA: 0x009E3320 File Offset: 0x009E1520
		// (set) Token: 0x0601CEB8 RID: 118456 RVA: 0x009E3328 File Offset: 0x009E1528
		public string Category
		{
			get
			{
				return this.cat;
			}
			set
			{
				this.cat = value;
			}
		}

		// Token: 0x170095B5 RID: 38325
		// (get) Token: 0x0601CEB9 RID: 118457 RVA: 0x009E3331 File Offset: 0x009E1531
		// (set) Token: 0x0601CEBA RID: 118458 RVA: 0x009E3339 File Offset: 0x009E1539
		public string Description
		{
			get
			{
				return this.desc;
			}
			set
			{
				this.desc = value;
			}
		}

		// Token: 0x04018134 RID: 98612
		public const string Undefined = "";

		// Token: 0x04018135 RID: 98613
		private string name;

		// Token: 0x04018136 RID: 98614
		private string cat;

		// Token: 0x04018137 RID: 98615
		private string desc;
	}
}
