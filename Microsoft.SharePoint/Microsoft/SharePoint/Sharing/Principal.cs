using System;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3D RID: 7741
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "FEE7EF67-6F88-4770-AFFE-145366518A1B", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class Principal
	{
		// Token: 0x17005C1D RID: 23581
		// (get) Token: 0x06013180 RID: 78208 RVA: 0x0075C460 File Offset: 0x0075A660
		// (set) Token: 0x06013181 RID: 78209 RVA: 0x0075C468 File Offset: 0x0075A668
		[ClientCallableProperty(Name = "principalType")]
		public SPPrincipalType PrincipalType { get; set; }

		// Token: 0x17005C1E RID: 23582
		// (get) Token: 0x06013182 RID: 78210 RVA: 0x0075C471 File Offset: 0x0075A671
		// (set) Token: 0x06013183 RID: 78211 RVA: 0x0075C479 File Offset: 0x0075A679
		[ClientCallableProperty(Name = "id")]
		public int Id { get; set; }

		// Token: 0x17005C1F RID: 23583
		// (get) Token: 0x06013184 RID: 78212 RVA: 0x0075C482 File Offset: 0x0075A682
		// (set) Token: 0x06013185 RID: 78213 RVA: 0x0075C48A File Offset: 0x0075A68A
		[ClientCallableProperty(Name = "userId", SetProperty = false)]
		public SPUserIdInfo UserId { get; set; }

		// Token: 0x17005C20 RID: 23584
		// (get) Token: 0x06013186 RID: 78214 RVA: 0x0075C493 File Offset: 0x0075A693
		// (set) Token: 0x06013187 RID: 78215 RVA: 0x0075C49B File Offset: 0x0075A69B
		[ClientCallableProperty(Name = "name")]
		public string Name { get; set; }

		// Token: 0x17005C21 RID: 23585
		// (get) Token: 0x06013188 RID: 78216 RVA: 0x0075C4A4 File Offset: 0x0075A6A4
		// (set) Token: 0x06013189 RID: 78217 RVA: 0x0075C4AC File Offset: 0x0075A6AC
		[ClientCallableProperty(Name = "email")]
		public string Email { get; set; }

		// Token: 0x17005C22 RID: 23586
		// (get) Token: 0x0601318A RID: 78218 RVA: 0x0075C4B5 File Offset: 0x0075A6B5
		// (set) Token: 0x0601318B RID: 78219 RVA: 0x0075C4BD File Offset: 0x0075A6BD
		[ClientCallableProperty(Name = "loginName")]
		public string LoginName { get; set; }

		// Token: 0x17005C23 RID: 23587
		// (get) Token: 0x0601318C RID: 78220 RVA: 0x0075C4C6 File Offset: 0x0075A6C6
		// (set) Token: 0x0601318D RID: 78221 RVA: 0x0075C4CE File Offset: 0x0075A6CE
		[ClientCallableProperty(Name = "jobTitle")]
		public string JobTitle { get; set; }

		// Token: 0x17005C24 RID: 23588
		// (get) Token: 0x0601318E RID: 78222 RVA: 0x0075C4D7 File Offset: 0x0075A6D7
		// (set) Token: 0x0601318F RID: 78223 RVA: 0x0075C4DF File Offset: 0x0075A6DF
		[ClientCallableProperty(Name = "isExternal")]
		public bool IsExternal { get; set; }

		// Token: 0x17005C25 RID: 23589
		// (get) Token: 0x06013190 RID: 78224 RVA: 0x0075C4E8 File Offset: 0x0075A6E8
		// (set) Token: 0x06013191 RID: 78225 RVA: 0x0075C4F0 File Offset: 0x0075A6F0
		[ClientCallableProperty(Name = "isActive")]
		public bool IsActive { get; set; }

		// Token: 0x06013192 RID: 78226 RVA: 0x0075C4F9 File Offset: 0x0075A6F9
		internal Principal()
		{
		}

		// Token: 0x06013193 RID: 78227 RVA: 0x0075C504 File Offset: 0x0075A704
		internal Principal(SPPrincipal spPrincipal)
		{
			SPUser spuser = spPrincipal as SPUser;
			this.PrincipalType = spPrincipal.PrincipalType;
			this.Id = spPrincipal.ID;
			if (SPKillSwitch.IsActivated(Principal.DoNotPopulatePrincipalUserIdKillswitchId, "2/18/2018", "SHaring_DoNotPopulatePrincipalUserId"))
			{
				this.UserId = ((spuser == null) ? null : spuser.UserId);
			}
			this.Name = spPrincipal.Name;
			this.Email = ((spuser == null) ? string.Empty : spuser.Email);
			this.LoginName = spPrincipal.LoginName;
			this.IsExternal = spuser != null && spuser.IsShareByEmailGuestUser;
			this.IsActive = true;
		}

		// Token: 0x06013194 RID: 78228 RVA: 0x0075C5A8 File Offset: 0x0075A7A8
		internal Principal(SPUser spUser)
		{
			this.PrincipalType = spUser.PrincipalType;
			this.Id = spUser.ID;
			if (SPKillSwitch.IsActivated(Principal.DoNotPopulatePrincipalUserIdKillswitchId, "2/18/2018", "SHaring_DoNotPopulatePrincipalUserId"))
			{
				this.UserId = spUser.UserId;
			}
			this.Name = spUser.Name;
			this.Email = spUser.Email;
			this.LoginName = spUser.LoginName;
			this.IsExternal = spUser.IsShareByEmailGuestUser;
			this.IsActive = true;
		}

		// Token: 0x06013195 RID: 78229 RVA: 0x0075C62C File Offset: 0x0075A82C
		internal Principal(SPPrincipalInfo spPrincipalInfo)
		{
			this.PrincipalType = spPrincipalInfo.PrincipalType;
			this.Id = spPrincipalInfo.PrincipalId;
			this.Name = spPrincipalInfo.DisplayName;
			this.Email = spPrincipalInfo.Email;
			this.LoginName = spPrincipalInfo.LoginName;
			this.IsExternal = spPrincipalInfo.IsShareByEmailGuestUser;
			this.IsActive = true;
		}

		// Token: 0x06013196 RID: 78230 RVA: 0x0075C68E File Offset: 0x0075A88E
		internal Principal(ISPActivityUser activityUser)
		{
			this.Name = activityUser.Title;
			this.LoginName = activityUser.LoginName;
			this.Email = activityUser.Email;
			this.IsActive = activityUser.IsActive;
		}

		// Token: 0x06013197 RID: 78231 RVA: 0x0075C6C8 File Offset: 0x0075A8C8
		internal Principal(SPActivityUser spActivityUser)
		{
			if (spActivityUser.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name)
			{
				this.Name = spActivityUser.IdText;
				return;
			}
			if (spActivityUser.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email)
			{
				this.Email = spActivityUser.IdText;
				return;
			}
			if (!spActivityUser.IsDeleted)
			{
				this.Id = spActivityUser.UserId;
				this.Name = spActivityUser.Title;
				this.LoginName = spActivityUser.LoginName;
				this.Email = spActivityUser.Email;
				this.IsActive = spActivityUser.IsActive;
			}
		}

		// Token: 0x06013198 RID: 78232 RVA: 0x0075C74C File Offset: 0x0075A94C
		internal Principal(EmailInvitee invitee)
		{
			this.Id = -1;
			this.Name = invitee.EmailAddress.ToLowerInvariant();
			this.LoginName = null;
			this.Email = invitee.EmailAddress.ToLowerInvariant();
			this.IsExternal = true;
			this.IsActive = false;
		}

		// Token: 0x0400C7F3 RID: 51187
		private static readonly Guid DoNotPopulatePrincipalUserIdKillswitchId = new Guid("4C3D1735-D331-40C8-B8EA-B23395F8D8B5");
	}
}
