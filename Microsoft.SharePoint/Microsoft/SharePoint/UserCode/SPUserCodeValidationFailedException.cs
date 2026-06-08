using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F3C RID: 7996
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeValidationFailedException : SPException
	{
		// Token: 0x06013CC2 RID: 81090 RVA: 0x007ADDB9 File Offset: 0x007ABFB9
		private SPUserCodeValidationFailedException()
		{
		}

		// Token: 0x06013CC3 RID: 81091 RVA: 0x007ADDC1 File Offset: 0x007ABFC1
		public SPUserCodeValidationFailedException(string validationErrorMessage)
			: base(validationErrorMessage)
		{
			this.validationErrorMessage = validationErrorMessage;
		}

		// Token: 0x06013CC4 RID: 81092 RVA: 0x007ADDD1 File Offset: 0x007ABFD1
		public SPUserCodeValidationFailedException(string validationErrorMessage, string validationErrorUrl)
			: base(SPResource.GetString("SolutionValidationFailedException", new object[0]))
		{
			this.validationErrorMessage = validationErrorMessage;
			this.validationErrorUrl = validationErrorUrl;
		}

		// Token: 0x17005F85 RID: 24453
		// (get) Token: 0x06013CC5 RID: 81093 RVA: 0x007ADDF7 File Offset: 0x007ABFF7
		public string ValidationErrorMessage
		{
			get
			{
				return this.validationErrorMessage;
			}
		}

		// Token: 0x17005F86 RID: 24454
		// (get) Token: 0x06013CC6 RID: 81094 RVA: 0x007ADDFF File Offset: 0x007ABFFF
		public string ValidationErrorUrl
		{
			get
			{
				return this.validationErrorUrl;
			}
		}

		// Token: 0x06013CC7 RID: 81095 RVA: 0x007ADE07 File Offset: 0x007AC007
		private SPUserCodeValidationFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.validationErrorMessage = info.GetString("ValidationErrorMessage");
			this.validationErrorUrl = info.GetString("ValidationErrorUrl");
		}

		// Token: 0x06013CC8 RID: 81096 RVA: 0x007ADE41 File Offset: 0x007AC041
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("ValidationErrorMessage", this.ValidationErrorMessage);
			info.AddValue("ValidationErrorUrl", this.ValidationErrorUrl);
		}

		// Token: 0x0400CF44 RID: 53060
		private const string SerializationKeyValidationErrorMessage = "ValidationErrorMessage";

		// Token: 0x0400CF45 RID: 53061
		private const string SerializationKeyValidationErrorUrl = "ValidationErrorUrl";

		// Token: 0x0400CF46 RID: 53062
		private string validationErrorMessage;

		// Token: 0x0400CF47 RID: 53063
		private string validationErrorUrl;
	}
}
