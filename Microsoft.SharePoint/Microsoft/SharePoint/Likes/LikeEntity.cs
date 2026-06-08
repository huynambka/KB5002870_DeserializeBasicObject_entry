using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C85 RID: 7301
	[ClientCallableType(Name = "userEntity", ServerTypeId = "EC921C23-33E4-426C-B4DA-7CC45C854116", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class LikeEntity
	{
		// Token: 0x060120E6 RID: 73958 RVA: 0x006F2D5C File Offset: 0x006F0F5C
		internal LikeEntity(SPLikeInformation likeInformation)
		{
			if (likeInformation == null)
			{
				throw new ArgumentNullException("likeInformation");
			}
			if (likeInformation.User != null)
			{
				DateTime dateTime = likeInformation.DateTime;
				this.likeInformation = likeInformation;
				return;
			}
			throw new NotSupportedException("Incomplete information to construct a LikeEntity object");
		}

		// Token: 0x170057D8 RID: 22488
		// (get) Token: 0x060120E7 RID: 73959 RVA: 0x006F2D95 File Offset: 0x006F0F95
		[ClientCallableProperty(Name = "name")]
		internal string Name
		{
			get
			{
				return this.likeInformation.User.DisplayName;
			}
		}

		// Token: 0x170057D9 RID: 22489
		// (get) Token: 0x060120E8 RID: 73960 RVA: 0x006F2DA7 File Offset: 0x006F0FA7
		[ClientCallableProperty(Name = "loginName")]
		internal string LoginName
		{
			get
			{
				return this.likeInformation.User.LoginName;
			}
		}

		// Token: 0x170057DA RID: 22490
		// (get) Token: 0x060120E9 RID: 73961 RVA: 0x006F2DB9 File Offset: 0x006F0FB9
		[ClientCallableProperty(Name = "id")]
		internal int Id
		{
			get
			{
				return this.likeInformation.User.PrincipalId;
			}
		}

		// Token: 0x170057DB RID: 22491
		// (get) Token: 0x060120EA RID: 73962 RVA: 0x006F2DCB File Offset: 0x006F0FCB
		[ClientCallableProperty(Name = "email")]
		internal string Email
		{
			get
			{
				return this.likeInformation.User.Email;
			}
		}

		// Token: 0x170057DC RID: 22492
		// (get) Token: 0x060120EB RID: 73963 RVA: 0x006F2DDD File Offset: 0x006F0FDD
		[ClientCallableProperty(Name = "creationDate")]
		internal DateTime CreationDate
		{
			get
			{
				return this.likeInformation.DateTime;
			}
		}

		// Token: 0x0400BC85 RID: 48261
		private readonly SPLikeInformation likeInformation;
	}
}
