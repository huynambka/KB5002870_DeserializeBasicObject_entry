using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x02001909 RID: 6409
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPExportObject
	{
		// Token: 0x17004E90 RID: 20112
		// (get) Token: 0x060100E2 RID: 65762 RVA: 0x00653AAA File Offset: 0x00651CAA
		// (set) Token: 0x060100E3 RID: 65763 RVA: 0x00653AB2 File Offset: 0x00651CB2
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

		// Token: 0x17004E91 RID: 20113
		// (get) Token: 0x060100E4 RID: 65764 RVA: 0x00653ABB File Offset: 0x00651CBB
		// (set) Token: 0x060100E5 RID: 65765 RVA: 0x00653AC3 File Offset: 0x00651CC3
		[XmlAttribute]
		public SPDeploymentObjectType Type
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

		// Token: 0x17004E92 RID: 20114
		// (get) Token: 0x060100E6 RID: 65766 RVA: 0x00653ACC File Offset: 0x00651CCC
		// (set) Token: 0x060100E7 RID: 65767 RVA: 0x00653AD4 File Offset: 0x00651CD4
		[XmlIgnore]
		public bool TypeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17004E93 RID: 20115
		// (get) Token: 0x060100E8 RID: 65768 RVA: 0x00653ADD File Offset: 0x00651CDD
		// (set) Token: 0x060100E9 RID: 65769 RVA: 0x00653AE5 File Offset: 0x00651CE5
		[XmlAttribute]
		public string ParentId
		{
			get
			{
				return this.parentIdField;
			}
			set
			{
				this.parentIdField = value;
			}
		}

		// Token: 0x17004E94 RID: 20116
		// (get) Token: 0x060100EA RID: 65770 RVA: 0x00653AEE File Offset: 0x00651CEE
		// (set) Token: 0x060100EB RID: 65771 RVA: 0x00653AF6 File Offset: 0x00651CF6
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

		// Token: 0x17004E95 RID: 20117
		// (get) Token: 0x060100EC RID: 65772 RVA: 0x00653AFF File Offset: 0x00651CFF
		// (set) Token: 0x060100ED RID: 65773 RVA: 0x00653B07 File Offset: 0x00651D07
		[XmlAttribute]
		public bool ExcludeChildren
		{
			get
			{
				return this.excludeChildrenField;
			}
			set
			{
				this.excludeChildrenField = value;
			}
		}

		// Token: 0x17004E96 RID: 20118
		// (get) Token: 0x060100EE RID: 65774 RVA: 0x00653B10 File Offset: 0x00651D10
		// (set) Token: 0x060100EF RID: 65775 RVA: 0x00653B18 File Offset: 0x00651D18
		[XmlIgnore]
		public bool ExcludeChildrenSpecified
		{
			get
			{
				return this.excludeChildrenFieldSpecified;
			}
			set
			{
				this.excludeChildrenFieldSpecified = value;
			}
		}

		// Token: 0x17004E97 RID: 20119
		// (get) Token: 0x060100F0 RID: 65776 RVA: 0x00653B21 File Offset: 0x00651D21
		// (set) Token: 0x060100F1 RID: 65777 RVA: 0x00653B29 File Offset: 0x00651D29
		[XmlAttribute]
		public SPIncludeDescendants IncludeDescendants
		{
			get
			{
				return this.includeDescendantsField;
			}
			set
			{
				this.includeDescendantsField = value;
			}
		}

		// Token: 0x17004E98 RID: 20120
		// (get) Token: 0x060100F2 RID: 65778 RVA: 0x00653B32 File Offset: 0x00651D32
		// (set) Token: 0x060100F3 RID: 65779 RVA: 0x00653B3A File Offset: 0x00651D3A
		[XmlIgnore]
		public bool IncludeDescendantsSpecified
		{
			get
			{
				return this.includeDescendantsFieldSpecified;
			}
			set
			{
				this.includeDescendantsFieldSpecified = value;
			}
		}

		// Token: 0x17004E99 RID: 20121
		// (get) Token: 0x060100F4 RID: 65780 RVA: 0x00653B43 File Offset: 0x00651D43
		// (set) Token: 0x060100F5 RID: 65781 RVA: 0x00653B4B File Offset: 0x00651D4B
		[XmlAttribute]
		public string ExportChangeToken
		{
			get
			{
				return this.exportChangeTokenField;
			}
			set
			{
				this.exportChangeTokenField = value;
			}
		}

		// Token: 0x0400A416 RID: 42006
		private string idField;

		// Token: 0x0400A417 RID: 42007
		private SPDeploymentObjectType typeField;

		// Token: 0x0400A418 RID: 42008
		private bool typeFieldSpecified;

		// Token: 0x0400A419 RID: 42009
		private string parentIdField;

		// Token: 0x0400A41A RID: 42010
		private string urlField;

		// Token: 0x0400A41B RID: 42011
		private bool excludeChildrenField;

		// Token: 0x0400A41C RID: 42012
		private bool excludeChildrenFieldSpecified;

		// Token: 0x0400A41D RID: 42013
		private SPIncludeDescendants includeDescendantsField;

		// Token: 0x0400A41E RID: 42014
		private bool includeDescendantsFieldSpecified;

		// Token: 0x0400A41F RID: 42015
		private string exportChangeTokenField;
	}
}
