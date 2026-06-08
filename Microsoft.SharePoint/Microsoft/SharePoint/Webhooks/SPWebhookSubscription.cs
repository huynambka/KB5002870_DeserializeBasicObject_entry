using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200244A RID: 9290
	[ClientCallableType(Name = "Subscription", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "Delete", ServerTypeId = "7A71A510-B052-4C9D-ADCD-07220EBB8069", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPWebhookSubscription
	{
		// Token: 0x06016DB4 RID: 93620 RVA: 0x008B9C25 File Offset: 0x008B7E25
		public SPWebhookSubscription(SPList list, Guid subscriptionId)
		{
			this.subscriptionId = subscriptionId;
			this.list = list;
		}

		// Token: 0x06016DB5 RID: 93621 RVA: 0x008B9C3C File Offset: 0x008B7E3C
		[ClientCallable]
		public void Update(SPWebhookSubscriptionInformation parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscription_Update", TaggingUtilities.ReserveTag(18409248U), TaggingUtilities.ReserveTag(18409249U), TaggingUtilities.ReserveTag(18409250U), SPLogType.Diagnostic, null))
			{
				string text = (string.IsNullOrEmpty(parameters.notificationUrl) ? this.notificationUrl : parameters.notificationUrl);
				string text2 = (string.IsNullOrEmpty(parameters.resourceData) ? this.resourceData : parameters.resourceData);
				string text3 = (string.IsNullOrEmpty(parameters.clientState) ? this.clientState : parameters.clientState);
				DateTime dateTime = ((parameters.expirationDateTime == DateTime.MinValue) ? this.expirationDateTime : parameters.expirationDateTime);
				try
				{
					SPWebhookUtilities.UpdateWebhook(this.list, this.subscriptionId, text, text3, dateTime, text2);
				}
				catch (ArgumentException ex)
				{
					if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763589U), "Parameter validation failed.", null);
						throw;
					}
					string paramName;
					if ((paramName = ex.ParamName) != null)
					{
						if (paramName == "notificationUrl")
						{
							string text4 = string.Format(CultureInfo.InvariantCulture, "notificationUrl parameter validation failed.  {0}.  notificationUrl parameter value: {1}", new object[] { ex.Message, parameters.notificationUrl });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763586U), text4, null);
							goto IL_0201;
						}
						if (paramName == "clientState")
						{
							string text5 = string.Format(CultureInfo.InvariantCulture, "clientState parameter validation failed.  {0}.", new object[] { ex.Message });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763587U), text5, null);
							goto IL_0201;
						}
						if (paramName == "expirationDateTime")
						{
							string text6 = string.Format(CultureInfo.InvariantCulture, "expirationDateTime parameter validation failed.  {0}.", new object[] { ex.Message });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763588U), text6, null);
							goto IL_0201;
						}
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763589U), "Parameter validation failed.", null);
					IL_0201:
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06016DB6 RID: 93622 RVA: 0x008B9E94 File Offset: 0x008B8094
		[ClientCallable]
		public void Delete()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscription_Delete", TaggingUtilities.ReserveTag(18409280U), TaggingUtilities.ReserveTag(18409281U), TaggingUtilities.ReserveTag(18409282U), SPLogType.Diagnostic, null))
			{
				SPWebhookUtilities.RemoveWebhook(this.list, this.subscriptionId);
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.StatusCode = new HttpStatusCode?(HttpStatusCode.NoContent);
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x17006DA2 RID: 28066
		// (get) Token: 0x06016DB7 RID: 93623 RVA: 0x008B9F1C File Offset: 0x008B811C
		// (set) Token: 0x06016DB8 RID: 93624 RVA: 0x008B9F24 File Offset: 0x008B8124
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string resource { get; set; }

		// Token: 0x17006DA3 RID: 28067
		// (get) Token: 0x06016DB9 RID: 93625 RVA: 0x008B9F2D File Offset: 0x008B812D
		// (set) Token: 0x06016DBA RID: 93626 RVA: 0x008B9F35 File Offset: 0x008B8135
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string resourceData { get; set; }

		// Token: 0x17006DA4 RID: 28068
		// (get) Token: 0x06016DBB RID: 93627 RVA: 0x008B9F3E File Offset: 0x008B813E
		// (set) Token: 0x06016DBC RID: 93628 RVA: 0x008B9F46 File Offset: 0x008B8146
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string notificationUrl { get; set; }

		// Token: 0x17006DA5 RID: 28069
		// (get) Token: 0x06016DBD RID: 93629 RVA: 0x008B9F4F File Offset: 0x008B814F
		// (set) Token: 0x06016DBE RID: 93630 RVA: 0x008B9F57 File Offset: 0x008B8157
		[ClientCallable]
		internal string clientState { get; set; }

		// Token: 0x17006DA6 RID: 28070
		// (get) Token: 0x06016DBF RID: 93631 RVA: 0x008B9F60 File Offset: 0x008B8160
		// (set) Token: 0x06016DC0 RID: 93632 RVA: 0x008B9F68 File Offset: 0x008B8168
		[ClientCallable]
		internal DateTime expirationDateTime { get; set; }

		// Token: 0x17006DA7 RID: 28071
		// (get) Token: 0x06016DC1 RID: 93633 RVA: 0x008B9F71 File Offset: 0x008B8171
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal Guid id
		{
			get
			{
				return this.subscriptionId;
			}
		}

		// Token: 0x0400E992 RID: 59794
		private readonly Guid subscriptionId;

		// Token: 0x0400E993 RID: 59795
		private readonly SPList list;
	}
}
