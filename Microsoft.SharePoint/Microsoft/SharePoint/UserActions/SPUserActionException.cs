using System;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F23 RID: 7971
	internal class SPUserActionException : Exception
	{
		// Token: 0x17005F61 RID: 24417
		// (get) Token: 0x06013C24 RID: 80932 RVA: 0x007AA287 File Offset: 0x007A8487
		// (set) Token: 0x06013C25 RID: 80933 RVA: 0x007AA28F File Offset: 0x007A848F
		internal SPUserActionErrorCode ErrorCode { get; private set; }

		// Token: 0x06013C26 RID: 80934 RVA: 0x007AA298 File Offset: 0x007A8498
		internal SPUserActionException(string message, SPUserActionErrorCode errorCode)
			: base(message)
		{
			this.ErrorCode = errorCode;
		}
	}
}
