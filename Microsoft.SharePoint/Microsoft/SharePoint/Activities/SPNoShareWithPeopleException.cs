using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000257 RID: 599
	internal class SPNoShareWithPeopleException : SPException
	{
		// Token: 0x06001ED8 RID: 7896 RVA: 0x001D1E17 File Offset: 0x001D0017
		internal SPNoShareWithPeopleException()
			: this("Attempted to insert Share activity without ShareWithPeople.")
		{
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x001D1E24 File Offset: 0x001D0024
		internal SPNoShareWithPeopleException(string message)
			: base(message)
		{
		}

		// Token: 0x04001544 RID: 5444
		private const string DefaultErrorMessage = "Attempted to insert Share activity without ShareWithPeople.";
	}
}
