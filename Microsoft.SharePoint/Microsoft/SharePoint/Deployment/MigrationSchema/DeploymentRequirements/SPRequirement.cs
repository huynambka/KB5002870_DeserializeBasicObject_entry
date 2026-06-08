using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRequirements
{
	// Token: 0x02001976 RID: 6518
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-requirements-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPRequirement
	{
		// Token: 0x170051E7 RID: 20967
		// (get) Token: 0x060107DF RID: 67551 RVA: 0x00657626 File Offset: 0x00655826
		// (set) Token: 0x060107E0 RID: 67552 RVA: 0x0065762E File Offset: 0x0065582E
		[XmlAttribute]
		public SPRequirementObjectType Type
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

		// Token: 0x170051E8 RID: 20968
		// (get) Token: 0x060107E1 RID: 67553 RVA: 0x00657637 File Offset: 0x00655837
		// (set) Token: 0x060107E2 RID: 67554 RVA: 0x0065763F File Offset: 0x0065583F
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

		// Token: 0x170051E9 RID: 20969
		// (get) Token: 0x060107E3 RID: 67555 RVA: 0x00657648 File Offset: 0x00655848
		// (set) Token: 0x060107E4 RID: 67556 RVA: 0x00657650 File Offset: 0x00655850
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

		// Token: 0x170051EA RID: 20970
		// (get) Token: 0x060107E5 RID: 67557 RVA: 0x00657659 File Offset: 0x00655859
		// (set) Token: 0x060107E6 RID: 67558 RVA: 0x00657661 File Offset: 0x00655861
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

		// Token: 0x170051EB RID: 20971
		// (get) Token: 0x060107E7 RID: 67559 RVA: 0x0065766A File Offset: 0x0065586A
		// (set) Token: 0x060107E8 RID: 67560 RVA: 0x00657672 File Offset: 0x00655872
		[XmlAttribute]
		public string Data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x0400A8A5 RID: 43173
		private SPRequirementObjectType typeField;

		// Token: 0x0400A8A6 RID: 43174
		private bool typeFieldSpecified;

		// Token: 0x0400A8A7 RID: 43175
		private string idField;

		// Token: 0x0400A8A8 RID: 43176
		private string nameField;

		// Token: 0x0400A8A9 RID: 43177
		private string dataField;
	}
}
