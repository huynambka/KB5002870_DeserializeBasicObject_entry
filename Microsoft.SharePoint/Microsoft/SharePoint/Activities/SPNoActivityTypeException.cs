using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000255 RID: 597
	internal class SPNoActivityTypeException : SPException
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x001D1DEB File Offset: 0x001CFFEB
		internal SPNoActivityTypeException()
			: this("Attempted to insert activity without activity type.")
		{
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x001D1DF8 File Offset: 0x001CFFF8
		internal SPNoActivityTypeException(string message)
			: base(message)
		{
		}

		// Token: 0x04001542 RID: 5442
		private const string DefaultErrorMessage = "Attempted to insert activity without activity type.";
	}
}
