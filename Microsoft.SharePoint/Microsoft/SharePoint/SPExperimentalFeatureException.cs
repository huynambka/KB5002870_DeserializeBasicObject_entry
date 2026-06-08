using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001397 RID: 5015
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPExperimentalFeatureException : SPException
	{
		// Token: 0x0600C8F6 RID: 51446 RVA: 0x00506ABA File Offset: 0x00504CBA
		public SPExperimentalFeatureException(string strMessage)
			: base(strMessage)
		{
		}

		// Token: 0x0600C8F7 RID: 51447 RVA: 0x00506AC3 File Offset: 0x00504CC3
		public SPExperimentalFeatureException()
			: this(SPResource.GetString("SPExperimentalFeatureExceptionMessage", new object[0]))
		{
		}

		// Token: 0x0600C8F8 RID: 51448 RVA: 0x00506ADB File Offset: 0x00504CDB
		public SPExperimentalFeatureException(string strMessage, Exception innerEx)
			: base(strMessage, innerEx)
		{
		}

		// Token: 0x0600C8F9 RID: 51449 RVA: 0x00506AE5 File Offset: 0x00504CE5
		private SPExperimentalFeatureException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}
	}
}
