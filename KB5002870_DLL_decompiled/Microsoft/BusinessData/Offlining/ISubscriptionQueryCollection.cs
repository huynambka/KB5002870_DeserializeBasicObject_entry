using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionQueryCollection : IEnumerable<ISubscriptionQuery>, IEnumerable
{
	ISubscriptionQuery Create(string name, IMethodInstance methodInstance, TimeSpan expireAfter, IEnumerable<KeyValuePair<string, object>> properties);
}
