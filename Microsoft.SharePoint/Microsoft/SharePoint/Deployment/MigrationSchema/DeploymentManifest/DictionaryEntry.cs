using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192F RID: 6447
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DictionaryEntry
	{
		// Token: 0x06010322 RID: 66338 RVA: 0x00654DCE File Offset: 0x00652FCE
		public DictionaryEntry()
		{
			this.typeField = SPDictionaryEntryValueType.String;
			this.accessField = SPDictionaryEntryAccess.ReadWrite;
		}

		// Token: 0x17004FA2 RID: 20386
		// (get) Token: 0x06010323 RID: 66339 RVA: 0x00654DE4 File Offset: 0x00652FE4
		// (set) Token: 0x06010324 RID: 66340 RVA: 0x00654DEC File Offset: 0x00652FEC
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

		// Token: 0x17004FA3 RID: 20387
		// (get) Token: 0x06010325 RID: 66341 RVA: 0x00654DF5 File Offset: 0x00652FF5
		// (set) Token: 0x06010326 RID: 66342 RVA: 0x00654DFD File Offset: 0x00652FFD
		[XmlAttribute]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x17004FA4 RID: 20388
		// (get) Token: 0x06010327 RID: 66343 RVA: 0x00654E06 File Offset: 0x00653006
		// (set) Token: 0x06010328 RID: 66344 RVA: 0x00654E0E File Offset: 0x0065300E
		[XmlAttribute]
		public string Value2
		{
			get
			{
				return this.value2Field;
			}
			set
			{
				this.value2Field = value;
			}
		}

		// Token: 0x17004FA5 RID: 20389
		// (get) Token: 0x06010329 RID: 66345 RVA: 0x00654E17 File Offset: 0x00653017
		// (set) Token: 0x0601032A RID: 66346 RVA: 0x00654E1F File Offset: 0x0065301F
		[XmlAttribute]
		public string Id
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

		// Token: 0x17004FA6 RID: 20390
		// (get) Token: 0x0601032B RID: 66347 RVA: 0x00654E28 File Offset: 0x00653028
		// (set) Token: 0x0601032C RID: 66348 RVA: 0x00654E30 File Offset: 0x00653030
		[DefaultValue(SPDictionaryEntryValueType.String)]
		[XmlAttribute]
		public SPDictionaryEntryValueType Type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17004FA7 RID: 20391
		// (get) Token: 0x0601032D RID: 66349 RVA: 0x00654E39 File Offset: 0x00653039
		// (set) Token: 0x0601032E RID: 66350 RVA: 0x00654E41 File Offset: 0x00653041
		[XmlAttribute]
		[DefaultValue(SPDictionaryEntryAccess.ReadWrite)]
		public SPDictionaryEntryAccess Access
		{
			get
			{
				return this.accessField;
			}
			set
			{
				this.accessField = value;
			}
		}

		// Token: 0x17004FA8 RID: 20392
		// (get) Token: 0x0601032F RID: 66351 RVA: 0x00654E4A File Offset: 0x0065304A
		// (set) Token: 0x06010330 RID: 66352 RVA: 0x00654E52 File Offset: 0x00653052
		[XmlAttribute]
		public bool NoFixup
		{
			get
			{
				return this.noFixupField;
			}
			set
			{
				this.noFixupField = value;
			}
		}

		// Token: 0x17004FA9 RID: 20393
		// (get) Token: 0x06010331 RID: 66353 RVA: 0x00654E5B File Offset: 0x0065305B
		// (set) Token: 0x06010332 RID: 66354 RVA: 0x00654E63 File Offset: 0x00653063
		[XmlIgnore]
		public bool NoFixupSpecified
		{
			get
			{
				return this.noFixupFieldSpecified;
			}
			set
			{
				this.noFixupFieldSpecified = value;
			}
		}

		// Token: 0x0400A579 RID: 42361
		private string nameField;

		// Token: 0x0400A57A RID: 42362
		private string valueField;

		// Token: 0x0400A57B RID: 42363
		private string value2Field;

		// Token: 0x0400A57C RID: 42364
		private string idField;

		// Token: 0x0400A57D RID: 42365
		private SPDictionaryEntryValueType typeField;

		// Token: 0x0400A57E RID: 42366
		private SPDictionaryEntryAccess accessField;

		// Token: 0x0400A57F RID: 42367
		private bool noFixupField;

		// Token: 0x0400A580 RID: 42368
		private bool noFixupFieldSpecified;
	}
}
