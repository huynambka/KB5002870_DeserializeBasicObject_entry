using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class NullConnectionManager : IConnectionManager
{
	public void CloseConnection(object connection)
	{
	}

	public void FlushConnections()
	{
	}

	public object GetConnection()
	{
		return this;
	}

	public void Initialize(ILobSystemInstance lobSystemInstance)
	{
	}
}
