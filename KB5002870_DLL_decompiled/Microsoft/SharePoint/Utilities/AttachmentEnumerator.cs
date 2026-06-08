using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AttachmentEnumerator : IEnumerator
{
	private MimePart m_MimePart;

	private Dictionary<string, string> m_ContentIds;

	private MimeNode m_Node;

	private bool m_AtStart = true;

	private AttachmentEnumerator m_InnerEnumerator;

	private bool m_BodyFound;

	object IEnumerator.Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return GetCurrent();
		}
	}

	public SPEmailAttachment Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return GetCurrent();
		}
	}

	internal AttachmentEnumerator(MimePart mimeEntity, Dictionary<string, string> contentIds, bool bodyFound)
	{
		m_MimePart = mimeEntity;
		m_ContentIds = contentIds;
		m_BodyFound = bodyFound;
	}

	private SPEmailAttachment GetCurrent()
	{
		if (m_InnerEnumerator != null)
		{
			return m_InnerEnumerator.Current;
		}
		MimeNode node = m_Node;
		return new SPEmailAttachment((MimePart)(object)((node is MimePart) ? node : null));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool MoveNext()
	{
		Header val = m_MimePart.Headers.FindFirst((HeaderId)66);
		string text = ((val == null) ? string.Empty : val.Value);
		bool flag = ((MimeNode)m_MimePart).HasChildren && text == "multipart/alternative";
		if (m_ContentIds == null && val != null && !flag && text != "multipart/mixed" && text != "multipart/appledouble")
		{
			if (m_AtStart && !text.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase))
			{
				SPEmailAttachment sPEmailAttachment = new SPEmailAttachment(m_MimePart);
				if (!string.IsNullOrEmpty(sPEmailAttachment.FileName))
				{
					m_Node = (MimeNode)(object)m_MimePart;
					m_AtStart = false;
					return true;
				}
			}
			else if (text.Equals("multipart/signed", StringComparison.OrdinalIgnoreCase))
			{
				if (m_InnerEnumerator == null)
				{
					ref AttachmentEnumerator innerEnumerator = ref m_InnerEnumerator;
					MimeNode firstChild = ((MimeNode)m_MimePart).FirstChild;
					innerEnumerator = new AttachmentEnumerator((MimePart)(object)((firstChild is MimePart) ? firstChild : null), m_ContentIds, m_BodyFound);
				}
				return m_InnerEnumerator.MoveNext();
			}
			return false;
		}
		if (m_InnerEnumerator != null)
		{
			if (m_InnerEnumerator.MoveNext())
			{
				return true;
			}
			m_InnerEnumerator = null;
		}
		bool atStart = m_AtStart;
		if (m_AtStart)
		{
			m_Node = (flag ? ((MimeNode)m_MimePart).LastChild : ((MimeNode)m_MimePart).FirstChild);
			m_AtStart = false;
			if (m_Node == null)
			{
				return false;
			}
		}
		if (!atStart || (m_ContentIds == null && m_BodyFound && !flag))
		{
			m_Node = m_Node.NextSibling;
		}
		if (m_Node == null)
		{
			return false;
		}
		if (m_ContentIds != null)
		{
			MimeNode node = m_Node;
			Header val2 = ((MimePart)((node is MimePart) ? node : null)).Headers.FindFirst((HeaderId)66);
			if (val2 != null && val2.Value.StartsWith("multipart/") && val2.Value != "multipart/digest")
			{
				ref AttachmentEnumerator innerEnumerator2 = ref m_InnerEnumerator;
				MimeNode node2 = m_Node;
				innerEnumerator2 = new AttachmentEnumerator((MimePart)(object)((node2 is MimePart) ? node2 : null), m_ContentIds, m_BodyFound);
				return MoveNext();
			}
			MimeNode node3 = m_Node;
			Header val3 = ((MimePart)((node3 is MimePart) ? node3 : null)).Headers.FindFirst((HeaderId)61);
			if (val3 == null || !m_ContentIds.ContainsKey(val3.Value.ToLower(CultureInfo.InvariantCulture)))
			{
				return MoveNext();
			}
		}
		else
		{
			MimeNode node4 = m_Node;
			Header val4 = ((MimePart)((node4 is MimePart) ? node4 : null)).Headers.FindFirst((HeaderId)66);
			MimeNode node5 = m_Node;
			Header val5 = ((MimePart)((node5 is MimePart) ? node5 : null)).Headers.FindFirst((HeaderId)60);
			if (val5 == null && (val4 == null || val4.Value == "text/html"))
			{
				return MoveNext();
			}
			if (val4 != null)
			{
				if (val4.Value == "multipart/appledouble" || ((flag || text == "multipart/mixed") && val4.Value == "multipart/mixed"))
				{
					ref AttachmentEnumerator innerEnumerator3 = ref m_InnerEnumerator;
					MimeNode node6 = m_Node;
					innerEnumerator3 = new AttachmentEnumerator((MimePart)(object)((node6 is MimePart) ? node6 : null), m_ContentIds, bodyFound: false);
					return MoveNext();
				}
				if (text == "multipart/appledouble" && val4.Value == "application/applefile")
				{
					return MoveNext();
				}
			}
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Reset()
	{
		m_Node = null;
		m_AtStart = true;
		m_InnerEnumerator = null;
	}
}
