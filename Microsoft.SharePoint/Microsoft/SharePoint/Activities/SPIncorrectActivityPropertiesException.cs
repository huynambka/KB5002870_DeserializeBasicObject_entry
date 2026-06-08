using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000258 RID: 600
	internal class SPIncorrectActivityPropertiesException : SPException
	{
		// Token: 0x06001EDA RID: 7898 RVA: 0x001D1E2D File Offset: 0x001D002D
		internal SPIncorrectActivityPropertiesException()
			: this("Attempted to insert activity with incorrect properties.")
		{
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x001D1E3A File Offset: 0x001D003A
		internal SPIncorrectActivityPropertiesException(string message)
			: base(message)
		{
		}

		// Token: 0x04001545 RID: 5445
		private const string DefaultErrorMessage = "Attempted to insert activity with incorrect properties.";
	}
}
