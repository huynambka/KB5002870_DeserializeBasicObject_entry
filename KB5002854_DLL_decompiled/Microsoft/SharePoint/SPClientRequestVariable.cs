using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "5806d374-4904-49e9-a73f-3265ee2e06c6", Name = "RequestVariable", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal sealed class SPClientRequestVariable
{
	private string m_value;

	[ClientCallable]
	public string Value => m_value;

	[ClientCallable]
	public SPClientRequestVariable()
	{
		m_value = string.Empty;
	}

	[ClientCallable]
	public void Append(string value)
	{
		m_value += value;
	}

	[ClientCallable]
	public void Set(string value)
	{
		m_value = value;
	}
}
