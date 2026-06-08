using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001943 RID: 6467
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPModule
	{
		// Token: 0x17005050 RID: 20560
		// (get) Token: 0x0601048B RID: 66699 RVA: 0x006559EF File Offset: 0x00653BEF
		// (set) Token: 0x0601048C RID: 66700 RVA: 0x006559F7 File Offset: 0x00653BF7
		[XmlArrayItem("Property", IsNullable = false)]
		public DictionaryEntry[] Properties
		{
			get
			{
				return this.propertiesField;
			}
			set
			{
				this.propertiesField = value;
			}
		}

		// Token: 0x17005051 RID: 20561
		// (get) Token: 0x0601048D RID: 66701 RVA: 0x00655A00 File Offset: 0x00653C00
		// (set) Token: 0x0601048E RID: 66702 RVA: 0x00655A08 File Offset: 0x00653C08
		[XmlAttribute]
		public bool Enabled
		{
			get
			{
				return this.enabledField;
			}
			set
			{
				this.enabledField = value;
			}
		}

		// Token: 0x17005052 RID: 20562
		// (get) Token: 0x0601048F RID: 66703 RVA: 0x00655A11 File Offset: 0x00653C11
		// (set) Token: 0x06010490 RID: 66704 RVA: 0x00655A19 File Offset: 0x00653C19
		[XmlIgnore]
		public bool EnabledSpecified
		{
			get
			{
				return this.enabledFieldSpecified;
			}
			set
			{
				this.enabledFieldSpecified = value;
			}
		}

		// Token: 0x17005053 RID: 20563
		// (get) Token: 0x06010491 RID: 66705 RVA: 0x00655A22 File Offset: 0x00653C22
		// (set) Token: 0x06010492 RID: 66706 RVA: 0x00655A2A File Offset: 0x00653C2A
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

		// Token: 0x17005054 RID: 20564
		// (get) Token: 0x06010493 RID: 66707 RVA: 0x00655A33 File Offset: 0x00653C33
		// (set) Token: 0x06010494 RID: 66708 RVA: 0x00655A3B File Offset: 0x00653C3B
		[XmlAttribute]
		public string ParentWeb
		{
			get
			{
				return this.parentWebField;
			}
			set
			{
				this.parentWebField = value;
			}
		}

		// Token: 0x17005055 RID: 20565
		// (get) Token: 0x06010495 RID: 66709 RVA: 0x00655A44 File Offset: 0x00653C44
		// (set) Token: 0x06010496 RID: 66710 RVA: 0x00655A4C File Offset: 0x00653C4C
		[XmlAttribute]
		public string Url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x0400A6B9 RID: 42681
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A6BA RID: 42682
		private bool enabledField;

		// Token: 0x0400A6BB RID: 42683
		private bool enabledFieldSpecified;

		// Token: 0x0400A6BC RID: 42684
		private string nameField;

		// Token: 0x0400A6BD RID: 42685
		private string parentWebField;

		// Token: 0x0400A6BE RID: 42686
		private string urlField;
	}
}
