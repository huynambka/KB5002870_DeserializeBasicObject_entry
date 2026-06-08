using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D9 RID: 5081
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureDefinitionMissingException : SPException
	{
		// Token: 0x0600CB09 RID: 51977 RVA: 0x00515216 File Offset: 0x00513416
		public SPFeatureDefinitionMissingException()
		{
		}

		// Token: 0x0600CB0A RID: 51978 RVA: 0x0051521E File Offset: 0x0051341E
		public SPFeatureDefinitionMissingException(string message)
			: base(message)
		{
		}

		// Token: 0x0600CB0B RID: 51979 RVA: 0x00515227 File Offset: 0x00513427
		public SPFeatureDefinitionMissingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600CB0C RID: 51980 RVA: 0x00515231 File Offset: 0x00513431
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFeatureDefinitionMissingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
