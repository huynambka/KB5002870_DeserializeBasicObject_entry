using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPUser))]
internal class SPUserWrapper : SPWrapperBase<SPUser>, ISPUser
{
	public string DirectoryObjectId
	{
		get
		{
			return Get<string>(null, "DirectoryObjectId");
		}
		set
		{
			Set(value, null, "DirectoryObjectId");
		}
	}

	public string Email => Get<string>(null, "Email");

	public int Id => Get((SPUser user) => ((SPMember)user).ID, "Id");

	public bool IsDomainGroup => Get<bool>(null, "IsDomainGroup");

	public string LoginName => Get<string>(null, "LoginName");

	public string Name => Get<string>(null, "Name");

	public SPUserWrapper(SPUser underlying, ISelma selma)
		: base(underlying, selma)
	{
	}
}
