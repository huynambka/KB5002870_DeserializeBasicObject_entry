using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002049 RID: 8265
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class AttachmentEnumerator : IEnumerator
	{
		// Token: 0x17006198 RID: 24984
		// (get) Token: 0x06014565 RID: 83301 RVA: 0x007DEB78 File Offset: 0x007DCD78
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x17006199 RID: 24985
		// (get) Token: 0x06014566 RID: 83302 RVA: 0x007DEB80 File Offset: 0x007DCD80
		public SPEmailAttachment Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x06014567 RID: 83303 RVA: 0x007DEB88 File Offset: 0x007DCD88
		internal AttachmentEnumerator(MimePart mimeEntity, Dictionary<string, string> contentIds, bool bodyFound)
		{
			this.m_MimePart = mimeEntity;
			this.m_ContentIds = contentIds;
			this.m_BodyFound = bodyFound;
		}

		// Token: 0x06014568 RID: 83304 RVA: 0x007DEBAC File Offset: 0x007DCDAC
		private SPEmailAttachment GetCurrent()
		{
			if (this.m_InnerEnumerator != null)
			{
				return this.m_InnerEnumerator.Current;
			}
			return new SPEmailAttachment(this.m_Node as MimePart);
		}

		// Token: 0x06014569 RID: 83305 RVA: 0x007DEBD4 File Offset: 0x007DCDD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool MoveNext()
		{
			Header header = this.m_MimePart.Headers.FindFirst(HeaderId.ContentType);
			string text = ((header == null) ? string.Empty : header.Value);
			bool flag = this.m_MimePart.HasChildren && text == "multipart/alternative";
			if (this.m_ContentIds == null && header != null && !flag && text != "multipart/mixed" && text != "multipart/appledouble")
			{
				if (this.m_AtStart && !text.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase))
				{
					SPEmailAttachment spemailAttachment = new SPEmailAttachment(this.m_MimePart);
					if (!string.IsNullOrEmpty(spemailAttachment.FileName))
					{
						this.m_Node = this.m_MimePart;
						this.m_AtStart = false;
						return true;
					}
				}
				else if (text.Equals("multipart/signed", StringComparison.OrdinalIgnoreCase))
				{
					if (this.m_InnerEnumerator == null)
					{
						this.m_InnerEnumerator = new AttachmentEnumerator(this.m_MimePart.FirstChild as MimePart, this.m_ContentIds, this.m_BodyFound);
					}
					return this.m_InnerEnumerator.MoveNext();
				}
				return false;
			}
			if (this.m_InnerEnumerator != null)
			{
				bool flag2 = this.m_InnerEnumerator.MoveNext();
				if (flag2)
				{
					return true;
				}
				this.m_InnerEnumerator = null;
			}
			bool atStart = this.m_AtStart;
			if (this.m_AtStart)
			{
				this.m_Node = (flag ? this.m_MimePart.LastChild : this.m_MimePart.FirstChild);
				this.m_AtStart = false;
				if (this.m_Node == null)
				{
					return false;
				}
			}
			if (!atStart || (this.m_ContentIds == null && this.m_BodyFound && !flag))
			{
				this.m_Node = this.m_Node.NextSibling;
			}
			if (this.m_Node == null)
			{
				return false;
			}
			if (this.m_ContentIds != null)
			{
				Header header2 = (this.m_Node as MimePart).Headers.FindFirst(HeaderId.ContentType);
				if (header2 != null && header2.Value.StartsWith("multipart/") && header2.Value != "multipart/digest")
				{
					this.m_InnerEnumerator = new AttachmentEnumerator(this.m_Node as MimePart, this.m_ContentIds, this.m_BodyFound);
					return this.MoveNext();
				}
				Header header3 = (this.m_Node as MimePart).Headers.FindFirst(HeaderId.ContentId);
				if (header3 == null || !this.m_ContentIds.ContainsKey(header3.Value.ToLower(CultureInfo.InvariantCulture)))
				{
					return this.MoveNext();
				}
			}
			else
			{
				Header header4 = (this.m_Node as MimePart).Headers.FindFirst(HeaderId.ContentType);
				if ((this.m_Node as MimePart).Headers.FindFirst(HeaderId.ContentDisposition) == null && (header4 == null || header4.Value == "text/html"))
				{
					return this.MoveNext();
				}
				if (header4 != null)
				{
					if (header4.Value == "multipart/appledouble" || ((flag || text == "multipart/mixed") && header4.Value == "multipart/mixed"))
					{
						this.m_InnerEnumerator = new AttachmentEnumerator(this.m_Node as MimePart, this.m_ContentIds, false);
						return this.MoveNext();
					}
					if (text == "multipart/appledouble" && header4.Value == "application/applefile")
					{
						return this.MoveNext();
					}
				}
			}
			return true;
		}

		// Token: 0x0601456A RID: 83306 RVA: 0x007DEF16 File Offset: 0x007DD116
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Reset()
		{
			this.m_Node = null;
			this.m_AtStart = true;
			this.m_InnerEnumerator = null;
		}

		// Token: 0x0400D4F7 RID: 54519
		private MimePart m_MimePart;

		// Token: 0x0400D4F8 RID: 54520
		private Dictionary<string, string> m_ContentIds;

		// Token: 0x0400D4F9 RID: 54521
		private MimeNode m_Node;

		// Token: 0x0400D4FA RID: 54522
		private bool m_AtStart = true;

		// Token: 0x0400D4FB RID: 54523
		private AttachmentEnumerator m_InnerEnumerator;

		// Token: 0x0400D4FC RID: 54524
		private bool m_BodyFound;
	}
}
