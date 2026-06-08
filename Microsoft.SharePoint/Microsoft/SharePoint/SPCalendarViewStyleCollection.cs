using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B8 RID: 4792
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCalendarViewStyleCollection : SPBaseCollection
	{
		// Token: 0x0600BDB3 RID: 48563 RVA: 0x004CD9D2 File Offset: 0x004CBBD2
		public SPCalendarViewStyleCollection(SPWeb web, SPView view, bool groupEnable)
		{
			this.m_bGroupEnable = groupEnable;
			this.m_web = web;
			this.m_view = view;
		}

		// Token: 0x0600BDB4 RID: 48564 RVA: 0x004CDA01 File Offset: 0x004CBC01
		[Obsolete("Use SPCalendarViewStyleCollection(SPWeb web, SPView view, bool groupEnabled) instead.")]
		public SPCalendarViewStyleCollection(SPWeb web, SPView view)
		{
			this.m_web = web;
			this.m_view = view;
		}

		// Token: 0x170038A5 RID: 14501
		// (get) Token: 0x0600BDB5 RID: 48565 RVA: 0x004CDA29 File Offset: 0x004CBC29
		public SPView View
		{
			get
			{
				return this.m_view;
			}
		}

		// Token: 0x170038A6 RID: 14502
		// (get) Token: 0x0600BDB6 RID: 48566 RVA: 0x004CDA31 File Offset: 0x004CBC31
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.InitViewStylesXML();
				return this.m_iCount;
			}
		}

		// Token: 0x170038A7 RID: 14503
		// (get) Token: 0x0600BDB7 RID: 48567 RVA: 0x004CDA3F File Offset: 0x004CBC3F
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600BDB8 RID: 48568 RVA: 0x004CDA42 File Offset: 0x004CBC42
		internal override object ItemAtIndex(int iIndex)
		{
			this.InitViewStylesXML();
			return this[iIndex];
		}

		// Token: 0x0600BDB9 RID: 48569 RVA: 0x004CDA51 File Offset: 0x004CBC51
		internal override void Undirty()
		{
		}

		// Token: 0x170038A8 RID: 14504
		// (get) Token: 0x0600BDBA RID: 48570 RVA: 0x004CDA53 File Offset: 0x004CBC53
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public XmlNode CalendarViewStyleXmlNode
		{
			get
			{
				this.InitViewStylesXML();
				return this.m_xdStyles;
			}
		}

		// Token: 0x170038A9 RID: 14505
		// (get) Token: 0x0600BDBB RID: 48571 RVA: 0x004CDA61 File Offset: 0x004CBC61
		public SPCalendarViewStyle DefaultViewStyle
		{
			get
			{
				this.InitViewStylesXML();
				if (this.m_sortedList.Count == 0)
				{
					return null;
				}
				return this[this.m_DefaultStyleTemplate];
			}
		}

		// Token: 0x170038AA RID: 14506
		// (get) Token: 0x0600BDBC RID: 48572 RVA: 0x004CDA84 File Offset: 0x004CBC84
		// (set) Token: 0x0600BDBD RID: 48573 RVA: 0x004CDA8C File Offset: 0x004CBC8C
		public bool DefaultViewStylesEnabled
		{
			get
			{
				return this.m_bEnbaleDefaults;
			}
			set
			{
				this.m_bEnbaleDefaults = value;
				this.m_bInit = false;
			}
		}

		// Token: 0x0600BDBE RID: 48574 RVA: 0x004CDA9C File Offset: 0x004CBC9C
		private void InitViewStylesXML()
		{
			if (this.m_bInit)
			{
				return;
			}
			if (this.m_sortedList == null)
			{
				this.m_sortedList = new SortedList();
			}
			else
			{
				this.m_sortedList.Clear();
			}
			if (this.m_view != null)
			{
				string schemaXml = this.m_view.SchemaXml;
				this.m_xdSchemaXML = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					this.m_xdSchemaXML.Load(xmlTextReader);
				}
				XmlNodeList childNodes = this.m_xdSchemaXML.DocumentElement.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					if (childNodes.Item(i).Name == "CalendarViewStyles")
					{
						this.m_xdStyles = childNodes.Item(i);
					}
				}
			}
			if (this.m_bEnbaleDefaults)
			{
				int num = (this.m_bGroupEnable ? 5 : 3);
				this.m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewMonth", new object[0]), "month", "CalendarViewmonthChrome", false, num, SPResource.GetString("ViewMonthAK", new object[0]), "month.gif", 16, 15));
				num--;
				this.m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewWeek", new object[0]), "week", "CalendarViewweekChrome", false, num, SPResource.GetString("ViewWeekAK", new object[0]), "week.gif", 16, 15));
				num--;
				this.m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewDay", new object[0]), "day", "CalendarViewdayChrome", false, num, SPResource.GetString("ViewDayAK", new object[0]), "day.gif", 16, 15));
				num--;
				if (this.m_bGroupEnable)
				{
					this.m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewWeekGroup", new object[0]), "weekgroup", "CalendarViewweekgroupChrome", false, num, "", "week.gif", 16, 15));
					num--;
					this.m_sortedList.Add(num, new SPCalendarViewStyle(this, SPResource.GetString("ViewDayGroup", new object[0]), "daygroup", "CalendarViewdaygroupChrome", false, num, "", "day.gif", 16, 15));
					num--;
				}
			}
			this.GetCustomCalendarViewStyles();
			this.m_iCount = this.m_sortedList.Count;
			this.m_bInit = true;
			this.SetDefaultStyleFromExistingView();
		}

		// Token: 0x170038AB RID: 14507
		public SPCalendarViewStyle this[int iIndex]
		{
			get
			{
				this.InitViewStylesXML();
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return (SPCalendarViewStyle)this.m_sortedList.GetByIndex(iIndex);
			}
		}

		// Token: 0x0600BDC0 RID: 48576 RVA: 0x004CDD78 File Offset: 0x004CBF78
		public SPCalendarViewStyle CalendarViewStyleByName(string strDisplayName)
		{
			this.InitViewStylesXML();
			for (int i = 0; i < this.Count; i++)
			{
				SPCalendarViewStyle spcalendarViewStyle = this[i];
				if (spcalendarViewStyle.Title == strDisplayName)
				{
					return spcalendarViewStyle;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0600BDC1 RID: 48577 RVA: 0x004CDDBC File Offset: 0x004CBFBC
		public SPCalendarViewStyle CalendarViewStyleByType(string strTypeName)
		{
			this.InitViewStylesXML();
			for (int i = 0; i < this.Count; i++)
			{
				SPCalendarViewStyle spcalendarViewStyle = this[i];
				if (spcalendarViewStyle.Type == strTypeName)
				{
					return spcalendarViewStyle;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x170038AC RID: 14508
		public SPCalendarViewStyle this[string strTemplate]
		{
			get
			{
				this.InitViewStylesXML();
				for (int i = 0; i < this.Count; i++)
				{
					SPCalendarViewStyle spcalendarViewStyle = this[i];
					if (spcalendarViewStyle.Template == strTemplate)
					{
						return spcalendarViewStyle;
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x0600BDC3 RID: 48579 RVA: 0x004CDE44 File Offset: 0x004CC044
		private void GetCustomCalendarViewStyles()
		{
			if (this.m_web == null || this.m_view == null)
			{
				return;
			}
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomViewElement> list = availableProvider.QueryForCalendarViews(this.m_web, this.m_view.Views.List.BaseTemplate.ToString(), this.m_view.Type);
			foreach (SPCustomViewElement spcustomViewElement in list)
			{
				if (!string.IsNullOrEmpty(spcustomViewElement.Title) && !string.IsNullOrEmpty(spcustomViewElement.Type))
				{
					SPCalendarViewStyle spcalendarViewStyle = new SPCalendarViewStyle(this, spcustomViewElement.Title, spcustomViewElement.Type, spcustomViewElement.ViewChromeTemplateId, false, spcustomViewElement.Sequence, spcustomViewElement.AccessKey, spcustomViewElement.ImageName, spcustomViewElement.ImageWidth, spcustomViewElement.ImageHeight);
					this.m_sortedList.Add(spcalendarViewStyle.Sequence, spcalendarViewStyle);
				}
			}
		}

		// Token: 0x0600BDC4 RID: 48580 RVA: 0x004CDF44 File Offset: 0x004CC144
		private void SetDefaultStyleFromExistingView()
		{
			if (this.m_bDefaultSet)
			{
				return;
			}
			if (this.m_xdStyles != null)
			{
				string text = SPHttpUtility.HtmlDecode(this.m_xdStyles.OuterXml);
				this.m_xdStyleXML = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					this.m_xdStyleXML.Load(xmlTextReader);
				}
				this.m_xdStyles = this.m_xdStyleXML.DocumentElement;
				if (this.m_xdStyles != null && this.m_xdStyles.HasChildNodes)
				{
					XmlNodeList childNodes = this.m_xdStyles.ChildNodes;
					for (int i = 0; i < childNodes.Count; i++)
					{
						if (childNodes.Item(i).Name == "CalendarViewStyle")
						{
							SPCalendarViewStyle spcalendarViewStyle = new SPCalendarViewStyle(this, i);
							if (spcalendarViewStyle.Default)
							{
								spcalendarViewStyle = this[spcalendarViewStyle.Template];
								if (spcalendarViewStyle == null || (!this.m_bGroupEnable && (spcalendarViewStyle.Type == "daygroup" || spcalendarViewStyle.Type == "weekgroup")))
								{
									break;
								}
								if (spcalendarViewStyle != null)
								{
									spcalendarViewStyle.Default = true;
									this.m_sortedList[spcalendarViewStyle.Sequence] = spcalendarViewStyle;
									this.m_DefaultStyleTemplate = spcalendarViewStyle.Template;
									this.m_bDefaultSet = true;
								}
							}
						}
					}
				}
			}
			if (!this.m_bDefaultSet)
			{
				if (this.m_bGroupEnable)
				{
					this.m_DefaultStyleTemplate = "CalendarViewweekgroupChrome";
				}
				else
				{
					this.m_DefaultStyleTemplate = "CalendarViewmonthChrome";
				}
				SPCalendarViewStyle spcalendarViewStyle = this[this.m_DefaultStyleTemplate];
				if (spcalendarViewStyle != null)
				{
					spcalendarViewStyle.Default = true;
					this.m_sortedList[spcalendarViewStyle.Sequence] = spcalendarViewStyle;
				}
			}
			this.m_bDefaultSet = true;
		}

		// Token: 0x0600BDC5 RID: 48581 RVA: 0x004CE10C File Offset: 0x004CC30C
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
			this.InitViewStylesXML();
			if (this.m_sortedList.Count + index > array.Length)
			{
				new ArgumentException();
			}
			foreach (object obj in this.m_sortedList.Values)
			{
				array[index] = (SPCalendarViewStyle)obj;
				index++;
			}
		}

		// Token: 0x04006F9D RID: 28573
		private const string strMonthTemplate = "CalendarViewmonthChrome";

		// Token: 0x04006F9E RID: 28574
		private const string strWeekGroupTemplate = "CalendarViewweekgroupChrome";

		// Token: 0x04006F9F RID: 28575
		private SPWeb m_web;

		// Token: 0x04006FA0 RID: 28576
		private SPView m_view;

		// Token: 0x04006FA1 RID: 28577
		private int m_iCount;

		// Token: 0x04006FA2 RID: 28578
		private string m_DefaultStyleTemplate = "CalendarViewmonthChrome";

		// Token: 0x04006FA3 RID: 28579
		private XmlDocument m_xdSchemaXML;

		// Token: 0x04006FA4 RID: 28580
		private XmlNode m_xdStyles;

		// Token: 0x04006FA5 RID: 28581
		private XmlDocument m_xdStyleXML;

		// Token: 0x04006FA6 RID: 28582
		private bool m_bEnbaleDefaults = true;

		// Token: 0x04006FA7 RID: 28583
		private bool m_bInit;

		// Token: 0x04006FA8 RID: 28584
		private bool m_bDefaultSet;

		// Token: 0x04006FA9 RID: 28585
		private bool m_bGroupEnable;

		// Token: 0x04006FAA RID: 28586
		private SortedList m_sortedList;
	}
}
