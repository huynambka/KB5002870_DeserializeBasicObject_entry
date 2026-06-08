using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191F RID: 6431
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPFieldLink
	{
		// Token: 0x17004F01 RID: 20225
		// (get) Token: 0x060101D3 RID: 66003 RVA: 0x006542A3 File Offset: 0x006524A3
		// (set) Token: 0x060101D4 RID: 66004 RVA: 0x006542AB File Offset: 0x006524AB
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17004F02 RID: 20226
		// (get) Token: 0x060101D5 RID: 66005 RVA: 0x006542B4 File Offset: 0x006524B4
		// (set) Token: 0x060101D6 RID: 66006 RVA: 0x006542BC File Offset: 0x006524BC
		[XmlAttribute]
		public string ID
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17004F03 RID: 20227
		// (get) Token: 0x060101D7 RID: 66007 RVA: 0x006542C5 File Offset: 0x006524C5
		// (set) Token: 0x060101D8 RID: 66008 RVA: 0x006542CD File Offset: 0x006524CD
		[XmlAttribute]
		public string Customization
		{
			get
			{
				return this.customizationField;
			}
			set
			{
				this.customizationField = value;
			}
		}

		// Token: 0x17004F04 RID: 20228
		// (get) Token: 0x060101D9 RID: 66009 RVA: 0x006542D6 File Offset: 0x006524D6
		// (set) Token: 0x060101DA RID: 66010 RVA: 0x006542DE File Offset: 0x006524DE
		[XmlAttribute]
		public string Default
		{
			get
			{
				return this.defaultField;
			}
			set
			{
				this.defaultField = value;
			}
		}

		// Token: 0x17004F05 RID: 20229
		// (get) Token: 0x060101DB RID: 66011 RVA: 0x006542E7 File Offset: 0x006524E7
		// (set) Token: 0x060101DC RID: 66012 RVA: 0x006542EF File Offset: 0x006524EF
		[XmlAttribute]
		public string ColName
		{
			get
			{
				return this.colNameField;
			}
			set
			{
				this.colNameField = value;
			}
		}

		// Token: 0x17004F06 RID: 20230
		// (get) Token: 0x060101DD RID: 66013 RVA: 0x006542F8 File Offset: 0x006524F8
		// (set) Token: 0x060101DE RID: 66014 RVA: 0x00654300 File Offset: 0x00652500
		[XmlAttribute]
		public string ColName2
		{
			get
			{
				return this.colName2Field;
			}
			set
			{
				this.colName2Field = value;
			}
		}

		// Token: 0x17004F07 RID: 20231
		// (get) Token: 0x060101DF RID: 66015 RVA: 0x00654309 File Offset: 0x00652509
		// (set) Token: 0x060101E0 RID: 66016 RVA: 0x00654311 File Offset: 0x00652511
		[XmlAttribute]
		public int RowOrdinal
		{
			get
			{
				return this.rowOrdinalField;
			}
			set
			{
				this.rowOrdinalField = value;
			}
		}

		// Token: 0x17004F08 RID: 20232
		// (get) Token: 0x060101E1 RID: 66017 RVA: 0x0065431A File Offset: 0x0065251A
		// (set) Token: 0x060101E2 RID: 66018 RVA: 0x00654322 File Offset: 0x00652522
		[XmlIgnore]
		public bool RowOrdinalSpecified
		{
			get
			{
				return this.rowOrdinalFieldSpecified;
			}
			set
			{
				this.rowOrdinalFieldSpecified = value;
			}
		}

		// Token: 0x17004F09 RID: 20233
		// (get) Token: 0x060101E3 RID: 66019 RVA: 0x0065432B File Offset: 0x0065252B
		// (set) Token: 0x060101E4 RID: 66020 RVA: 0x00654333 File Offset: 0x00652533
		[XmlAttribute]
		public int RowOrdinal2
		{
			get
			{
				return this.rowOrdinal2Field;
			}
			set
			{
				this.rowOrdinal2Field = value;
			}
		}

		// Token: 0x17004F0A RID: 20234
		// (get) Token: 0x060101E5 RID: 66021 RVA: 0x0065433C File Offset: 0x0065253C
		// (set) Token: 0x060101E6 RID: 66022 RVA: 0x00654344 File Offset: 0x00652544
		[XmlIgnore]
		public bool RowOrdinal2Specified
		{
			get
			{
				return this.rowOrdinal2FieldSpecified;
			}
			set
			{
				this.rowOrdinal2FieldSpecified = value;
			}
		}

		// Token: 0x17004F0B RID: 20235
		// (get) Token: 0x060101E7 RID: 66023 RVA: 0x0065434D File Offset: 0x0065254D
		// (set) Token: 0x060101E8 RID: 66024 RVA: 0x00654355 File Offset: 0x00652555
		[XmlAttribute]
		public TRUEFALSE Hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17004F0C RID: 20236
		// (get) Token: 0x060101E9 RID: 66025 RVA: 0x0065435E File Offset: 0x0065255E
		// (set) Token: 0x060101EA RID: 66026 RVA: 0x00654366 File Offset: 0x00652566
		[XmlIgnore]
		public bool HiddenSpecified
		{
			get
			{
				return this.hiddenFieldSpecified;
			}
			set
			{
				this.hiddenFieldSpecified = value;
			}
		}

		// Token: 0x17004F0D RID: 20237
		// (get) Token: 0x060101EB RID: 66027 RVA: 0x0065436F File Offset: 0x0065256F
		// (set) Token: 0x060101EC RID: 66028 RVA: 0x00654377 File Offset: 0x00652577
		[XmlAttribute]
		public TRUEFALSE Required
		{
			get
			{
				return this.requiredField;
			}
			set
			{
				this.requiredField = value;
			}
		}

		// Token: 0x17004F0E RID: 20238
		// (get) Token: 0x060101ED RID: 66029 RVA: 0x00654380 File Offset: 0x00652580
		// (set) Token: 0x060101EE RID: 66030 RVA: 0x00654388 File Offset: 0x00652588
		[XmlIgnore]
		public bool RequiredSpecified
		{
			get
			{
				return this.requiredFieldSpecified;
			}
			set
			{
				this.requiredFieldSpecified = value;
			}
		}

		// Token: 0x17004F0F RID: 20239
		// (get) Token: 0x060101EF RID: 66031 RVA: 0x00654391 File Offset: 0x00652591
		// (set) Token: 0x060101F0 RID: 66032 RVA: 0x00654399 File Offset: 0x00652599
		[XmlAttribute]
		public string Explicit
		{
			get
			{
				return this.explicitField;
			}
			set
			{
				this.explicitField = value;
			}
		}

		// Token: 0x17004F10 RID: 20240
		// (get) Token: 0x060101F1 RID: 66033 RVA: 0x006543A2 File Offset: 0x006525A2
		// (set) Token: 0x060101F2 RID: 66034 RVA: 0x006543AA File Offset: 0x006525AA
		[XmlAttribute]
		public string ShowInNewForm
		{
			get
			{
				return this.showInNewFormField;
			}
			set
			{
				this.showInNewFormField = value;
			}
		}

		// Token: 0x17004F11 RID: 20241
		// (get) Token: 0x060101F3 RID: 66035 RVA: 0x006543B3 File Offset: 0x006525B3
		// (set) Token: 0x060101F4 RID: 66036 RVA: 0x006543BB File Offset: 0x006525BB
		[XmlAttribute]
		public string ShowInEditForm
		{
			get
			{
				return this.showInEditFormField;
			}
			set
			{
				this.showInEditFormField = value;
			}
		}

		// Token: 0x17004F12 RID: 20242
		// (get) Token: 0x060101F5 RID: 66037 RVA: 0x006543C4 File Offset: 0x006525C4
		// (set) Token: 0x060101F6 RID: 66038 RVA: 0x006543CC File Offset: 0x006525CC
		[XmlAttribute]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17004F13 RID: 20243
		// (get) Token: 0x060101F7 RID: 66039 RVA: 0x006543D5 File Offset: 0x006525D5
		// (set) Token: 0x060101F8 RID: 66040 RVA: 0x006543DD File Offset: 0x006525DD
		[XmlAttribute]
		public string Node
		{
			get
			{
				return this.nodeField;
			}
			set
			{
				this.nodeField = value;
			}
		}

		// Token: 0x17004F14 RID: 20244
		// (get) Token: 0x060101F9 RID: 66041 RVA: 0x006543E6 File Offset: 0x006525E6
		// (set) Token: 0x060101FA RID: 66042 RVA: 0x006543EE File Offset: 0x006525EE
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x0400A4A6 RID: 42150
		private string nameField;

		// Token: 0x0400A4A7 RID: 42151
		private string idField;

		// Token: 0x0400A4A8 RID: 42152
		private string customizationField;

		// Token: 0x0400A4A9 RID: 42153
		private string defaultField;

		// Token: 0x0400A4AA RID: 42154
		private string colNameField;

		// Token: 0x0400A4AB RID: 42155
		private string colName2Field;

		// Token: 0x0400A4AC RID: 42156
		private int rowOrdinalField;

		// Token: 0x0400A4AD RID: 42157
		private bool rowOrdinalFieldSpecified;

		// Token: 0x0400A4AE RID: 42158
		private int rowOrdinal2Field;

		// Token: 0x0400A4AF RID: 42159
		private bool rowOrdinal2FieldSpecified;

		// Token: 0x0400A4B0 RID: 42160
		private TRUEFALSE hiddenField;

		// Token: 0x0400A4B1 RID: 42161
		private bool hiddenFieldSpecified;

		// Token: 0x0400A4B2 RID: 42162
		private TRUEFALSE requiredField;

		// Token: 0x0400A4B3 RID: 42163
		private bool requiredFieldSpecified;

		// Token: 0x0400A4B4 RID: 42164
		private string explicitField;

		// Token: 0x0400A4B5 RID: 42165
		private string showInNewFormField;

		// Token: 0x0400A4B6 RID: 42166
		private string showInEditFormField;

		// Token: 0x0400A4B7 RID: 42167
		private string displayNameField;

		// Token: 0x0400A4B8 RID: 42168
		private string nodeField;

		// Token: 0x0400A4B9 RID: 42169
		private XmlAttribute[] anyAttrField;
	}
}
