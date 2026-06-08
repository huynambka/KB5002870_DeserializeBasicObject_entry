using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x0200197B RID: 6523
	[XmlRoot("SystemData", Namespace = "urn:deployment-systemdata-schema", IsNullable = false)]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[Serializable]
	public class SPSystemData
	{
		// Token: 0x170051F5 RID: 20981
		// (get) Token: 0x060107FE RID: 67582 RVA: 0x0065772C File Offset: 0x0065592C
		// (set) Token: 0x060107FF RID: 67583 RVA: 0x00657734 File Offset: 0x00655934
		public SPSchemaVersion SchemaVersion
		{
			get
			{
				return this.schemaVersionField;
			}
			set
			{
				this.schemaVersionField = value;
			}
		}

		// Token: 0x170051F6 RID: 20982
		// (get) Token: 0x06010800 RID: 67584 RVA: 0x0065773D File Offset: 0x0065593D
		// (set) Token: 0x06010801 RID: 67585 RVA: 0x00657745 File Offset: 0x00655945
		[XmlArrayItem("ManifestFile", IsNullable = false)]
		public SPManifestFile[] ManifestFiles
		{
			get
			{
				return this.manifestFilesField;
			}
			set
			{
				this.manifestFilesField = value;
			}
		}

		// Token: 0x170051F7 RID: 20983
		// (get) Token: 0x06010802 RID: 67586 RVA: 0x0065774E File Offset: 0x0065594E
		// (set) Token: 0x06010803 RID: 67587 RVA: 0x00657756 File Offset: 0x00655956
		[XmlArrayItem("SystemObject", IsNullable = false)]
		public SPSystemObject[] SystemObjects
		{
			get
			{
				return this.systemObjectsField;
			}
			set
			{
				this.systemObjectsField = value;
			}
		}

		// Token: 0x170051F8 RID: 20984
		// (get) Token: 0x06010804 RID: 67588 RVA: 0x0065775F File Offset: 0x0065595F
		// (set) Token: 0x06010805 RID: 67589 RVA: 0x00657767 File Offset: 0x00655967
		[XmlArrayItem("List", IsNullable = false)]
		public SPList[] RootWebOnlyLists
		{
			get
			{
				return this.rootWebOnlyListsField;
			}
			set
			{
				this.rootWebOnlyListsField = value;
			}
		}

		// Token: 0x0400A8BF RID: 43199
		private SPSchemaVersion schemaVersionField;

		// Token: 0x0400A8C0 RID: 43200
		private SPManifestFile[] manifestFilesField;

		// Token: 0x0400A8C1 RID: 43201
		private SPSystemObject[] systemObjectsField;

		// Token: 0x0400A8C2 RID: 43202
		private SPList[] rootWebOnlyListsField;
	}
}
