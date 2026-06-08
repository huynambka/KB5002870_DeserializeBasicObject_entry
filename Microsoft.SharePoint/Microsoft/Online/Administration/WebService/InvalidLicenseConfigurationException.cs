using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055B RID: 1371
	[DebuggerStepThrough]
	[DataContract(Name = "InvalidLicenseConfigurationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class InvalidLicenseConfigurationException : InvalidParameterException
	{
		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003355 RID: 13141 RVA: 0x001F75E1 File Offset: 0x001F57E1
		// (set) Token: 0x06003356 RID: 13142 RVA: 0x001F75E9 File Offset: 0x001F57E9
		[DataMember]
		public LicenseErrorDetail[] LicenseErrors
		{
			get
			{
				return this.LicenseErrorsField;
			}
			set
			{
				this.LicenseErrorsField = value;
			}
		}

		// Token: 0x040022F5 RID: 8949
		private LicenseErrorDetail[] LicenseErrorsField;
	}
}
