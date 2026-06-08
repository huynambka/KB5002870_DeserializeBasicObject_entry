using System;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C24 RID: 7204
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class Hyperlink : IComparable, IJsonSerializable
	{
		// Token: 0x1700570C RID: 22284
		// (get) Token: 0x06011D98 RID: 73112 RVA: 0x006E4FD5 File Offset: 0x006E31D5
		// (set) Token: 0x06011D99 RID: 73113 RVA: 0x006E4FDD File Offset: 0x006E31DD
		public string Display { get; set; }

		// Token: 0x1700570D RID: 22285
		// (get) Token: 0x06011D9A RID: 73114 RVA: 0x006E4FE6 File Offset: 0x006E31E6
		// (set) Token: 0x06011D9B RID: 73115 RVA: 0x006E4FEE File Offset: 0x006E31EE
		public string Address { get; set; }

		// Token: 0x06011D9C RID: 73116 RVA: 0x006E4FF8 File Offset: 0x006E31F8
		public int CompareTo(object obj)
		{
			Hyperlink hyperlink = obj as Hyperlink;
			return StringComparer.CurrentCultureIgnoreCase.Compare(this.Display, (hyperlink != null) ? hyperlink.Display : null);
		}

		// Token: 0x06011D9D RID: 73117 RVA: 0x006E5028 File Offset: 0x006E3228
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
