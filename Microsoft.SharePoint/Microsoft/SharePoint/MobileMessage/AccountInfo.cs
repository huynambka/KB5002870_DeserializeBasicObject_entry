using System;
using System.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001576 RID: 5494
	internal class AccountInfo : IEquatable<AccountInfo>
	{
		// Token: 0x170044B4 RID: 17588
		// (get) Token: 0x0600E0B6 RID: 57526 RVA: 0x0058B574 File Offset: 0x00589774
		// (set) Token: 0x0600E0B7 RID: 57527 RVA: 0x0058B57C File Offset: 0x0058977C
		public string ServiceUrl
		{
			get
			{
				return this.m_ServiceUrl;
			}
			set
			{
				this.m_ServiceUrl = value;
			}
		}

		// Token: 0x170044B5 RID: 17589
		// (get) Token: 0x0600E0B8 RID: 57528 RVA: 0x0058B585 File Offset: 0x00589785
		// (set) Token: 0x0600E0B9 RID: 57529 RVA: 0x0058B58D File Offset: 0x0058978D
		public string UserId
		{
			get
			{
				return this.m_UserId;
			}
			set
			{
				this.m_UserId = value;
			}
		}

		// Token: 0x170044B6 RID: 17590
		// (get) Token: 0x0600E0BA RID: 57530 RVA: 0x0058B596 File Offset: 0x00589796
		// (set) Token: 0x0600E0BB RID: 57531 RVA: 0x0058B59E File Offset: 0x0058979E
		public SecureString Password
		{
			get
			{
				return this.m_Password;
			}
			set
			{
				this.m_Password = value;
			}
		}

		// Token: 0x0600E0BC RID: 57532 RVA: 0x0058B5A7 File Offset: 0x005897A7
		public AccountInfo(string serviceUrl, string userId, SecureString password)
		{
			this.m_ServiceUrl = serviceUrl;
			this.m_UserId = userId;
			this.m_Password = password;
		}

		// Token: 0x0600E0BD RID: 57533 RVA: 0x0058B5DC File Offset: 0x005897DC
		public override int GetHashCode()
		{
			string text = string.Format("{0}|{1}|{2}", this.m_ServiceUrl, this.m_UserId, SPSecureString.ToString(this.m_Password));
			return text.GetHashCode();
		}

		// Token: 0x0600E0BE RID: 57534 RVA: 0x0058B611 File Offset: 0x00589811
		bool IEquatable<AccountInfo>.Equals(AccountInfo other)
		{
			return this.Equals(other) || other.Equals(this);
		}

		// Token: 0x0600E0BF RID: 57535 RVA: 0x0058B628 File Offset: 0x00589828
		private bool Equals(AccountInfo other)
		{
			return string.Compare(this.UserId, other.UserId, false) == 0 && string.Compare(this.ServiceUrl, other.ServiceUrl, false) == 0 && this.IsSecureStringEqual(this.Password, other.Password);
		}

		// Token: 0x0600E0C0 RID: 57536 RVA: 0x0058B678 File Offset: 0x00589878
		private bool IsSecureStringEqual(SecureString str1, SecureString str2)
		{
			return SPSecureString.ToString(str1).Equals(SPSecureString.ToString(str2), StringComparison.InvariantCulture);
		}

		// Token: 0x04008D5C RID: 36188
		private string m_ServiceUrl = string.Empty;

		// Token: 0x04008D5D RID: 36189
		private string m_UserId = string.Empty;

		// Token: 0x04008D5E RID: 36190
		private SecureString m_Password;
	}
}
