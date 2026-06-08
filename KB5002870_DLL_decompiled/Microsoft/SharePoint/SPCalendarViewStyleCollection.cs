using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCalendarViewStyleCollection : SPBaseCollection
{
	private const string strMonthTemplate = "CalendarViewmonthChrome";

	private const string strWeekGroupTemplate = "CalendarViewweekgroupChrome";

	private SPWeb m_web;

	private SPView m_view;

	private int m_iCount;

	private string m_DefaultStyleTemplate = "CalendarViewmonthChrome";

	private XmlDocument m_xdSchemaXML;

	private XmlNode m_xdStyles;

	private XmlDocument m_xdStyleXML;

	private bool m_bEnbaleDefaults = true;

	private bool m_bInit;

	private bool m_bDefaultSet;

	private bool m_bGroupEnable;

	private SortedList m_sortedList;

	public SPView View => m_view;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			InitViewStylesXML();
			return m_iCount;
		}
	}

	internal override bool IsDirty => false;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public XmlNode CalendarViewStyleXmlNode
	{
		get
		{
			InitViewStylesXML();
			return m_xdStyles;
		}
	}

	public SPCalendarViewStyle DefaultViewStyle
	{
		get
		{
			InitViewStylesXML();
			if (m_sortedList.Count == 0)
			{
				return null;
			}
			return this[m_DefaultStyleTemplate];
		}
	}

	public bool DefaultViewStylesEnabled
	{
		get
		{
			return m_bEnbaleDefaults;
		}
		set
		{
			m_bEnbaleDefaults = value;
			m_bInit = false;
		}
	}

	public SPCalendarViewStyle this[int iIndex]
	{
		get
		{
			InitViewStylesXML();
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (SPCalendarViewStyle)m_sortedList.GetByIndex(iIndex);
		}
	}

	public SPCalendarViewStyle this[string strTemplate]
	{
		get
		{
			InitViewStylesXML();
			for (int i = 0; i < Count; i++)
			{
				SPCalendarViewStyle sPCalendarViewStyle = this[i];
				if (sPCalendarViewStyle.Template == strTemplate)
				{
					return sPCalendarViewStyle;
				}
			}
			throw new ArgumentException();
		}
	}

	public SPCalendarViewStyleCollection(SPWeb web, SPView view, bool groupEnable)
	{
		m_bGroupEnable = groupEnable;
		m_web = web;
		m_view = view;
	}

	[Obsolete("Use SPCalendarViewStyleCollection(SPWeb web, SPView view, bool groupEnabled) instead.")]
	public SPCalendarViewStyleCollection(SPWeb web, SPView view)
	{
		m_web = web;
		m_view = view;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		InitViewStylesXML();
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	private void InitViewStylesXML()
	{
		if (m_bInit)
		{
			return;
		}
		if (m_sortedList == null)
		{
			m_sortedList = new SortedList();
		}
		else
		{
			m_sortedList.Clear();
		}
		if (m_view != null)
		{
			string schemaXml = m_view.SchemaXml;
			m_xdSchemaXML = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xdSchemaXML.Load(xmlTextReader);
			}
			XmlNodeList childNodes = m_xdSchemaXML.DocumentElement.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == "CalendarViewStyles")
				{
					m_xdStyles = childNodes.Item(i);
				}
			}
		}
		if (m_bEnbaleDefaults)
		{
			int num = (m_bGroupEnable ? 5 : 3);
			m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewMonth"), "month", "CalendarViewmonthChrome", bDefault: false, num, SPResource.GetString("ViewMonthAK"), "month.gif", 16, 15));
			num--;
			m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewWeek"), "week", "CalendarViewweekChrome", bDefault: false, num, SPResource.GetString("ViewWeekAK"), "week.gif", 16, 15));
			num--;
			m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewDay"), "day", "CalendarViewdayChrome", bDefault: false, num, SPResource.GetString("ViewDayAK"), "day.gif", 16, 15));
			num--;
			if (m_bGroupEnable)
			{
				m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewWeekGroup"), "weekgroup", "CalendarViewweekgroupChrome", bDefault: false, num, "", "week.gif", 16, 15));
				num--;
				m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewDayGroup"), "daygroup", "CalendarViewdaygroupChrome", bDefault: false, num, "", "day.gif", 16, 15));
				num--;
			}
		}
		GetCustomCalendarViewStyles();
		m_iCount = m_sortedList.Count;
		m_bInit = true;
		SetDefaultStyleFromExistingView();
	}

	public SPCalendarViewStyle CalendarViewStyleByName(string strDisplayName)
	{
		InitViewStylesXML();
		for (int i = 0; i < Count; i++)
		{
			SPCalendarViewStyle sPCalendarViewStyle = this[i];
			if (sPCalendarViewStyle.Title == strDisplayName)
			{
				return sPCalendarViewStyle;
			}
		}
		throw new ArgumentException();
	}

	public SPCalendarViewStyle CalendarViewStyleByType(string strTypeName)
	{
		InitViewStylesXML();
		for (int i = 0; i < Count; i++)
		{
			SPCalendarViewStyle sPCalendarViewStyle = this[i];
			if (sPCalendarViewStyle.Type == strTypeName)
			{
				return sPCalendarViewStyle;
			}
		}
		throw new ArgumentException();
	}

	private void GetCustomCalendarViewStyles()
	{
		if (m_web == null || m_view == null)
		{
			return;
		}
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPCustomViewElement> list = availableProvider.QueryForCalendarViews(m_web, m_view.Views.List.BaseTemplate.ToString(), m_view.Type);
		foreach (SPCustomViewElement item in list)
		{
			if (!string.IsNullOrEmpty(item.Title) && !string.IsNullOrEmpty(item.Type))
			{
				SPCalendarViewStyle sPCalendarViewStyle = new SPCalendarViewStyle(this, item.Title, item.Type, item.ViewChromeTemplateId, bDefault: false, item.Sequence, item.AccessKey, item.ImageName, item.ImageWidth, item.ImageHeight);
				m_sortedList.Add(sPCalendarViewStyle.Sequence, sPCalendarViewStyle);
			}
		}
	}

	private void SetDefaultStyleFromExistingView()
	{
		if (m_bDefaultSet)
		{
			return;
		}
		SPCalendarViewStyle sPCalendarViewStyle = null;
		if (m_xdStyles != null)
		{
			string s = SPHttpUtility.HtmlDecode(m_xdStyles.OuterXml);
			m_xdStyleXML = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xdStyleXML.Load(xmlTextReader);
			}
			m_xdStyles = m_xdStyleXML.DocumentElement;
			if (m_xdStyles != null && m_xdStyles.HasChildNodes)
			{
				XmlNodeList childNodes = m_xdStyles.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					if (!(childNodes.Item(i).Name == "CalendarViewStyle"))
					{
						continue;
					}
					sPCalendarViewStyle = new SPCalendarViewStyle(this, i);
					if (sPCalendarViewStyle.Default)
					{
						sPCalendarViewStyle = this[sPCalendarViewStyle.Template];
						if (sPCalendarViewStyle == null || (!m_bGroupEnable && (sPCalendarViewStyle.Type == "daygroup" || sPCalendarViewStyle.Type == "weekgroup")))
						{
							break;
						}
						if (sPCalendarViewStyle != null)
						{
							sPCalendarViewStyle.Default = true;
							m_sortedList[sPCalendarViewStyle.Sequence] = sPCalendarViewStyle;
							m_DefaultStyleTemplate = sPCalendarViewStyle.Template;
							m_bDefaultSet = true;
						}
					}
				}
			}
		}
		if (!m_bDefaultSet)
		{
			if (m_bGroupEnable)
			{
				m_DefaultStyleTemplate = "CalendarViewweekgroupChrome";
			}
			else
			{
				m_DefaultStyleTemplate = "CalendarViewmonthChrome";
			}
			sPCalendarViewStyle = this[m_DefaultStyleTemplate];
			if (sPCalendarViewStyle != null)
			{
				sPCalendarViewStyle.Default = true;
				m_sortedList[sPCalendarViewStyle.Sequence] = sPCalendarViewStyle;
			}
		}
		m_bDefaultSet = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPCalendarViewStyle[] array, int index)
	{
		if (array == null)
		{
			new ArgumentNullException();
		}
		if (index < 0)
		{
			new ArgumentOutOfRangeException();
		}
		InitViewStylesXML();
		if (m_sortedList.Count + index > array.Length)
		{
			new ArgumentException();
		}
		foreach (object value in m_sortedList.Values)
		{
			array[index] = (SPCalendarViewStyle)value;
			index++;
		}
	}
}
