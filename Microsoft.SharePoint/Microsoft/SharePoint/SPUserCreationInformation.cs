using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E9 RID: 5865
	[ClientCallableType(Name = "UserCreationInformation", ServerTypeId = "{6ecd8af6-bed3-4a74-be76-1ec981b350e1}", ValueObject = true)]
	internal class SPUserCreationInformation
	{
		// Token: 0x17004914 RID: 18708
		// (get) Token: 0x0600EED8 RID: 61144 RVA: 0x005D9962 File Offset: 0x005D7B62
		// (set) Token: 0x0600EED9 RID: 61145 RVA: 0x005D996A File Offset: 0x005D7B6A
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string LoginName
		{
			get
			{
				return this.m_loginName;
			}
			set
			{
				this.m_loginName = value;
			}
		}

		// Token: 0x17004915 RID: 18709
		// (get) Token: 0x0600EEDA RID: 61146 RVA: 0x005D9973 File Offset: 0x005D7B73
		// (set) Token: 0x0600EEDB RID: 61147 RVA: 0x005D997B File Offset: 0x005D7B7B
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17004916 RID: 18710
		// (get) Token: 0x0600EEDC RID: 61148 RVA: 0x005D9984 File Offset: 0x005D7B84
		// (set) Token: 0x0600EEDD RID: 61149 RVA: 0x005D998C File Offset: 0x005D7B8C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Email
		{
			get
			{
				return this.m_email;
			}
			set
			{
				this.m_email = value;
			}
		}

		// Token: 0x040095A9 RID: 38313
		private string m_loginName;

		// Token: 0x040095AA RID: 38314
		private string m_title;

		// Token: 0x040095AB RID: 38315
		private string m_email;
	}
}
