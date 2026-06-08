using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2B RID: 7211
	[DebuggerDisplay("FieldKey = {FieldKey}, PropType = {PropertyTypeId}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class GridField : IJsonSerializable
	{
		// Token: 0x06011DBF RID: 73151 RVA: 0x006E5465 File Offset: 0x006E3665
		public GridField()
		{
			this.EditMode = EditMode.Defer;
			this.TextDirection = TextDirection.Default;
			this._effectiveComparer = new ValueComparer(GridSerializer.DefaultCompare);
		}

		// Token: 0x1700571A RID: 22298
		// (get) Token: 0x06011DC0 RID: 73152 RVA: 0x006E548D File Offset: 0x006E368D
		// (set) Token: 0x06011DC1 RID: 73153 RVA: 0x006E5495 File Offset: 0x006E3695
		public string FieldKey { get; set; }

		// Token: 0x1700571B RID: 22299
		// (get) Token: 0x06011DC2 RID: 73154 RVA: 0x006E549E File Offset: 0x006E369E
		// (set) Token: 0x06011DC3 RID: 73155 RVA: 0x006E54A6 File Offset: 0x006E36A6
		public bool SerializeDataValue { get; set; }

		// Token: 0x1700571C RID: 22300
		// (get) Token: 0x06011DC4 RID: 73156 RVA: 0x006E54AF File Offset: 0x006E36AF
		// (set) Token: 0x06011DC5 RID: 73157 RVA: 0x006E54B7 File Offset: 0x006E36B7
		public bool SerializeLocalizedValue { get; set; }

		// Token: 0x1700571D RID: 22301
		// (get) Token: 0x06011DC6 RID: 73158 RVA: 0x006E54C0 File Offset: 0x006E36C0
		// (set) Token: 0x06011DC7 RID: 73159 RVA: 0x006E54C8 File Offset: 0x006E36C8
		public ValueLocalizer Localizer { get; set; }

		// Token: 0x1700571E RID: 22302
		// (get) Token: 0x06011DC8 RID: 73160 RVA: 0x006E54D1 File Offset: 0x006E36D1
		// (set) Token: 0x06011DC9 RID: 73161 RVA: 0x006E54D9 File Offset: 0x006E36D9
		public string PropertyTypeId { get; set; }

		// Token: 0x1700571F RID: 22303
		// (get) Token: 0x06011DCA RID: 73162 RVA: 0x006E54E2 File Offset: 0x006E36E2
		// (set) Token: 0x06011DCB RID: 73163 RVA: 0x006E54EA File Offset: 0x006E36EA
		public object DefaultCellStyleId { get; set; }

		// Token: 0x17005720 RID: 22304
		// (get) Token: 0x06011DCC RID: 73164 RVA: 0x006E54F3 File Offset: 0x006E36F3
		// (set) Token: 0x06011DCD RID: 73165 RVA: 0x006E54FB File Offset: 0x006E36FB
		public EditMode EditMode { get; set; }

		// Token: 0x17005721 RID: 22305
		// (get) Token: 0x06011DCE RID: 73166 RVA: 0x006E5504 File Offset: 0x006E3704
		// (set) Token: 0x06011DCF RID: 73167 RVA: 0x006E550C File Offset: 0x006E370C
		public bool MultiValue { get; set; }

		// Token: 0x17005722 RID: 22306
		// (get) Token: 0x06011DD0 RID: 73168 RVA: 0x006E5515 File Offset: 0x006E3715
		// (set) Token: 0x06011DD1 RID: 73169 RVA: 0x006E551D File Offset: 0x006E371D
		public TextDirection TextDirection { get; set; }

		// Token: 0x17005723 RID: 22307
		// (get) Token: 0x06011DD2 RID: 73170 RVA: 0x006E5526 File Offset: 0x006E3726
		// (set) Token: 0x06011DD3 RID: 73171 RVA: 0x006E552E File Offset: 0x006E372E
		public bool DateOnly { get; set; }

		// Token: 0x17005724 RID: 22308
		// (get) Token: 0x06011DD4 RID: 73172 RVA: 0x006E5537 File Offset: 0x006E3737
		// (set) Token: 0x06011DD5 RID: 73173 RVA: 0x006E553F File Offset: 0x006E373F
		public IDictionary<object, object> HierarchyTable { get; set; }

		// Token: 0x17005725 RID: 22309
		// (get) Token: 0x06011DD6 RID: 73174 RVA: 0x006E5548 File Offset: 0x006E3748
		// (set) Token: 0x06011DD7 RID: 73175 RVA: 0x006E5550 File Offset: 0x006E3750
		public ValueComparer CustomComparer
		{
			get
			{
				return this._customComparer;
			}
			set
			{
				this._customComparer = value;
				this._effectiveComparer = value ?? new ValueComparer(GridSerializer.DefaultCompare);
			}
		}

		// Token: 0x06011DD8 RID: 73176 RVA: 0x006E5570 File Offset: 0x006E3770
		public void AssociateWithLookupTypeInfo(LookupTypeInfo lookupTypeInfo)
		{
			if (lookupTypeInfo == null)
			{
				throw new ArgumentNullException("lookupTypeInfo");
			}
			this.PropertyTypeId = lookupTypeInfo.Id;
			this.CustomComparer = new ValueComparer(lookupTypeInfo.ValueComparer);
			this.Localizer = new ValueLocalizer(lookupTypeInfo.ValueLocalizer);
		}

		// Token: 0x06011DD9 RID: 73177 RVA: 0x006E55B0 File Offset: 0x006E37B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int Compare(object left, object right, bool strict)
		{
			return this._effectiveComparer(left, right, strict);
		}

		// Token: 0x06011DDA RID: 73178 RVA: 0x006E55C0 File Offset: 0x006E37C0
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "fieldKey", this.FieldKey },
				{ "hasDataValue", this.SerializeDataValue },
				{
					"hasLocalizedValue",
					this.SerializeLocalizedValue && this.Localizer != null
				},
				{ "textDirection", this.TextDirection },
				{ "propertyTypeId", this.PropertyTypeId },
				{ "defaultCellStyleId", this.DefaultCellStyleId },
				{ "editMode", this.EditMode },
				{ "multiValue", this.MultiValue },
				{ "dateOnly", this.DateOnly }
			};
			return ((s != null) ? s : Serializer.Shared).SerializeToJson(dictionary);
		}

		// Token: 0x0400BB00 RID: 47872
		private ValueComparer _customComparer;

		// Token: 0x0400BB01 RID: 47873
		private ValueComparer _effectiveComparer;
	}
}
