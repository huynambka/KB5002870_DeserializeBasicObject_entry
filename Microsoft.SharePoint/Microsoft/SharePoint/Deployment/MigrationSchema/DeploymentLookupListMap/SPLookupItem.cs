using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentLookupListMap
{
	// Token: 0x02001913 RID: 6419
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-lookuplistmap-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPLookupItem
	{
		// Token: 0x17004EA0 RID: 20128
		// (get) Token: 0x06010105 RID: 65797 RVA: 0x00653BD2 File Offset: 0x00651DD2
		// (set) Token: 0x06010106 RID: 65798 RVA: 0x00653BDA File Offset: 0x00651DDA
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

		// Token: 0x17004EA1 RID: 20129
		// (get) Token: 0x06010107 RID: 65799 RVA: 0x00653BE3 File Offset: 0x00651DE3
		// (set) Token: 0x06010108 RID: 65800 RVA: 0x00653BEB File Offset: 0x00651DEB
		[XmlAttribute]
		public string DocId
		{
			get
			{
				return this.docIdField;
			}
			set
			{
				this.docIdField = value;
			}
		}

		// Token: 0x17004EA2 RID: 20130
		// (get) Token: 0x06010109 RID: 65801 RVA: 0x00653BF4 File Offset: 0x00651DF4
		// (set) Token: 0x0601010A RID: 65802 RVA: 0x00653BFC File Offset: 0x00651DFC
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

		// Token: 0x17004EA3 RID: 20131
		// (get) Token: 0x0601010B RID: 65803 RVA: 0x00653C05 File Offset: 0x00651E05
		// (set) Token: 0x0601010C RID: 65804 RVA: 0x00653C0D File Offset: 0x00651E0D
		[XmlAttribute]
		public bool Included
		{
			get
			{
				return this.includedField;
			}
			set
			{
				this.includedField = value;
			}
		}

		// Token: 0x17004EA4 RID: 20132
		// (get) Token: 0x0601010D RID: 65805 RVA: 0x00653C16 File Offset: 0x00651E16
		// (set) Token: 0x0601010E RID: 65806 RVA: 0x00653C1E File Offset: 0x00651E1E
		[XmlIgnore]
		public bool IncludedSpecified
		{
			get
			{
				return this.includedFieldSpecified;
			}
			set
			{
				this.includedFieldSpecified = value;
			}
		}

		// Token: 0x0400A445 RID: 42053
		private string idField;

		// Token: 0x0400A446 RID: 42054
		private string docIdField;

		// Token: 0x0400A447 RID: 42055
		private string urlField;

		// Token: 0x0400A448 RID: 42056
		private bool includedField;

		// Token: 0x0400A449 RID: 42057
		private bool includedFieldSpecified;
	}
}
