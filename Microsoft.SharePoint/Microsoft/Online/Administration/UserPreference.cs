using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C3 RID: 1475
	[DataContract(Name = "UserPreference", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UserPreference : IExtensibleDataObject
	{
		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x0600360A RID: 13834 RVA: 0x001F8CBA File Offset: 0x001F6EBA
		// (set) Token: 0x0600360B RID: 13835 RVA: 0x001F8CC2 File Offset: 0x001F6EC2
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x0600360C RID: 13836 RVA: 0x001F8CCB File Offset: 0x001F6ECB
		// (set) Token: 0x0600360D RID: 13837 RVA: 0x001F8CD3 File Offset: 0x001F6ED3
		[DataMember]
		public string[] AlternateEmailAddresses
		{
			get
			{
				return this.AlternateEmailAddressesField;
			}
			set
			{
				this.AlternateEmailAddressesField = value;
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x0600360E RID: 13838 RVA: 0x001F8CDC File Offset: 0x001F6EDC
		// (set) Token: 0x0600360F RID: 13839 RVA: 0x001F8CE4 File Offset: 0x001F6EE4
		[DataMember]
		public string[] AlternateMobilePhones
		{
			get
			{
				return this.AlternateMobilePhonesField;
			}
			set
			{
				this.AlternateMobilePhonesField = value;
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x001F8CED File Offset: 0x001F6EED
		// (set) Token: 0x06003611 RID: 13841 RVA: 0x001F8CF5 File Offset: 0x001F6EF5
		[DataMember]
		public string Language
		{
			get
			{
				return this.LanguageField;
			}
			set
			{
				this.LanguageField = value;
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x001F8CFE File Offset: 0x001F6EFE
		// (set) Token: 0x06003613 RID: 13843 RVA: 0x001F8D06 File Offset: 0x001F6F06
		[DataMember]
		public string MobilePhone
		{
			get
			{
				return this.MobilePhoneField;
			}
			set
			{
				this.MobilePhoneField = value;
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x001F8D0F File Offset: 0x001F6F0F
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x001F8D17 File Offset: 0x001F6F17
		[DataMember]
		public StrongAuthenticationMethod[] StrongAuthenticationMethods
		{
			get
			{
				return this.StrongAuthenticationMethodsField;
			}
			set
			{
				this.StrongAuthenticationMethodsField = value;
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x001F8D20 File Offset: 0x001F6F20
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x001F8D28 File Offset: 0x001F6F28
		[DataMember]
		public StrongAuthenticationUserDetails StrongAuthenticationUserDetails
		{
			get
			{
				return this.StrongAuthenticationUserDetailsField;
			}
			set
			{
				this.StrongAuthenticationUserDetailsField = value;
			}
		}

		// Token: 0x04002519 RID: 9497
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400251A RID: 9498
		private string[] AlternateEmailAddressesField;

		// Token: 0x0400251B RID: 9499
		private string[] AlternateMobilePhonesField;

		// Token: 0x0400251C RID: 9500
		private string LanguageField;

		// Token: 0x0400251D RID: 9501
		private string MobilePhoneField;

		// Token: 0x0400251E RID: 9502
		private StrongAuthenticationMethod[] StrongAuthenticationMethodsField;

		// Token: 0x0400251F RID: 9503
		private StrongAuthenticationUserDetails StrongAuthenticationUserDetailsField;
	}
}
