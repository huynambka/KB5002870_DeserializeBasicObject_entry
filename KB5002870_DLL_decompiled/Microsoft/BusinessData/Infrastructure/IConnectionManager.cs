using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Infrastructure;

public interface IConnectionManager
{
	void Initialize(ILobSystemInstance lobSystemInstance);

	object GetConnection();

	void CloseConnection(object connection);

	void FlushConnections();
}
