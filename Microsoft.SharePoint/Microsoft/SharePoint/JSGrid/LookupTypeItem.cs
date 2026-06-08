using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C32 RID: 7218
	[DebuggerDisplay("Value = {Value}, LocalString = {LocalString}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class LookupTypeItem : IJsonSerializable, IEquatable<LookupTypeItem>
	{
		// Token: 0x1700573B RID: 22331
		// (get) Token: 0x06011E16 RID: 73238 RVA: 0x006E5A8E File Offset: 0x006E3C8E
		// (set) Token: 0x06011E17 RID: 73239 RVA: 0x006E5A96 File Offset: 0x006E3C96
		public object Value { get; set; }

		// Token: 0x1700573C RID: 22332
		// (get) Token: 0x06011E18 RID: 73240 RVA: 0x006E5A9F File Offset: 0x006E3C9F
		// (set) Token: 0x06011E19 RID: 73241 RVA: 0x006E5AA7 File Offset: 0x006E3CA7
		public string LocalString { get; set; }

		// Token: 0x1700573D RID: 22333
		// (get) Token: 0x06011E1A RID: 73242 RVA: 0x006E5AB0 File Offset: 0x006E3CB0
		// (set) Token: 0x06011E1B RID: 73243 RVA: 0x006E5AB8 File Offset: 0x006E3CB8
		public string ImageUrl { get; set; }

		// Token: 0x1700573E RID: 22334
		// (get) Token: 0x06011E1C RID: 73244 RVA: 0x006E5AC1 File Offset: 0x006E3CC1
		// (set) Token: 0x06011E1D RID: 73245 RVA: 0x006E5AC9 File Offset: 0x006E3CC9
		public string StyleId { get; set; }

		// Token: 0x06011E1E RID: 73246 RVA: 0x006E5AD2 File Offset: 0x006E3CD2
		public LookupTypeItem(object value, string localStr)
		{
			this.Value = value;
			this.LocalString = localStr;
		}

		// Token: 0x06011E1F RID: 73247 RVA: 0x006E5AE8 File Offset: 0x006E3CE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.LocalString;
		}

		// Token: 0x06011E20 RID: 73248 RVA: 0x006E5AF0 File Offset: 0x006E3CF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Equals(LookupTypeItem other)
		{
			return other != null && object.Equals(this.Value, other.Value);
		}

		// Token: 0x06011E21 RID: 73249 RVA: 0x006E5B08 File Offset: 0x006E3D08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06011E22 RID: 73250 RVA: 0x006E5B15 File Offset: 0x006E3D15
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
