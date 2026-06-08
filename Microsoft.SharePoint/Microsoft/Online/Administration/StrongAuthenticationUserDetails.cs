using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B4 RID: 1460
	[DataContract(Name = "StrongAuthenticationUserDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class StrongAuthenticationUserDetails : IExtensibleDataObject
	{
		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x060035AA RID: 13738 RVA: 0x001F898F File Offset: 0x001F6B8F
		// (set) Token: 0x060035AB RID: 13739 RVA: 0x001F8997 File Offset: 0x001F6B97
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

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x060035AC RID: 13740 RVA: 0x001F89A0 File Offset: 0x001F6BA0
		// (set) Token: 0x060035AD RID: 13741 RVA: 0x001F89A8 File Offset: 0x001F6BA8
		[DataMember]
		public string AlternativePhoneNumber
		{
			get
			{
				return this.AlternativePhoneNumberField;
			}
			set
			{
				this.AlternativePhoneNumberField = value;
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x001F89B1 File Offset: 0x001F6BB1
		// (set) Token: 0x060035AF RID: 13743 RVA: 0x001F89B9 File Offset: 0x001F6BB9
		[DataMember]
		public string Email
		{
			get
			{
				return this.EmailField;
			}
			set
			{
				this.EmailField = value;
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x001F89C2 File Offset: 0x001F6BC2
		// (set) Token: 0x060035B1 RID: 13745 RVA: 0x001F89CA File Offset: 0x001F6BCA
		[DataMember]
		public string OldPin
		{
			get
			{
				return this.OldPinField;
			}
			set
			{
				this.OldPinField = value;
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x001F89D3 File Offset: 0x001F6BD3
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x001F89DB File Offset: 0x001F6BDB
		[DataMember]
		public string PhoneNumber
		{
			get
			{
				return this.PhoneNumberField;
			}
			set
			{
				this.PhoneNumberField = value;
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x001F89E4 File Offset: 0x001F6BE4
		// (set) Token: 0x060035B5 RID: 13749 RVA: 0x001F89EC File Offset: 0x001F6BEC
		[DataMember]
		public string Pin
		{
			get
			{
				return this.PinField;
			}
			set
			{
				this.PinField = value;
			}
		}

		// Token: 0x040024D5 RID: 9429
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024D6 RID: 9430
		private string AlternativePhoneNumberField;

		// Token: 0x040024D7 RID: 9431
		private string EmailField;

		// Token: 0x040024D8 RID: 9432
		private string OldPinField;

		// Token: 0x040024D9 RID: 9433
		private string PhoneNumberField;

		// Token: 0x040024DA RID: 9434
		private string PinField;
	}
}
