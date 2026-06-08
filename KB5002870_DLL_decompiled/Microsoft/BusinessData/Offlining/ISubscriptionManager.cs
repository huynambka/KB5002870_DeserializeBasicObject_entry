using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionManager
{
	ISubscription GetSubscription(int id);

	ISubscription GetSubscription(IView view, string subscriptionName);

	ISubscription GetSubscription(string entityNamespace, string entityName, string viewName, string subscriptionName);

	ISubscriptionCollection GetSubscriptions();

	ISubscriptionCollection GetSubscriptions(string solutionId);
}
