using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionCollection : IEnumerable<ISubscription>, IEnumerable
{
}
