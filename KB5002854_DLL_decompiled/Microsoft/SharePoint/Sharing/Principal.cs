using System;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "FEE7EF67-6F88-4770-AFFE-145366518A1B", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Principal
{
	private static readonly Guid DoNotPopulatePrincipalUserIdKillswitchId = new Guid("4C3D1735-D331-40C8-B8EA-B23395F8D8B5");

	[ClientCallableProperty(Name = "principalType")]
	public SPPrincipalType PrincipalType { get; set; }

	[ClientCallableProperty(Name = "id")]
	public int Id { get; set; }

	[ClientCallableProperty(Name = "userId", SetProperty = false)]
	public SPUserIdInfo UserId { get; set; }

	[ClientCallableProperty(Name = "name")]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "email")]
	public string Email { get; set; }

	[ClientCallableProperty(Name = "loginName")]
	public string LoginName { get; set; }

	[ClientCallableProperty(Name = "jobTitle")]
	public string JobTitle { get; set; }

	[ClientCallableProperty(Name = "isExternal")]
	public bool IsExternal { get; set; }

	[ClientCallableProperty(Name = "isActive")]
	public bool IsActive { get; set; }

	internal Principal()
	{
	}

	internal Principal(SPPrincipal spPrincipal)
	{
		SPUser sPUser = spPrincipal as SPUser;
		PrincipalType = spPrincipal.PrincipalType;
		Id = spPrincipal.ID;
		if (SPKillSwitch.IsActivated(DoNotPopulatePrincipalUserIdKillswitchId, "2/18/2018", "SHaring_DoNotPopulatePrincipalUserId"))
		{
			UserId = sPUser?.UserId;
		}
		Name = spPrincipal.Name;
		Email = ((sPUser == null) ? string.Empty : sPUser.Email);
		LoginName = spPrincipal.LoginName;
		IsExternal = sPUser?.IsShareByEmailGuestUser ?? false;
		IsActive = true;
	}

	internal Principal(SPUser spUser)
	{
		PrincipalType = spUser.PrincipalType;
		Id = spUser.ID;
		if (SPKillSwitch.IsActivated(DoNotPopulatePrincipalUserIdKillswitchId, "2/18/2018", "SHaring_DoNotPopulatePrincipalUserId"))
		{
			UserId = spUser.UserId;
		}
		Name = spUser.Name;
		Email = spUser.Email;
		LoginName = spUser.LoginName;
		IsExternal = spUser.IsShareByEmailGuestUser;
		IsActive = true;
	}

	internal Principal(SPPrincipalInfo spPrincipalInfo)
	{
		PrincipalType = spPrincipalInfo.PrincipalType;
		Id = spPrincipalInfo.PrincipalId;
		Name = spPrincipalInfo.DisplayName;
		Email = spPrincipalInfo.Email;
		LoginName = spPrincipalInfo.LoginName;
		IsExternal = spPrincipalInfo.IsShareByEmailGuestUser;
		IsActive = true;
	}

	internal Principal(ISPActivityUser activityUser)
	{
		Name = activityUser.Title;
		LoginName = activityUser.LoginName;
		Email = activityUser.Email;
		IsActive = activityUser.IsActive;
	}

	internal Principal(SPActivityUser spActivityUser)
	{
		if (spActivityUser.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name)
		{
			Name = spActivityUser.IdText;
		}
		else if (spActivityUser.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email)
		{
			Email = spActivityUser.IdText;
		}
		else if (!spActivityUser.IsDeleted)
		{
			Id = spActivityUser.UserId;
			Name = spActivityUser.Title;
			LoginName = spActivityUser.LoginName;
			Email = spActivityUser.Email;
			IsActive = spActivityUser.IsActive;
		}
	}

	internal Principal(EmailInvitee invitee)
	{
		Id = -1;
		Name = invitee.EmailAddress.ToLowerInvariant();
		LoginName = null;
		Email = invitee.EmailAddress.ToLowerInvariant();
		IsExternal = true;
		IsActive = false;
	}
}
