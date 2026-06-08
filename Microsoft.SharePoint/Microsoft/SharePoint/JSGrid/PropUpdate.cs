using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C20 RID: 7200
	[DebuggerDisplay("FieldKey = {FieldKey}, RecordKey = {RecordKey}, Prop = {NewProp}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PropUpdate : Update
	{
		// Token: 0x17005702 RID: 22274
		// (get) Token: 0x06011D84 RID: 73092 RVA: 0x006E4F1C File Offset: 0x006E311C
		public override Update.UpdateType Type
		{
			get
			{
				return Update.UpdateType.Prop;
			}
		}

		// Token: 0x17005703 RID: 22275
		// (get) Token: 0x06011D85 RID: 73093 RVA: 0x006E4F1F File Offset: 0x006E311F
		// (set) Token: 0x06011D86 RID: 73094 RVA: 0x006E4F27 File Offset: 0x006E3127
		public string FieldKey { get; set; }

		// Token: 0x17005704 RID: 22276
		// (get) Token: 0x06011D87 RID: 73095 RVA: 0x006E4F30 File Offset: 0x006E3130
		// (set) Token: 0x06011D88 RID: 73096 RVA: 0x006E4F38 File Offset: 0x006E3138
		public Prop NewProp { get; set; }

		// Token: 0x06011D89 RID: 73097 RVA: 0x006E4F41 File Offset: 0x006E3141
		public PropUpdate(object recordKey, string fieldKey, Prop newProp)
			: base(recordKey)
		{
			this.FieldKey = fieldKey;
			this.NewProp = newProp;
		}
	}
}
