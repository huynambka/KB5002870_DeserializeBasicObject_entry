using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Webhooks;

[ClientCallableType(Name = "SubscriptionInformation", ServerTypeId = "552733AF-BA95-4402-BFEC-DB7F4C32C1C4", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPWebhookSubscriptionInformation
{
	internal const int clientStateMaxLength = 80;

	internal const int notificationUrlMaxLength = 1024;

	internal const int resourceMaxLength = 60;

	internal const int expirationDateTimeMaxDays = 180;

	internal const int expirationDateTimeGraceMinutes = 90;

	private DateTime m_expirationDateTime = DateTime.MinValue;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string resource { get; set; }

	[ClientCallable]
	internal string resourceData { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1024)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string notificationUrl { get; set; }

	[ClientCallable]
	internal string clientState { get; set; }

	[ClientCallable]
	internal DateTime expirationDateTime
	{
		get
		{
			return m_expirationDateTime;
		}
		set
		{
			m_expirationDateTime = value.ToUniversalTime();
		}
	}
}
