using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x0200153D RID: 5437
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class EmbeddedAttachment
	{
		// Token: 0x17004456 RID: 17494
		// (get) Token: 0x0600DE70 RID: 56944 RVA: 0x00578BA0 File Offset: 0x00576DA0
		// (set) Token: 0x0600DE71 RID: 56945 RVA: 0x00578BA8 File Offset: 0x00576DA8
		internal Stream ContentStream { get; set; }

		// Token: 0x17004457 RID: 17495
		// (get) Token: 0x0600DE72 RID: 56946 RVA: 0x00578BB1 File Offset: 0x00576DB1
		// (set) Token: 0x0600DE73 RID: 56947 RVA: 0x00578BB9 File Offset: 0x00576DB9
		internal string ContentId { get; set; }

		// Token: 0x17004458 RID: 17496
		// (get) Token: 0x0600DE74 RID: 56948 RVA: 0x00578BC2 File Offset: 0x00576DC2
		// (set) Token: 0x0600DE75 RID: 56949 RVA: 0x00578BCA File Offset: 0x00576DCA
		internal string ContentType { get; set; }

		// Token: 0x0600DE76 RID: 56950 RVA: 0x00578BD3 File Offset: 0x00576DD3
		internal EmbeddedAttachment(Stream contentStream, string contentId, string contentType)
		{
			this.ContentStream = contentStream;
			this.ContentId = contentId;
			this.ContentType = contentType;
		}
	}
}
