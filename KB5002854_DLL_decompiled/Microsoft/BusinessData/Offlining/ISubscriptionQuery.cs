using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionQuery : IMetadataObject, IMetadataStruct
{
	bool Enabled { get; set; }

	DateTime LastRefreshed { get; }

	RefreshStatus RefreshStatus { get; }

	TimeSpan ExpireAfter { get; set; }

	IMethodInstance MethodInstance { get; set; }

	Exception LastException { get; }

	IFilterCollection Filters { get; }

	ISubscription Subscription { get; }

	void Delete();

	void Update();
}
