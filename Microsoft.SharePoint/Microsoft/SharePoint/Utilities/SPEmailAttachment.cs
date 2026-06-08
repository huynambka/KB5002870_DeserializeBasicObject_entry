using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200204A RID: 8266
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEmailAttachment
	{
		// Token: 0x1700619A RID: 24986
		// (get) Token: 0x0601456B RID: 83307 RVA: 0x007DEF2D File Offset: 0x007DD12D
		public string ContentId
		{
			get
			{
				return this.GetHeader(HeaderId.ContentId);
			}
		}

		// Token: 0x1700619B RID: 24987
		// (get) Token: 0x0601456C RID: 83308 RVA: 0x007DEF37 File Offset: 0x007DD137
		public string FileName
		{
			get
			{
				return this.GetFileName(true);
			}
		}

		// Token: 0x1700619C RID: 24988
		// (get) Token: 0x0601456D RID: 83309 RVA: 0x007DEF40 File Offset: 0x007DD140
		internal string FileNameNotDescription
		{
			get
			{
				return this.GetFileName(false);
			}
		}

		// Token: 0x0601456E RID: 83310 RVA: 0x007DEF4C File Offset: 0x007DD14C
		private string GetFileName(bool useContentDescription)
		{
			string text = this.GetHeaderParameter(HeaderId.ContentDisposition, "filename");
			if (string.IsNullOrEmpty(text))
			{
				text = this.GetHeaderParameter(HeaderId.ContentType, "filename");
			}
			if (string.IsNullOrEmpty(text))
			{
				text = this.GetHeaderParameter(HeaderId.ContentType, "name");
			}
			if (useContentDescription && string.IsNullOrEmpty(text))
			{
				text = this.GetHeader(HeaderId.ContentDescription);
			}
			return text;
		}

		// Token: 0x1700619D RID: 24989
		// (get) Token: 0x0601456F RID: 83311 RVA: 0x007DEFA8 File Offset: 0x007DD1A8
		public Stream ContentStream
		{
			get
			{
				return this.m_MimePart.GetContentReadStream();
			}
		}

		// Token: 0x1700619E RID: 24990
		// (get) Token: 0x06014570 RID: 83312 RVA: 0x007DEFB5 File Offset: 0x007DD1B5
		public string ContentType
		{
			get
			{
				return this.GetHeader(HeaderId.ContentType);
			}
		}

		// Token: 0x06014571 RID: 83313 RVA: 0x007DEFC0 File Offset: 0x007DD1C0
		private string GetHeader(HeaderId headerType)
		{
			Header header = this.m_MimePart.Headers.FindFirst(headerType);
			if (header == null)
			{
				return null;
			}
			return header.Value.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x06014572 RID: 83314 RVA: 0x007DEFF4 File Offset: 0x007DD1F4
		private string GetHeaderParameter(HeaderId headerType, string parameterName)
		{
			Header header = this.m_MimePart.Headers.FindFirst(headerType);
			if (header == null)
			{
				return null;
			}
			for (MimeNode mimeNode = header.FirstChild; mimeNode != null; mimeNode = mimeNode.NextSibling)
			{
				MimeParameter mimeParameter = mimeNode as MimeParameter;
				if (mimeParameter != null && mimeParameter.Name == parameterName)
				{
					return mimeParameter.Value;
				}
			}
			return null;
		}

		// Token: 0x06014573 RID: 83315 RVA: 0x007DF04B File Offset: 0x007DD24B
		internal SPEmailAttachment(MimePart mimeEntity)
		{
			this.m_MimePart = mimeEntity;
		}

		// Token: 0x0400D4FD RID: 54525
		private MimePart m_MimePart;
	}
}
