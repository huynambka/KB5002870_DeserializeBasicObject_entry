using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001389 RID: 5001
	[DataContract(Name = "RemoteListEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteListEventProperties
	{
		// Token: 0x17003CAC RID: 15532
		// (get) Token: 0x0600C88A RID: 51338 RVA: 0x0050623B File Offset: 0x0050443B
		// (set) Token: 0x0600C88B RID: 51339 RVA: 0x00506243 File Offset: 0x00504443
		[DataMember]
		public string WebUrl
		{
			get
			{
				return this.webUrlField;
			}
			internal set
			{
				this.webUrlField = value;
			}
		}

		// Token: 0x17003CAD RID: 15533
		// (get) Token: 0x0600C88C RID: 51340 RVA: 0x0050624C File Offset: 0x0050444C
		// (set) Token: 0x0600C88D RID: 51341 RVA: 0x00506254 File Offset: 0x00504454
		[DataMember]
		public Guid ListId
		{
			get
			{
				return this.listIdField;
			}
			internal set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17003CAE RID: 15534
		// (get) Token: 0x0600C88E RID: 51342 RVA: 0x0050625D File Offset: 0x0050445D
		// (set) Token: 0x0600C88F RID: 51343 RVA: 0x00506265 File Offset: 0x00504465
		[DataMember]
		public string ListTitle
		{
			get
			{
				return this.listTitleField;
			}
			internal set
			{
				this.listTitleField = value;
			}
		}

		// Token: 0x17003CAF RID: 15535
		// (get) Token: 0x0600C890 RID: 51344 RVA: 0x0050626E File Offset: 0x0050446E
		// (set) Token: 0x0600C891 RID: 51345 RVA: 0x00506276 File Offset: 0x00504476
		[DataMember]
		public string FieldName
		{
			get
			{
				return this.fieldNameField;
			}
			internal set
			{
				this.fieldNameField = value;
			}
		}

		// Token: 0x17003CB0 RID: 15536
		// (get) Token: 0x0600C892 RID: 51346 RVA: 0x0050627F File Offset: 0x0050447F
		// (set) Token: 0x0600C893 RID: 51347 RVA: 0x00506287 File Offset: 0x00504487
		[DataMember]
		public string FieldXml
		{
			get
			{
				return this.fieldXmlField;
			}
			internal set
			{
				this.fieldXmlField = value;
			}
		}

		// Token: 0x17003CB1 RID: 15537
		// (get) Token: 0x0600C894 RID: 51348 RVA: 0x00506290 File Offset: 0x00504490
		// (set) Token: 0x0600C895 RID: 51349 RVA: 0x00506298 File Offset: 0x00504498
		[DataMember]
		public int TemplateId
		{
			get
			{
				return this.templateIdField;
			}
			internal set
			{
				this.templateIdField = value;
			}
		}

		// Token: 0x17003CB2 RID: 15538
		// (get) Token: 0x0600C896 RID: 51350 RVA: 0x005062A1 File Offset: 0x005044A1
		// (set) Token: 0x0600C897 RID: 51351 RVA: 0x005062A9 File Offset: 0x005044A9
		[DataMember]
		public Guid FeatureId
		{
			get
			{
				return this.featureIdField;
			}
			internal set
			{
				this.featureIdField = value;
			}
		}

		// Token: 0x04008164 RID: 33124
		private string webUrlField;

		// Token: 0x04008165 RID: 33125
		private Guid listIdField;

		// Token: 0x04008166 RID: 33126
		private string listTitleField;

		// Token: 0x04008167 RID: 33127
		private string fieldNameField;

		// Token: 0x04008168 RID: 33128
		private string fieldXmlField;

		// Token: 0x04008169 RID: 33129
		private int templateIdField;

		// Token: 0x0400816A RID: 33130
		private Guid featureIdField;
	}
}
