using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x0200197C RID: 6524
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPSchemaVersion
	{
		// Token: 0x170051F9 RID: 20985
		// (get) Token: 0x06010807 RID: 67591 RVA: 0x00657778 File Offset: 0x00655978
		// (set) Token: 0x06010808 RID: 67592 RVA: 0x00657780 File Offset: 0x00655980
		[XmlAttribute]
		public string Version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x170051FA RID: 20986
		// (get) Token: 0x06010809 RID: 67593 RVA: 0x00657789 File Offset: 0x00655989
		// (set) Token: 0x0601080A RID: 67594 RVA: 0x00657791 File Offset: 0x00655991
		[XmlAttribute]
		public string Build
		{
			get
			{
				return this.buildField;
			}
			set
			{
				this.buildField = value;
			}
		}

		// Token: 0x170051FB RID: 20987
		// (get) Token: 0x0601080B RID: 67595 RVA: 0x0065779A File Offset: 0x0065599A
		// (set) Token: 0x0601080C RID: 67596 RVA: 0x006577A2 File Offset: 0x006559A2
		[XmlAttribute]
		public string DatabaseVersion
		{
			get
			{
				return this.databaseVersionField;
			}
			set
			{
				this.databaseVersionField = value;
			}
		}

		// Token: 0x170051FC RID: 20988
		// (get) Token: 0x0601080D RID: 67597 RVA: 0x006577AB File Offset: 0x006559AB
		// (set) Token: 0x0601080E RID: 67598 RVA: 0x006577B3 File Offset: 0x006559B3
		[XmlAttribute]
		public string SiteVersion
		{
			get
			{
				return this.siteVersionField;
			}
			set
			{
				this.siteVersionField = value;
			}
		}

		// Token: 0x170051FD RID: 20989
		// (get) Token: 0x0601080F RID: 67599 RVA: 0x006577BC File Offset: 0x006559BC
		// (set) Token: 0x06010810 RID: 67600 RVA: 0x006577C4 File Offset: 0x006559C4
		[XmlAttribute]
		public int ObjectsProcessed
		{
			get
			{
				return this.objectsProcessedField;
			}
			set
			{
				this.objectsProcessedField = value;
			}
		}

		// Token: 0x170051FE RID: 20990
		// (get) Token: 0x06010811 RID: 67601 RVA: 0x006577CD File Offset: 0x006559CD
		// (set) Token: 0x06010812 RID: 67602 RVA: 0x006577D5 File Offset: 0x006559D5
		[XmlIgnore]
		public bool ObjectsProcessedSpecified
		{
			get
			{
				return this.objectsProcessedFieldSpecified;
			}
			set
			{
				this.objectsProcessedFieldSpecified = value;
			}
		}

		// Token: 0x0400A8C3 RID: 43203
		private string versionField;

		// Token: 0x0400A8C4 RID: 43204
		private string buildField;

		// Token: 0x0400A8C5 RID: 43205
		private string databaseVersionField;

		// Token: 0x0400A8C6 RID: 43206
		private string siteVersionField;

		// Token: 0x0400A8C7 RID: 43207
		private int objectsProcessedField;

		// Token: 0x0400A8C8 RID: 43208
		private bool objectsProcessedFieldSpecified;
	}
}
