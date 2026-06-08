using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

[ClientCallableType(Name = "Subscription", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "Delete", ServerTypeId = "7A71A510-B052-4C9D-ADCD-07220EBB8069", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPWebhookSubscription
{
	private readonly Guid subscriptionId;

	private readonly SPList list;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	internal string resource { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	internal string resourceData { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	internal string notificationUrl { get; set; }

	[ClientCallable]
	internal string clientState { get; set; }

	[ClientCallable]
	internal DateTime expirationDateTime { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	internal Guid id => subscriptionId;

	public SPWebhookSubscription(SPList list, Guid subscriptionId)
	{
		this.subscriptionId = subscriptionId;
		this.list = list;
	}

	[ClientCallable]
	public void Update(SPWebhookSubscriptionInformation parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscription_Update", TaggingUtilities.ReserveTag(18409248u), TaggingUtilities.ReserveTag(18409249u), TaggingUtilities.ReserveTag(18409250u), SPLogType.Diagnostic);
		string text = (string.IsNullOrEmpty(parameters.notificationUrl) ? notificationUrl : parameters.notificationUrl);
		string text2 = (string.IsNullOrEmpty(parameters.resourceData) ? resourceData : parameters.resourceData);
		string context = (string.IsNullOrEmpty(parameters.clientState) ? clientState : parameters.clientState);
		DateTime dateTime = ((parameters.expirationDateTime == DateTime.MinValue) ? expirationDateTime : parameters.expirationDateTime);
		try
		{
			SPWebhookUtilities.UpdateWebhook(list, subscriptionId, text, context, dateTime, text2);
		}
		catch (ArgumentException ex)
		{
			if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763589u), "Parameter validation failed.");
				throw;
			}
			switch (ex.ParamName)
			{
			case "notificationUrl":
			{
				string message3 = string.Format(CultureInfo.InvariantCulture, "notificationUrl parameter validation failed.  {0}.  notificationUrl parameter value: {1}", new object[2] { ex.Message, parameters.notificationUrl });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763586u), message3);
				break;
			}
			case "clientState":
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "clientState parameter validation failed.  {0}.", new object[1] { ex.Message });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763587u), message2);
				break;
			}
			case "expirationDateTime":
			{
				string message = string.Format(CultureInfo.InvariantCulture, "expirationDateTime parameter validation failed.  {0}.", new object[1] { ex.Message });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763588u), message);
				break;
			}
			default:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763589u), "Parameter validation failed.");
				break;
			}
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	[ClientCallable]
	public void Delete()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscription_Delete", TaggingUtilities.ReserveTag(18409280u), TaggingUtilities.ReserveTag(18409281u), TaggingUtilities.ReserveTag(18409282u), SPLogType.Diagnostic);
		SPWebhookUtilities.RemoveWebhook(list, subscriptionId);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NoContent;
		}
		sPReliabilityMonitor.Success();
	}
}
