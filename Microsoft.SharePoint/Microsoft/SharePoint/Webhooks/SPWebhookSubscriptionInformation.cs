using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200244C RID: 9292
	[ClientCallableType(Name = "SubscriptionInformation", ServerTypeId = "552733AF-BA95-4402-BFEC-DB7F4C32C1C4", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPWebhookSubscriptionInformation
	{
		// Token: 0x17006DA9 RID: 28073
		// (get) Token: 0x06016DCA RID: 93642 RVA: 0x008BA68C File Offset: 0x008B888C
		// (set) Token: 0x06016DCB RID: 93643 RVA: 0x008BA694 File Offset: 0x008B8894
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string resource { get; set; }

		// Token: 0x17006DAA RID: 28074
		// (get) Token: 0x06016DCC RID: 93644 RVA: 0x008BA69D File Offset: 0x008B889D
		// (set) Token: 0x06016DCD RID: 93645 RVA: 0x008BA6A5 File Offset: 0x008B88A5
		[ClientCallable]
		internal string resourceData { get; set; }

		// Token: 0x17006DAB RID: 28075
		// (get) Token: 0x06016DCE RID: 93646 RVA: 0x008BA6AE File Offset: 0x008B88AE
		// (set) Token: 0x06016DCF RID: 93647 RVA: 0x008BA6B6 File Offset: 0x008B88B6
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1024)]
		internal string notificationUrl { get; set; }

		// Token: 0x17006DAC RID: 28076
		// (get) Token: 0x06016DD0 RID: 93648 RVA: 0x008BA6BF File Offset: 0x008B88BF
		// (set) Token: 0x06016DD1 RID: 93649 RVA: 0x008BA6C7 File Offset: 0x008B88C7
		[ClientCallable]
		internal string clientState { get; set; }

		// Token: 0x17006DAD RID: 28077
		// (get) Token: 0x06016DD2 RID: 93650 RVA: 0x008BA6D0 File Offset: 0x008B88D0
		// (set) Token: 0x06016DD3 RID: 93651 RVA: 0x008BA6D8 File Offset: 0x008B88D8
		[ClientCallable]
		internal DateTime expirationDateTime
		{
			get
			{
				return this.m_expirationDateTime;
			}
			set
			{
				this.m_expirationDateTime = value.ToUniversalTime();
			}
		}

		// Token: 0x0400E99B RID: 59803
		internal const int clientStateMaxLength = 80;

		// Token: 0x0400E99C RID: 59804
		internal const int notificationUrlMaxLength = 1024;

		// Token: 0x0400E99D RID: 59805
		internal const int resourceMaxLength = 60;

		// Token: 0x0400E99E RID: 59806
		internal const int expirationDateTimeMaxDays = 180;

		// Token: 0x0400E99F RID: 59807
		internal const int expirationDateTimeGraceMinutes = 90;

		// Token: 0x0400E9A0 RID: 59808
		private DateTime m_expirationDateTime = DateTime.MinValue;
	}
}
