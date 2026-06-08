using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002307 RID: 8967
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRibbonPostBackEvent
	{
		// Token: 0x06016034 RID: 90164 RVA: 0x0086AFCD File Offset: 0x008691CD
		public SPRibbonPostBackEvent(string eventId, object[] eventArgs)
		{
			if (string.IsNullOrEmpty(eventId))
			{
				throw new ArgumentNullException("eventId");
			}
			this.m_EventId = eventId;
			this.m_Args = eventArgs;
		}

		// Token: 0x1700690D RID: 26893
		// (get) Token: 0x06016035 RID: 90165 RVA: 0x0086AFF6 File Offset: 0x008691F6
		public string Id
		{
			get
			{
				return this.m_EventId;
			}
		}

		// Token: 0x1700690E RID: 26894
		// (get) Token: 0x06016036 RID: 90166 RVA: 0x0086AFFE File Offset: 0x008691FE
		public object[] Arguments
		{
			get
			{
				return this.m_Args;
			}
		}

		// Token: 0x0400E1DE RID: 57822
		[DataMember(Name = "id", Order = 1)]
		private string m_EventId;

		// Token: 0x0400E1DF RID: 57823
		[DataMember(Name = "args", Order = 2, EmitDefaultValue = false)]
		private object[] m_Args;
	}
}
