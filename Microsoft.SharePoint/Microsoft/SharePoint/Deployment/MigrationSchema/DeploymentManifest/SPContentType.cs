using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001928 RID: 6440
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPContentType
	{
		// Token: 0x17004F56 RID: 20310
		// (get) Token: 0x06010283 RID: 66179 RVA: 0x00654878 File Offset: 0x00652A78
		// (set) Token: 0x06010284 RID: 66180 RVA: 0x00654880 File Offset: 0x00652A80
		[XmlAnyElement]
		public XmlElement[] Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17004F57 RID: 20311
		// (get) Token: 0x06010285 RID: 66181 RVA: 0x00654889 File Offset: 0x00652A89
		// (set) Token: 0x06010286 RID: 66182 RVA: 0x00654891 File Offset: 0x00652A91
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

		// Token: 0x17004F58 RID: 20312
		// (get) Token: 0x06010287 RID: 66183 RVA: 0x0065489A File Offset: 0x00652A9A
		// (set) Token: 0x06010288 RID: 66184 RVA: 0x006548A2 File Offset: 0x00652AA2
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

		// Token: 0x17004F59 RID: 20313
		// (get) Token: 0x06010289 RID: 66185 RVA: 0x006548AB File Offset: 0x00652AAB
		// (set) Token: 0x0601028A RID: 66186 RVA: 0x006548B3 File Offset: 0x00652AB3
		[XmlAttribute]
		public string Scope
		{
			get
			{
				return this.scopeField;
			}
			set
			{
				this.scopeField = value;
			}
		}

		// Token: 0x17004F5A RID: 20314
		// (get) Token: 0x0601028B RID: 66187 RVA: 0x006548BC File Offset: 0x00652ABC
		// (set) Token: 0x0601028C RID: 66188 RVA: 0x006548C4 File Offset: 0x00652AC4
		[XmlAttribute]
		public short NextChildByte
		{
			get
			{
				return this.nextChildByteField;
			}
			set
			{
				this.nextChildByteField = value;
			}
		}

		// Token: 0x17004F5B RID: 20315
		// (get) Token: 0x0601028D RID: 66189 RVA: 0x006548CD File Offset: 0x00652ACD
		// (set) Token: 0x0601028E RID: 66190 RVA: 0x006548D5 File Offset: 0x00652AD5
		[XmlIgnore]
		public bool NextChildByteSpecified
		{
			get
			{
				return this.nextChildByteFieldSpecified;
			}
			set
			{
				this.nextChildByteFieldSpecified = value;
			}
		}

		// Token: 0x17004F5C RID: 20316
		// (get) Token: 0x0601028F RID: 66191 RVA: 0x006548DE File Offset: 0x00652ADE
		// (set) Token: 0x06010290 RID: 66192 RVA: 0x006548E6 File Offset: 0x00652AE6
		[XmlAttribute]
		public string ParentWebId
		{
			get
			{
				return this.parentWebIdField;
			}
			set
			{
				this.parentWebIdField = value;
			}
		}

		// Token: 0x17004F5D RID: 20317
		// (get) Token: 0x06010291 RID: 66193 RVA: 0x006548EF File Offset: 0x00652AEF
		// (set) Token: 0x06010292 RID: 66194 RVA: 0x006548F7 File Offset: 0x00652AF7
		[XmlAttribute]
		public string ListId
		{
			get
			{
				return this.listIdField;
			}
			set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17004F5E RID: 20318
		// (get) Token: 0x06010293 RID: 66195 RVA: 0x00654900 File Offset: 0x00652B00
		// (set) Token: 0x06010294 RID: 66196 RVA: 0x00654908 File Offset: 0x00652B08
		[XmlAttribute]
		public string Description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x17004F5F RID: 20319
		// (get) Token: 0x06010295 RID: 66197 RVA: 0x00654911 File Offset: 0x00652B11
		// (set) Token: 0x06010296 RID: 66198 RVA: 0x00654919 File Offset: 0x00652B19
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

		// Token: 0x17004F60 RID: 20320
		// (get) Token: 0x06010297 RID: 66199 RVA: 0x00654922 File Offset: 0x00652B22
		// (set) Token: 0x06010298 RID: 66200 RVA: 0x0065492A File Offset: 0x00652B2A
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

		// Token: 0x17004F61 RID: 20321
		// (get) Token: 0x06010299 RID: 66201 RVA: 0x00654933 File Offset: 0x00652B33
		// (set) Token: 0x0601029A RID: 66202 RVA: 0x0065493B File Offset: 0x00652B3B
		[XmlAttribute]
		public TRUEFALSE ReadOnly
		{
			get
			{
				return this.readOnlyField;
			}
			set
			{
				this.readOnlyField = value;
			}
		}

		// Token: 0x17004F62 RID: 20322
		// (get) Token: 0x0601029B RID: 66203 RVA: 0x00654944 File Offset: 0x00652B44
		// (set) Token: 0x0601029C RID: 66204 RVA: 0x0065494C File Offset: 0x00652B4C
		[XmlIgnore]
		public bool ReadOnlySpecified
		{
			get
			{
				return this.readOnlyFieldSpecified;
			}
			set
			{
				this.readOnlyFieldSpecified = value;
			}
		}

		// Token: 0x17004F63 RID: 20323
		// (get) Token: 0x0601029D RID: 66205 RVA: 0x00654955 File Offset: 0x00652B55
		// (set) Token: 0x0601029E RID: 66206 RVA: 0x0065495D File Offset: 0x00652B5D
		[XmlAttribute]
		public string Group
		{
			get
			{
				return this.groupField;
			}
			set
			{
				this.groupField = value;
			}
		}

		// Token: 0x17004F64 RID: 20324
		// (get) Token: 0x0601029F RID: 66207 RVA: 0x00654966 File Offset: 0x00652B66
		// (set) Token: 0x060102A0 RID: 66208 RVA: 0x0065496E File Offset: 0x00652B6E
		[XmlAttribute]
		public bool PushDownChanges
		{
			get
			{
				return this.pushDownChangesField;
			}
			set
			{
				this.pushDownChangesField = value;
			}
		}

		// Token: 0x17004F65 RID: 20325
		// (get) Token: 0x060102A1 RID: 66209 RVA: 0x00654977 File Offset: 0x00652B77
		// (set) Token: 0x060102A2 RID: 66210 RVA: 0x0065497F File Offset: 0x00652B7F
		[XmlIgnore]
		public bool PushDownChangesSpecified
		{
			get
			{
				return this.pushDownChangesFieldSpecified;
			}
			set
			{
				this.pushDownChangesFieldSpecified = value;
			}
		}

		// Token: 0x17004F66 RID: 20326
		// (get) Token: 0x060102A3 RID: 66211 RVA: 0x00654988 File Offset: 0x00652B88
		// (set) Token: 0x060102A4 RID: 66212 RVA: 0x00654990 File Offset: 0x00652B90
		[XmlAttribute]
		public string RequireClientRenderingOnNew
		{
			get
			{
				return this.requireClientRenderingOnNewField;
			}
			set
			{
				this.requireClientRenderingOnNewField = value;
			}
		}

		// Token: 0x17004F67 RID: 20327
		// (get) Token: 0x060102A5 RID: 66213 RVA: 0x00654999 File Offset: 0x00652B99
		// (set) Token: 0x060102A6 RID: 66214 RVA: 0x006549A1 File Offset: 0x00652BA1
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

		// Token: 0x0400A52D RID: 42285
		private XmlElement[] anyField;

		// Token: 0x0400A52E RID: 42286
		private string idField;

		// Token: 0x0400A52F RID: 42287
		private string nameField;

		// Token: 0x0400A530 RID: 42288
		private string scopeField;

		// Token: 0x0400A531 RID: 42289
		private short nextChildByteField;

		// Token: 0x0400A532 RID: 42290
		private bool nextChildByteFieldSpecified;

		// Token: 0x0400A533 RID: 42291
		private string parentWebIdField;

		// Token: 0x0400A534 RID: 42292
		private string listIdField;

		// Token: 0x0400A535 RID: 42293
		private string descriptionField;

		// Token: 0x0400A536 RID: 42294
		private TRUEFALSE hiddenField;

		// Token: 0x0400A537 RID: 42295
		private bool hiddenFieldSpecified;

		// Token: 0x0400A538 RID: 42296
		private TRUEFALSE readOnlyField;

		// Token: 0x0400A539 RID: 42297
		private bool readOnlyFieldSpecified;

		// Token: 0x0400A53A RID: 42298
		private string groupField;

		// Token: 0x0400A53B RID: 42299
		private bool pushDownChangesField;

		// Token: 0x0400A53C RID: 42300
		private bool pushDownChangesFieldSpecified;

		// Token: 0x0400A53D RID: 42301
		private string requireClientRenderingOnNewField;

		// Token: 0x0400A53E RID: 42302
		private XmlAttribute[] anyAttrField;
	}
}
