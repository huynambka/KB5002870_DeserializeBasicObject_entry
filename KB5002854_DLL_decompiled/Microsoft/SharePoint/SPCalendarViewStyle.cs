using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCalendarViewStyle : IComparable<SPCalendarViewStyle>
{
	private const string strDefault = "Default";

	private const string strSequence = "Sequence";

	private const string strAccessKey = "AccessKey";

	private const string strImageName = "ImageName";

	private const string strImageWidth = "ImageWidth";

	private const string strImageHeight = "ImageHeight";

	private SPCalendarViewStyleCollection m_CalViewStyles;

	private XmlNode m_node;

	private string m_strDisplayName;

	private string m_strTemplate;

	private string m_strType;

	private bool m_bDefault;

	private bool m_bInitDefault;

	private int m_iSequence;

	private string m_strAccessKey;

	private string m_strImageName;

	private int m_iImageWidth;

	private int m_iImageHeight;

	internal SPCalendarViewStyleCollection ViewStyles => m_CalViewStyles;

	public string Title
	{
		get
		{
			if (m_strDisplayName == null && m_node != null)
			{
				m_strDisplayName = SPGlobal.GetNamedStringItem(m_node, "Title");
			}
			return m_strDisplayName;
		}
	}

	public string Template
	{
		get
		{
			if (m_strTemplate == null && m_node != null)
			{
				m_strTemplate = SPGlobal.GetNamedStringItem(m_node, "Template");
			}
			return m_strTemplate;
		}
	}

	public string Type
	{
		get
		{
			if (m_strType == null && m_node != null)
			{
				m_strTemplate = SPGlobal.GetNamedStringItem(m_node, "Type");
			}
			return m_strType;
		}
	}

	public bool Default
	{
		get
		{
			if (!m_bInitDefault && m_node != null)
			{
				m_bDefault = SPGlobal.GetNamedBoolItem(m_node, "Default");
				m_bInitDefault = true;
			}
			return m_bDefault;
		}
		set
		{
			m_bDefault = value;
			m_bInitDefault = true;
		}
	}

	public int Sequence
	{
		get
		{
			if (m_iSequence == 0 && m_node != null)
			{
				SPGlobal.GetNamedIntItem(m_node, "Sequence", out m_iSequence);
			}
			return m_iSequence;
		}
	}

	public string AccessKey
	{
		get
		{
			if (m_strAccessKey == null && m_node != null)
			{
				m_strAccessKey = SPGlobal.GetNamedStringItem(m_node, "AccessKey");
			}
			return m_strAccessKey;
		}
		set
		{
			m_strAccessKey = value;
		}
	}

	public string ImageName
	{
		get
		{
			if (m_strImageName == null && m_node != null)
			{
				m_strImageName = SPGlobal.GetNamedStringItem(m_node, "ImageName");
			}
			return m_strImageName;
		}
		set
		{
			m_strImageName = value;
		}
	}

	public int ImageHeight
	{
		get
		{
			if (m_iImageHeight == 0 && m_node != null)
			{
				SPGlobal.GetNamedIntItem(m_node, "ImageHeight", out m_iImageHeight);
			}
			if (m_iImageHeight != -1)
			{
				return m_iImageHeight;
			}
			return 0;
		}
		set
		{
			m_iImageHeight = value;
		}
	}

	public int ImageWidth
	{
		get
		{
			if (m_iImageWidth == 0 && m_node != null)
			{
				SPGlobal.GetNamedIntItem(m_node, "ImageWidth", out m_iImageWidth);
			}
			if (m_iImageWidth != -1)
			{
				return m_iImageWidth;
			}
			return 0;
		}
		set
		{
			m_iImageWidth = value;
		}
	}

	internal SPCalendarViewStyle(SPCalendarViewStyleCollection viewstyles, int iIndex)
	{
		m_CalViewStyles = viewstyles;
		m_node = m_CalViewStyles.CalendarViewStyleXmlNode.ChildNodes.Item(iIndex);
	}

	internal SPCalendarViewStyle(SPCalendarViewStyleCollection viewstyles, string strDisplayName, string strType, string strTemplate, bool bDefault, int iSequence, string strAccessKey, string strImageName, int iImageWidth, int iImageHeight)
	{
		m_CalViewStyles = viewstyles;
		m_strDisplayName = strDisplayName;
		m_strTemplate = strTemplate;
		m_strType = strType;
		m_bDefault = bDefault;
		m_iSequence = iSequence;
		m_strAccessKey = strAccessKey;
		m_strImageName = strImageName;
		m_iImageWidth = iImageWidth;
		m_iImageHeight = iImageHeight;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int CompareTo(SPCalendarViewStyle otherViewStyle)
	{
		if (otherViewStyle == null)
		{
			return -1;
		}
		return Sequence - otherViewStyle.Sequence;
	}
}
