using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001368 RID: 4968
	internal class SPEmailEventProperties : SPEventPropertiesBase
	{
		// Token: 0x0600C64A RID: 50762 RVA: 0x004FD69E File Offset: 0x004FB89E
		internal SPEmailEventProperties(SPList list, SPEmailMessage emailMessage)
			: base(false)
		{
			this.m_List = list;
			this.m_EmailMessage = emailMessage;
			base.EventType = SPEventReceiverType.EmailReceived;
		}

		// Token: 0x17003BDC RID: 15324
		// (get) Token: 0x0600C64B RID: 50763 RVA: 0x004FD6C0 File Offset: 0x004FB8C0
		public SPList List
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x17003BDD RID: 15325
		// (get) Token: 0x0600C64C RID: 50764 RVA: 0x004FD6C8 File Offset: 0x004FB8C8
		public SPEmailMessage EmailMessage
		{
			get
			{
				return this.m_EmailMessage;
			}
		}

		// Token: 0x0600C64D RID: 50765 RVA: 0x004FD6D0 File Offset: 0x004FB8D0
		internal override void MarshalData()
		{
		}

		// Token: 0x0400805A RID: 32858
		private SPList m_List;

		// Token: 0x0400805B RID: 32859
		private SPEmailMessage m_EmailMessage;
	}
}
