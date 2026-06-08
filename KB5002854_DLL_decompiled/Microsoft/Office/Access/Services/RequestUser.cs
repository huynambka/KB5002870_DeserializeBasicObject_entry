using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[DataContract]
internal sealed class RequestUser
{
	[DataMember]
	public UserRole AuthenticatedRole { get; private set; }

	[DataMember]
	public string Email { get; private set; }

	[DataMember]
	public string Name { get; private set; }

	[DataMember]
	public string LoginName { get; private set; }

	[DataMember]
	public bool IsAuthenticated { get; private set; }

	public RequestUser(string name, string email, string loginName, UserRole authenticatedRole, bool isAuthenticated)
	{
		Name = name;
		Email = email;
		LoginName = loginName;
		AuthenticatedRole = authenticatedRole;
		IsAuthenticated = isAuthenticated;
	}
}
