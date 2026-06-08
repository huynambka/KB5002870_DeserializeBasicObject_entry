using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ClientCallableMetadataType(ServerTypeId = "69AA7DD9-23A0-4E20-9464-0749FC0E6406", Name = "Subscription", MetadataTypeFor = typeof(Subscription), FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetSubscriptionCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
internal sealed class Subscription_Client
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(SetProperty = false)]
	internal IDictionary<string, object> ID { get; private set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(SetProperty = false)]
	internal string Hash { get; private set; }

	[ClientCallable]
	internal Subscription_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] IDictionary<string, object> id, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string hash)
	{
		if (id == null)
		{
			throw new ArgumentNullException("id");
		}
		if (string.IsNullOrEmpty(hash))
		{
			throw new ArgumentNullException("hash");
		}
		ID = id;
		Hash = hash;
	}
}
