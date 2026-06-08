using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000254 RID: 596
	internal class SPDuplicateActivityException : SPException
	{
		// Token: 0x06001ED2 RID: 7890 RVA: 0x001D1DD0 File Offset: 0x001CFFD0
		internal SPDuplicateActivityException()
			: this("Attempted to insert duplicate activity.")
		{
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x001D1DDD File Offset: 0x001CFFDD
		internal SPDuplicateActivityException(string message)
			: base(message, 183)
		{
		}

		// Token: 0x04001541 RID: 5441
		private const string DefaultErrorMessage = "Attempted to insert duplicate activity.";
	}
}
