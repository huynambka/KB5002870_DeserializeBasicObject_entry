using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "c5c3ae1a-63b6-4f25-a887-54b0b20a28e2", Name = "UserIdInfo", ValueObject = true)]
public class SPUserIdInfo
{
	private string m_nameId;

	private string m_nameIdIssuer;

	[ClientCallable]
	public string NameId => m_nameId;

	[ClientCallable]
	public string NameIdIssuer => m_nameIdIssuer;

	internal SPUserIdInfo(string nameId, string nameIdIssuer)
	{
		m_nameId = nameId;
		m_nameIdIssuer = nameIdIssuer;
	}
}
