using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000272 RID: 626
	internal class SPActivityUser : ISPActivityUser
	{
		// Token: 0x06001FE1 RID: 8161 RVA: 0x001D5148 File Offset: 0x001D3348
		internal SPActivityUser()
		{
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x001D5150 File Offset: 0x001D3350
		internal SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL peopleType, int userId)
		{
			this.PeopleType = peopleType;
			this.UserId = userId;
			this.IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x001D516D File Offset: 0x001D336D
		internal SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL peopleType, SPActivityAccessor.SPActivityPeopleIdTypeSQL idType, string idText)
		{
			this.PeopleType = peopleType;
			this.UserId = SPActivityAccessor.DefaultUserId;
			this.IdType = idType;
			this.IdText = idText;
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x001D5195 File Offset: 0x001D3395
		// (set) Token: 0x06001FE5 RID: 8165 RVA: 0x001D519D File Offset: 0x001D339D
		internal Guid SiteId { get; set; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x001D51A6 File Offset: 0x001D33A6
		// (set) Token: 0x06001FE7 RID: 8167 RVA: 0x001D51AE File Offset: 0x001D33AE
		internal long ActivityId { get; set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x001D51B7 File Offset: 0x001D33B7
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x001D51BF File Offset: 0x001D33BF
		internal DateTime ActivityTime { get; set; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x001D51C8 File Offset: 0x001D33C8
		// (set) Token: 0x06001FEB RID: 8171 RVA: 0x001D51D0 File Offset: 0x001D33D0
		internal int UserId { get; set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x001D51D9 File Offset: 0x001D33D9
		// (set) Token: 0x06001FED RID: 8173 RVA: 0x001D51E1 File Offset: 0x001D33E1
		internal string EmailInternal { get; set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x001D51EA File Offset: 0x001D33EA
		// (set) Token: 0x06001FEF RID: 8175 RVA: 0x001D51F2 File Offset: 0x001D33F2
		internal string TitleInternal { get; set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x001D51FB File Offset: 0x001D33FB
		// (set) Token: 0x06001FF1 RID: 8177 RVA: 0x001D5203 File Offset: 0x001D3403
		internal string LoginNameInternal { get; set; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x001D520C File Offset: 0x001D340C
		// (set) Token: 0x06001FF3 RID: 8179 RVA: 0x001D5214 File Offset: 0x001D3414
		internal bool IsActiveInternal { get; set; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x001D521D File Offset: 0x001D341D
		// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x001D5225 File Offset: 0x001D3425
		internal bool IsDeleted { get; set; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x001D522E File Offset: 0x001D342E
		// (set) Token: 0x06001FF7 RID: 8183 RVA: 0x001D5236 File Offset: 0x001D3436
		internal SPActivityAccessor.SPActivityPeopleTypeSQL PeopleType { get; set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x001D523F File Offset: 0x001D343F
		// (set) Token: 0x06001FF9 RID: 8185 RVA: 0x001D5247 File Offset: 0x001D3447
		internal string IdText { get; set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x001D5250 File Offset: 0x001D3450
		// (set) Token: 0x06001FFB RID: 8187 RVA: 0x001D5258 File Offset: 0x001D3458
		internal SPActivityAccessor.SPActivityPeopleIdTypeSQL IdType { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x001D5264 File Offset: 0x001D3464
		public string Email
		{
			get
			{
				switch (this.IdType)
				{
				case SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email:
					return this.IdText;
				case SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name:
					return null;
				}
				if (!this.IsDeleted)
				{
					return this.EmailInternal;
				}
				return null;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x001D52A8 File Offset: 0x001D34A8
		public string Title
		{
			get
			{
				switch (this.IdType)
				{
				case SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email:
					return null;
				case SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name:
					return this.IdText;
				}
				if (!this.IsDeleted)
				{
					return this.TitleInternal;
				}
				return null;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x001D52EB File Offset: 0x001D34EB
		public string LoginName
		{
			get
			{
				if (this.IdType != SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable || this.IsDeleted)
				{
					return null;
				}
				return this.LoginNameInternal;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x001D5306 File Offset: 0x001D3506
		public bool IsActive
		{
			get
			{
				return this.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable && !this.IsDeleted && this.IsActiveInternal;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x001D5321 File Offset: 0x001D3521
		public bool IsShareByLinkGuestUser
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x001D5324 File Offset: 0x001D3524
		public bool IsShareByEmailGuestUser
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x001D5327 File Offset: 0x001D3527
		public void SetIdentity(ActivityIdentity identity)
		{
			identity.Name = this.Title;
			identity.Email = this.Email;
			identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(this.LoginName);
		}
	}
}
