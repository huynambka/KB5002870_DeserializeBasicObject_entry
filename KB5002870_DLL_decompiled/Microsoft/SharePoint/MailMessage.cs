using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class MailMessage
{
	private struct MailDetails
	{
		public string strFrom;

		public string strTo;

		public string strSubject;

		public string strHTMLBody;

		public string strContentType;

		public SPMailPriority mp;
	}

	private MailDetails m_md;

	private bool m_fReset;

	private bool m_fAppendHtmlTag;

	private bool m_fHtmlEncode;

	private bool m_fAppendEmailFooter;

	private SPWeb m_web;

	public SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	public virtual string To
	{
		set
		{
			m_md.strTo = value;
			m_fReset = true;
		}
	}

	public bool AppendHtmlTag
	{
		get
		{
			return m_fAppendHtmlTag;
		}
		set
		{
			m_fAppendHtmlTag = value;
		}
	}

	public bool AppendEmailFooter
	{
		get
		{
			return m_fAppendEmailFooter;
		}
		set
		{
			m_fAppendEmailFooter = value;
		}
	}

	public virtual string From
	{
		set
		{
			m_md.strFrom = value;
			m_fReset = true;
		}
	}

	public virtual string Subject
	{
		set
		{
			m_md.strSubject = value;
			m_fReset = true;
		}
	}

	internal SPMailPriority Priority
	{
		set
		{
			m_md.mp = value;
			m_fReset = true;
		}
	}

	public virtual string ContentType
	{
		set
		{
			m_md.strContentType = value;
			m_fReset = true;
		}
	}

	public virtual string Body
	{
		set
		{
			if (string.Compare(m_md.strContentType, "text/html", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				string text = ((!m_fHtmlEncode) ? value : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value));
				HttpContext current = HttpContext.Current;
				SPWeb sPWeb = ((current == null) ? Web : SPControl.GetContextWeb(current));
				if (((ushort)sPWeb.Language & 0x3FF) == 1 || (ushort)sPWeb.Language == 1037)
				{
					text = "<DIV dir=rtl>" + text + "</DIV>";
				}
				if (!m_fAppendHtmlTag)
				{
					m_md.strHTMLBody = text;
				}
				else
				{
					m_md.strHTMLBody = "<HTML><HEAD><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html\"></HEAD><BODY>" + text + "</BODY></HTML>";
				}
				m_fReset = true;
			}
			else
			{
				m_md.strHTMLBody = value;
			}
		}
	}

	public bool FSend()
	{
		bool result = false;
		if (!m_fReset)
		{
			return false;
		}
		try
		{
			HttpContext current = HttpContext.Current;
			SPSite sPSite;
			SPWeb sPWeb;
			if (current != null)
			{
				sPSite = SPControl.GetContextSite(current);
				sPWeb = SPControl.GetContextWeb(current);
			}
			else
			{
				sPSite = Web.Site;
				sPWeb = Web;
			}
			string serverRelativeUrl = sPWeb.ServerRelativeUrl;
			serverRelativeUrl = SPUtility.GetFullUrl(sPWeb.Site, serverRelativeUrl);
			string[] ppsaOtherHeaderNames = null;
			string[] ppsaOtherHeaderValues = null;
			if (m_md.mp != SPMailPriority.Normal)
			{
				ppsaOtherHeaderNames = new string[1] { "Importance" };
				ppsaOtherHeaderValues = new string[1] { (m_md.mp == SPMailPriority.High) ? "high" : "low" };
			}
			sPSite.Request.SendMail(serverRelativeUrl, m_md.strFrom, m_md.strTo, m_md.strSubject, m_md.strContentType, null, null, ref ppsaOtherHeaderNames, ref ppsaOtherHeaderValues, m_fAppendEmailFooter, m_md.strHTMLBody);
			result = true;
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS7946.Send(ex.Message);
		}
		m_fReset = false;
		return result;
	}

	public MailMessage(bool fAppendHtmlTag, bool fHtmlEncode)
	{
		Initialize(fAppendHtmlTag, fHtmlEncode);
	}

	public MailMessage(bool fAppendHtmlTag)
	{
		Initialize(fAppendHtmlTag, fHtmlEncode: true);
	}

	private void Initialize(bool fAppendHtmlTag, bool fHtmlEncode)
	{
		m_md = default(MailDetails);
		m_md.mp = SPMailPriority.Normal;
		m_fAppendHtmlTag = fAppendHtmlTag;
		m_fHtmlEncode = fHtmlEncode;
		Reset();
	}

	public MailMessage()
	{
		Initialize(fAppendHtmlTag: false, fHtmlEncode: true);
	}

	public void Reset()
	{
		m_fReset = true;
		m_md.strTo = null;
		m_md.strFrom = null;
		m_md.strHTMLBody = null;
		m_md.strSubject = null;
		m_md.strContentType = "text/html";
	}
}
