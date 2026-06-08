using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime
{
	// Token: 0x02003726 RID: 14118
	[ClientCallableMetadataType(ServerTypeId = "69AA7DD9-23A0-4E20-9464-0749FC0E6406", Name = "Subscription", MetadataTypeFor = typeof(Subscription), FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetSubscriptionCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
	internal sealed class Subscription_Client
	{
		// Token: 0x06020A97 RID: 133783 RVA: 0x00B57EEB File Offset: 0x00B560EB
		[ClientCallable]
		internal Subscription_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] IDictionary<string, object> id, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string hash)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (string.IsNullOrEmpty(hash))
			{
				throw new ArgumentNullException("hash");
			}
			this.ID = id;
			this.Hash = hash;
		}

		// Token: 0x1700A660 RID: 42592
		// (get) Token: 0x06020A98 RID: 133784 RVA: 0x00B57F22 File Offset: 0x00B56122
		// (set) Token: 0x06020A99 RID: 133785 RVA: 0x00B57F2A File Offset: 0x00B5612A
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(SetProperty = false)]
		internal IDictionary<string, object> ID { get; private set; }

		// Token: 0x1700A661 RID: 42593
		// (get) Token: 0x06020A9A RID: 133786 RVA: 0x00B57F33 File Offset: 0x00B56133
		// (set) Token: 0x06020A9B RID: 133787 RVA: 0x00B57F3B File Offset: 0x00B5613B
		[ClientCallableProperty(SetProperty = false)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string Hash { get; private set; }
	}
}
