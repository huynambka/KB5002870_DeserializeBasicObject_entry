using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A2 RID: 5538
	internal class RegisterDirectiveData
	{
		// Token: 0x0600E1E9 RID: 57833 RVA: 0x0058F2C4 File Offset: 0x0058D4C4
		public RegisterDirectiveData(string tagPrefix, RegisterDirectiveSuffix suffix)
		{
			this._tagPrefix = tagPrefix;
			this._registerDirectiveSuffix = suffix;
		}

		// Token: 0x170044F3 RID: 17651
		// (get) Token: 0x0600E1EA RID: 57834 RVA: 0x0058F2DA File Offset: 0x0058D4DA
		public string TagPrefix
		{
			get
			{
				return this._tagPrefix;
			}
		}

		// Token: 0x170044F4 RID: 17652
		// (get) Token: 0x0600E1EB RID: 57835 RVA: 0x0058F2E2 File Offset: 0x0058D4E2
		public RegisterDirectiveSuffix RegisterDirectiveSuffix
		{
			get
			{
				return this._registerDirectiveSuffix;
			}
		}

		// Token: 0x04008E04 RID: 36356
		private string _tagPrefix;

		// Token: 0x04008E05 RID: 36357
		private RegisterDirectiveSuffix _registerDirectiveSuffix;
	}
}
