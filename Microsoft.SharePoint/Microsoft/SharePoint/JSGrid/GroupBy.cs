using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C33 RID: 7219
	[DebuggerDisplay("FieldKey = {FieldKey}, DataValue = {DataValue}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class GroupBy
	{
		// Token: 0x1700573F RID: 22335
		// (get) Token: 0x06011E23 RID: 73251 RVA: 0x006E5B1E File Offset: 0x006E3D1E
		// (set) Token: 0x06011E24 RID: 73252 RVA: 0x006E5B26 File Offset: 0x006E3D26
		public string FieldKey { get; set; }

		// Token: 0x17005740 RID: 22336
		// (get) Token: 0x06011E25 RID: 73253 RVA: 0x006E5B2F File Offset: 0x006E3D2F
		// (set) Token: 0x06011E26 RID: 73254 RVA: 0x006E5B37 File Offset: 0x006E3D37
		public object DataValue { get; set; }

		// Token: 0x06011E27 RID: 73255 RVA: 0x006E5B40 File Offset: 0x006E3D40
		public GroupBy(string fieldKey, object dataValue)
		{
			this.FieldKey = fieldKey;
			this.DataValue = dataValue;
		}
	}
}
