using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "identity", RequiredRight = ResourceRight.None, ServerTypeId = "75B55217-D03D-49E8-8081-F367E6FB4A5F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Identity
{
	private string m_name;

	private string m_email;

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Id { get; internal set; }

	[ClientCallableProperty(Name = "displayName", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Name
	{
		get
		{
			return m_name;
		}
		internal set
		{
			m_name = (string.IsNullOrEmpty(value) ? null : value.Trim());
		}
	}

	[ClientCallableProperty(Name = "email", RequiredRight = ResourceRight.None, SetProperty = false, IsBeta = true)]
	public string Email
	{
		get
		{
			return m_email;
		}
		internal set
		{
			m_email = (string.IsNullOrEmpty(value) ? null : value.Trim());
		}
	}

	[ClientCallableProperty(Name = "self", RequiredRight = ResourceRight.None, SetProperty = false)]
	public SelfFacet Self { get; internal set; }

	[ClientCallableProperty(Name = "userPrincipalName", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string UserPrincipalName { get; internal set; }
}
