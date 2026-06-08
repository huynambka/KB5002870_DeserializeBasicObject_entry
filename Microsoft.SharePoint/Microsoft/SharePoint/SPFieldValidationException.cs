using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200139E RID: 5022
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldValidationException : SPException
	{
		// Token: 0x0600C915 RID: 51477 RVA: 0x00506E31 File Offset: 0x00505031
		protected SPFieldValidationException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
		}

		// Token: 0x0600C916 RID: 51478 RVA: 0x00506E3B File Offset: 0x0050503B
		public SPFieldValidationException()
		{
		}

		// Token: 0x0600C917 RID: 51479 RVA: 0x00506E43 File Offset: 0x00505043
		public SPFieldValidationException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C918 RID: 51480 RVA: 0x00506E4C File Offset: 0x0050504C
		public SPFieldValidationException(string message, int errorCode)
			: base(message)
		{
			base.HResult = errorCode;
		}

		// Token: 0x0600C919 RID: 51481 RVA: 0x00506E5C File Offset: 0x0050505C
		public SPFieldValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
