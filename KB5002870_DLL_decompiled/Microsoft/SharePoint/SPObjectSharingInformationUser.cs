using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "F7B7FE66-58A7-4843-882D-99AF0D97992B", Name = "ObjectSharingInformationUser")]
public class SPObjectSharingInformationUser
{
	[ClientCallableProperty(SetProperty = false)]
	public SPUser User { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public SPPrincipal Principal { get; internal set; }

	[ClientCallableProperty(SetProperty = false, Name = "Id")]
	public int ID { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Name { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Email { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LoginName { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Picture { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string JobTitle { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Department { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SipAddress { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool HasEditPermission { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool HasReviewPermission { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool HasViewPermission { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string CustomRoleNames { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsSiteAdmin { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsDomainGroup { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsMemberOfGroup { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsExternalUser { get; internal set; }

	public SPObjectSharingInformationUser()
	{
	}

	internal SPObjectSharingInformationUser(SPUser user)
	{
		User = user;
		Principal = user;
		ID = user.ID;
		Name = user.Name;
		Email = user.Email;
		LoginName = user.LoginName;
		Picture = string.Empty;
		JobTitle = string.Empty;
		Department = string.Empty;
		SipAddress = string.Empty;
		HasEditPermission = false;
		HasReviewPermission = false;
		HasViewPermission = false;
		CustomRoleNames = string.Empty;
		IsSiteAdmin = false;
		IsDomainGroup = false;
		IsExternalUser = User.IsShareByEmailGuestUser;
	}

	internal SPObjectSharingInformationUser(SPPrincipal principal)
	{
		User = principal as SPUser;
		Principal = principal;
		ID = principal.ID;
		Name = principal.Name;
		Email = ((User == null) ? string.Empty : User.Email);
		LoginName = principal.LoginName;
		Picture = string.Empty;
		JobTitle = string.Empty;
		Department = string.Empty;
		SipAddress = string.Empty;
		HasEditPermission = false;
		HasViewPermission = false;
		CustomRoleNames = string.Empty;
		IsSiteAdmin = false;
		IsDomainGroup = false;
		IsExternalUser = User != null && User.IsShareByEmailGuestUser;
	}
}
