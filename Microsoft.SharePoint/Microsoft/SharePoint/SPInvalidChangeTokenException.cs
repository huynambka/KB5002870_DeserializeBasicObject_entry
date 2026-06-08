using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001395 RID: 5013
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPInvalidChangeTokenException : SPException
	{
		// Token: 0x0600C8F1 RID: 51441 RVA: 0x00506A7F File Offset: 0x00504C7F
		internal SPInvalidChangeTokenException(string strMessage, int errorCode, long minNumber)
			: base(strMessage, errorCode)
		{
			this.m_minNumber = minNumber;
		}

		// Token: 0x0600C8F2 RID: 51442 RVA: 0x00506A90 File Offset: 0x00504C90
		private SPInvalidChangeTokenException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17003CD6 RID: 15574
		// (get) Token: 0x0600C8F3 RID: 51443 RVA: 0x00506A9A File Offset: 0x00504C9A
		public long MinimumChangeNumber
		{
			get
			{
				return this.m_minNumber;
			}
		}

		// Token: 0x040081DA RID: 33242
		private long m_minNumber;
	}
}
