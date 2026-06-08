using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionAssociationCollection : IEnumerable<ISubscriptionAssociation>, IEnumerable
{
	ISubscriptionAssociation Create(string name, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, TimeSpan expireAfter, ISubscription destinationSubscription, IView targetView, IEnumerable<KeyValuePair<string, object>> properties);
}
