using System.Collections.ObjectModel;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ISecureStoreProviderExtended : ISecureStoreProvider, IConnectionSettingsProvider
{
	ReadOnlyCollection<ITargetApplicationDefinition> GetTargetApplications();

	ITargetApplicationDefinition GetTargetApplication(string appId);

	ReadOnlyCollection<ITargetApplicationField> GetTargetApplicationFields(string appId);
}
