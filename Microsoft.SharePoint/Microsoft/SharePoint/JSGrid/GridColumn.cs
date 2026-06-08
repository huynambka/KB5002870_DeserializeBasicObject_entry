using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2D RID: 7213
	[DebuggerDisplay("ColumnKey = {ColumnKey}, Name = {Name}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class GridColumn : BaseGridColumn
	{
		// Token: 0x1700572C RID: 22316
		// (get) Token: 0x06011DE9 RID: 73193 RVA: 0x006E5714 File Offset: 0x006E3914
		// (set) Token: 0x06011DEA RID: 73194 RVA: 0x006E571C File Offset: 0x006E391C
		public string FieldKey
		{
			get
			{
				return base.ColumnKey;
			}
			set
			{
				base.ColumnKey = value;
			}
		}

		// Token: 0x1700572D RID: 22317
		// (get) Token: 0x06011DEB RID: 73195 RVA: 0x006E5725 File Offset: 0x006E3925
		// (set) Token: 0x06011DEC RID: 73196 RVA: 0x006E572D File Offset: 0x006E392D
		public bool IsVisible { get; set; }

		// Token: 0x1700572E RID: 22318
		// (get) Token: 0x06011DED RID: 73197 RVA: 0x006E5736 File Offset: 0x006E3936
		// (set) Token: 0x06011DEE RID: 73198 RVA: 0x006E573E File Offset: 0x006E393E
		public bool IsHidable { get; set; }

		// Token: 0x1700572F RID: 22319
		// (get) Token: 0x06011DEF RID: 73199 RVA: 0x006E5747 File Offset: 0x006E3947
		// (set) Token: 0x06011DF0 RID: 73200 RVA: 0x006E574F File Offset: 0x006E394F
		public bool IsResizable { get; set; }

		// Token: 0x17005730 RID: 22320
		// (get) Token: 0x06011DF1 RID: 73201 RVA: 0x006E5758 File Offset: 0x006E3958
		// (set) Token: 0x06011DF2 RID: 73202 RVA: 0x006E5760 File Offset: 0x006E3960
		public bool IsSortable { get; set; }

		// Token: 0x17005731 RID: 22321
		// (get) Token: 0x06011DF3 RID: 73203 RVA: 0x006E5769 File Offset: 0x006E3969
		// (set) Token: 0x06011DF4 RID: 73204 RVA: 0x006E5771 File Offset: 0x006E3971
		public bool IsAutoFilterable { get; set; }

		// Token: 0x17005732 RID: 22322
		// (get) Token: 0x06011DF5 RID: 73205 RVA: 0x006E577C File Offset: 0x006E397C
		// (set) Token: 0x06011DF6 RID: 73206 RVA: 0x006E579A File Offset: 0x006E399A
		public override IEnumerable<string> FieldKeys
		{
			get
			{
				return new string[] { this.FieldKey };
			}
			set
			{
				if (value == null)
				{
					this.FieldKey = null;
					return;
				}
				if (value.Skip<string>(1).Any<string>())
				{
					throw new ArgumentException("Grid Columns can only have one field key");
				}
				this.FieldKey = value.First<string>();
			}
		}

		// Token: 0x06011DF7 RID: 73207 RVA: 0x006E57CC File Offset: 0x006E39CC
		public GridColumn()
		{
			this.IsVisible = (this.IsHidable = (this.IsResizable = (this.IsSortable = (this.IsAutoFilterable = true))));
		}
	}
}
