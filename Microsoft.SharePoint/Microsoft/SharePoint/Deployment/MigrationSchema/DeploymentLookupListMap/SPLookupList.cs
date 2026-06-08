using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentLookupListMap
{
	// Token: 0x02001912 RID: 6418
	[XmlType(Namespace = "urn:deployment-lookuplistmap-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPLookupList
	{
		// Token: 0x17004E9B RID: 20123
		// (get) Token: 0x060100FA RID: 65786 RVA: 0x00653B75 File Offset: 0x00651D75
		// (set) Token: 0x060100FB RID: 65787 RVA: 0x00653B7D File Offset: 0x00651D7D
		[XmlArrayItem("LookupItem", typeof(SPLookupItem), IsNullable = false)]
		public SPLookupItem[] LookupItems
		{
			get
			{
				return this.lookupItemsField;
			}
			set
			{
				this.lookupItemsField = value;
			}
		}

		// Token: 0x17004E9C RID: 20124
		// (get) Token: 0x060100FC RID: 65788 RVA: 0x00653B86 File Offset: 0x00651D86
		// (set) Token: 0x060100FD RID: 65789 RVA: 0x00653B8E File Offset: 0x00651D8E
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

		// Token: 0x17004E9D RID: 20125
		// (get) Token: 0x060100FE RID: 65790 RVA: 0x00653B97 File Offset: 0x00651D97
		// (set) Token: 0x060100FF RID: 65791 RVA: 0x00653B9F File Offset: 0x00651D9F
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

		// Token: 0x17004E9E RID: 20126
		// (get) Token: 0x06010100 RID: 65792 RVA: 0x00653BA8 File Offset: 0x00651DA8
		// (set) Token: 0x06010101 RID: 65793 RVA: 0x00653BB0 File Offset: 0x00651DB0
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

		// Token: 0x17004E9F RID: 20127
		// (get) Token: 0x06010102 RID: 65794 RVA: 0x00653BB9 File Offset: 0x00651DB9
		// (set) Token: 0x06010103 RID: 65795 RVA: 0x00653BC1 File Offset: 0x00651DC1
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

		// Token: 0x0400A440 RID: 42048
		private SPLookupItem[] lookupItemsField;

		// Token: 0x0400A441 RID: 42049
		private string idField;

		// Token: 0x0400A442 RID: 42050
		private string urlField;

		// Token: 0x0400A443 RID: 42051
		private bool includedField;

		// Token: 0x0400A444 RID: 42052
		private bool includedFieldSpecified;
	}
}
