using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020011CE RID: 4558
	internal class MailMessage
	{
		// Token: 0x170036DE RID: 14046
		// (get) Token: 0x0600B63A RID: 46650 RVA: 0x0049299C File Offset: 0x00490B9C
		// (set) Token: 0x0600B63B RID: 46651 RVA: 0x004929A4 File Offset: 0x00490BA4
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x170036DF RID: 14047
		// (set) Token: 0x0600B63C RID: 46652 RVA: 0x004929AD File Offset: 0x00490BAD
		public virtual string To
		{
			set
			{
				this.m_md.strTo = value;
				this.m_fReset = true;
			}
		}

		// Token: 0x170036E0 RID: 14048
		// (get) Token: 0x0600B63D RID: 46653 RVA: 0x004929C2 File Offset: 0x00490BC2
		// (set) Token: 0x0600B63E RID: 46654 RVA: 0x004929CA File Offset: 0x00490BCA
		public bool AppendHtmlTag
		{
			get
			{
				return this.m_fAppendHtmlTag;
			}
			set
			{
				this.m_fAppendHtmlTag = value;
			}
		}

		// Token: 0x170036E1 RID: 14049
		// (get) Token: 0x0600B63F RID: 46655 RVA: 0x004929D3 File Offset: 0x00490BD3
		// (set) Token: 0x0600B640 RID: 46656 RVA: 0x004929DB File Offset: 0x00490BDB
		public bool AppendEmailFooter
		{
			get
			{
				return this.m_fAppendEmailFooter;
			}
			set
			{
				this.m_fAppendEmailFooter = value;
			}
		}

		// Token: 0x170036E2 RID: 14050
		// (set) Token: 0x0600B641 RID: 46657 RVA: 0x004929E4 File Offset: 0x00490BE4
		public virtual string From
		{
			set
			{
				this.m_md.strFrom = value;
				this.m_fReset = true;
			}
		}

		// Token: 0x170036E3 RID: 14051
		// (set) Token: 0x0600B642 RID: 46658 RVA: 0x004929F9 File Offset: 0x00490BF9
		public virtual string Subject
		{
			set
			{
				this.m_md.strSubject = value;
				this.m_fReset = true;
			}
		}

		// Token: 0x170036E4 RID: 14052
		// (set) Token: 0x0600B643 RID: 46659 RVA: 0x00492A0E File Offset: 0x00490C0E
		internal SPMailPriority Priority
		{
			set
			{
				this.m_md.mp = value;
				this.m_fReset = true;
			}
		}

		// Token: 0x170036E5 RID: 14053
		// (set) Token: 0x0600B644 RID: 46660 RVA: 0x00492A23 File Offset: 0x00490C23
		public virtual string ContentType
		{
			set
			{
				this.m_md.strContentType = value;
				this.m_fReset = true;
			}
		}

		// Token: 0x170036E6 RID: 14054
		// (set) Token: 0x0600B645 RID: 46661 RVA: 0x00492A38 File Offset: 0x00490C38
		public virtual string Body
		{
			set
			{
				if (string.Compare(this.m_md.strContentType, "text/html", true, CultureInfo.InvariantCulture) == 0)
				{
					string text;
					if (this.m_fHtmlEncode)
					{
						text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
					}
					else
					{
						text = value;
					}
					HttpContext httpContext = HttpContext.Current;
					SPWeb spweb;
					if (httpContext != null)
					{
						spweb = SPControl.GetContextWeb(httpContext);
					}
					else
					{
						spweb = this.Web;
					}
					if (((ushort)spweb.Language & 1023) == 1 || (ushort)spweb.Language == 1037)
					{
						text = "<DIV dir=rtl>" + text + "</DIV>";
					}
					if (!this.m_fAppendHtmlTag)
					{
						this.m_md.strHTMLBody = text;
					}
					else
					{
						this.m_md.strHTMLBody = "<HTML><HEAD><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html\"></HEAD><BODY>" + text + "</BODY></HTML>";
					}
					this.m_fReset = true;
					return;
				}
				this.m_md.strHTMLBody = value;
			}
		}

		// Token: 0x0600B646 RID: 46662 RVA: 0x00492B08 File Offset: 0x00490D08
		public bool FSend()
		{
			bool flag = false;
			if (!this.m_fReset)
			{
				return false;
			}
			try
			{
				HttpContext httpContext = HttpContext.Current;
				SPSite spsite;
				SPWeb spweb;
				if (httpContext != null)
				{
					spsite = SPControl.GetContextSite(httpContext);
					spweb = SPControl.GetContextWeb(httpContext);
				}
				else
				{
					spsite = this.Web.Site;
					spweb = this.Web;
				}
				string text = spweb.ServerRelativeUrl;
				text = SPUtility.GetFullUrl(spweb.Site, text);
				string[] array = null;
				string[] array2 = null;
				if (this.m_md.mp != SPMailPriority.Normal)
				{
					array = new string[] { "Importance" };
					array2 = new string[] { (this.m_md.mp == SPMailPriority.High) ? "high" : "low" };
				}
				spsite.Request.SendMail(text, this.m_md.strFrom, this.m_md.strTo, this.m_md.strSubject, this.m_md.strContentType, null, null, ref array, ref array2, this.m_fAppendEmailFooter, this.m_md.strHTMLBody);
				flag = true;
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS7946.Send(ex.Message);
			}
			this.m_fReset = false;
			return flag;
		}

		// Token: 0x0600B647 RID: 46663 RVA: 0x00492C30 File Offset: 0x00490E30
		public MailMessage(bool fAppendHtmlTag, bool fHtmlEncode)
		{
			this.Initialize(fAppendHtmlTag, fHtmlEncode);
		}

		// Token: 0x0600B648 RID: 46664 RVA: 0x00492C40 File Offset: 0x00490E40
		public MailMessage(bool fAppendHtmlTag)
		{
			this.Initialize(fAppendHtmlTag, true);
		}

		// Token: 0x0600B649 RID: 46665 RVA: 0x00492C50 File Offset: 0x00490E50
		private void Initialize(bool fAppendHtmlTag, bool fHtmlEncode)
		{
			this.m_md = default(MailMessage.MailDetails);
			this.m_md.mp = SPMailPriority.Normal;
			this.m_fAppendHtmlTag = fAppendHtmlTag;
			this.m_fHtmlEncode = fHtmlEncode;
			this.Reset();
		}

		// Token: 0x0600B64A RID: 46666 RVA: 0x00492C7E File Offset: 0x00490E7E
		public MailMessage()
		{
			this.Initialize(false, true);
		}

		// Token: 0x0600B64B RID: 46667 RVA: 0x00492C90 File Offset: 0x00490E90
		public void Reset()
		{
			this.m_fReset = true;
			this.m_md.strTo = null;
			this.m_md.strFrom = null;
			this.m_md.strHTMLBody = null;
			this.m_md.strSubject = null;
			this.m_md.strContentType = "text/html";
		}

		// Token: 0x04006AFE RID: 27390
		private MailMessage.MailDetails m_md;

		// Token: 0x04006AFF RID: 27391
		private bool m_fReset;

		// Token: 0x04006B00 RID: 27392
		private bool m_fAppendHtmlTag;

		// Token: 0x04006B01 RID: 27393
		private bool m_fHtmlEncode;

		// Token: 0x04006B02 RID: 27394
		private bool m_fAppendEmailFooter;

		// Token: 0x04006B03 RID: 27395
		private SPWeb m_web;

		// Token: 0x020011CF RID: 4559
		private struct MailDetails
		{
			// Token: 0x04006B04 RID: 27396
			public string strFrom;

			// Token: 0x04006B05 RID: 27397
			public string strTo;

			// Token: 0x04006B06 RID: 27398
			public string strSubject;

			// Token: 0x04006B07 RID: 27399
			public string strHTMLBody;

			// Token: 0x04006B08 RID: 27400
			public string strContentType;

			// Token: 0x04006B09 RID: 27401
			public SPMailPriority mp;
		}
	}
}
