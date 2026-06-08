using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionAssociation : IMetadataObject, IMetadataStruct
{
	bool Enabled { get; set; }

	TimeSpan ExpireAfter { get; set; }

	IMethodInstance MethodInstance { get; set; }

	ILobSystemInstance LobSystemInstance { get; set; }

	IFilterCollection Filters { get; }

	ISubscription SourceSubscription { get; }

	ISubscription DestinationSubscription { get; set; }

	IView TargetView { get; }

	void Delete();

	void Update();
}
