using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000425 RID: 1061
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetUserLicensePropertiesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetUserLicensePropertiesRequest : Request
	{
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x001F56F1 File Offset: 0x001F38F1
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x001F56F9 File Offset: 0x001F38F9
		[DataMember]
		public string ServicePlan
		{
			get
			{
				return this.ServicePlanField;
			}
			set
			{
				this.ServicePlanField = value;
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x001F5702 File Offset: 0x001F3902
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x001F570A File Offset: 0x001F390A
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x001F5713 File Offset: 0x001F3913
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x001F571B File Offset: 0x001F391B
		[DataMember]
		public XmlElement XmlSettings
		{
			get
			{
				return this.XmlSettingsField;
			}
			set
			{
				this.XmlSettingsField = value;
			}
		}

		// Token: 0x040021B5 RID: 8629
		private string ServicePlanField;

		// Token: 0x040021B6 RID: 8630
		private string UserPrincipalNameField;

		// Token: 0x040021B7 RID: 8631
		private XmlElement XmlSettingsField;
	}
}
