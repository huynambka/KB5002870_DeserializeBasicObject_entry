using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002048 RID: 8264
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPEmailAttachmentCollection : IEnumerable
	{
		// Token: 0x06014563 RID: 83299 RVA: 0x007DEB42 File Offset: 0x007DCD42
		internal SPEmailAttachmentCollection(MimePart mimeEntity, Dictionary<string, string> contentIds, bool bodyFound)
		{
			this.m_MimePart = mimeEntity;
			this.m_ContentIds = contentIds;
			this.m_BodyFound = bodyFound;
		}

		// Token: 0x06014564 RID: 83300 RVA: 0x007DEB5F File Offset: 0x007DCD5F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return new AttachmentEnumerator(this.m_MimePart, this.m_ContentIds, this.m_BodyFound);
		}

		// Token: 0x0400D4F4 RID: 54516
		private MimePart m_MimePart;

		// Token: 0x0400D4F5 RID: 54517
		private Dictionary<string, string> m_ContentIds;

		// Token: 0x0400D4F6 RID: 54518
		private bool m_BodyFound;
	}
}
