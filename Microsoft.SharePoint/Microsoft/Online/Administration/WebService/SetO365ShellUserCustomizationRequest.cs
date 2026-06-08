using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003BE RID: 958
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetO365ShellUserCustomizationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetO365ShellUserCustomizationRequest : Request
	{
		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x001F46C6 File Offset: 0x001F28C6
		// (set) Token: 0x06002DB3 RID: 11699 RVA: 0x001F46CE File Offset: 0x001F28CE
		[DataMember]
		public string LandingPageIdentifier
		{
			get
			{
				return this.LandingPageIdentifierField;
			}
			set
			{
				this.LandingPageIdentifierField = value;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x001F46D7 File Offset: 0x001F28D7
		// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x001F46DF File Offset: 0x001F28DF
		[DataMember]
		public string ThemeIdentifier
		{
			get
			{
				return this.ThemeIdentifierField;
			}
			set
			{
				this.ThemeIdentifierField = value;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x001F46E8 File Offset: 0x001F28E8
		// (set) Token: 0x06002DB7 RID: 11703 RVA: 0x001F46F0 File Offset: 0x001F28F0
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

		// Token: 0x040020F2 RID: 8434
		private string LandingPageIdentifierField;

		// Token: 0x040020F3 RID: 8435
		private string ThemeIdentifierField;

		// Token: 0x040020F4 RID: 8436
		private string UserPrincipalNameField;
	}
}
