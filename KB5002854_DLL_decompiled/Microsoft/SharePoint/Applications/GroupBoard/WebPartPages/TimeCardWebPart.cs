using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Guid("B003B474-4E00-4023-AE01-D5D270A2D00D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/TimeCard")]
public class TimeCardWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string WHEREABOUTS_QUERY = "<Where><Eq><FieldRef Name=\"Name\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Where>";

	private string m_templateName = "GroupBoardTimeCardWebPartTemplate";

	private ITemplate m_Template;

	private RenderingTemplateContainer m_templateContainer;

	private LinkButton m_inButton;

	private LinkButton m_outButton;

	private LinkButton m_startButton;

	private LinkButton m_endButton;

	private SPItem m_todayItem;

	private ITimeCardSettings m_timeCardSettings;

	private SPList m_timeCardList;

	private bool m_accessDenied;

	private ITimeCard m_timeCard;

	private SPWeb m_web;

	[WebPartStorage(Storage.None)]
	internal string TemplateName
	{
		get
		{
			return m_templateName;
		}
		set
		{
			m_templateName = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal ITemplate Template
	{
		get
		{
			if (m_Template == null)
			{
				m_Template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return m_Template;
		}
		set
		{
			m_Template = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal RenderingTemplateContainer TemplateContainer
	{
		get
		{
			if (m_templateContainer == null)
			{
				m_templateContainer = new TimeCardWPTemplateContainer(TimeCard.DefaultViewUrl);
			}
			return m_templateContainer;
		}
		set
		{
			m_templateContainer = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal LinkButton InButton
	{
		get
		{
			EnsureChildControls();
			if (m_inButton == null)
			{
				m_inButton = (LinkButton)FindGrandChildControl("InButton");
			}
			return m_inButton;
		}
		set
		{
			m_inButton = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal LinkButton OutButton
	{
		get
		{
			EnsureChildControls();
			if (m_outButton == null)
			{
				m_outButton = (LinkButton)FindGrandChildControl("OutButton");
			}
			return m_outButton;
		}
		set
		{
			m_outButton = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal LinkButton StartButton
	{
		get
		{
			EnsureChildControls();
			if (m_startButton == null)
			{
				m_startButton = (LinkButton)FindGrandChildControl("StartButton");
			}
			return m_startButton;
		}
		set
		{
			m_startButton = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal LinkButton EndButton
	{
		get
		{
			EnsureChildControls();
			if (m_endButton == null)
			{
				m_endButton = (LinkButton)FindGrandChildControl("EndButton");
			}
			return m_endButton;
		}
		set
		{
			m_endButton = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal static DateTime Now => SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);

	protected virtual DateTime ThisDate
	{
		get
		{
			DateTime now = Now;
			if (TimeGeq(now, TimeCardSettings.StartTimeOfADay))
			{
				return now.Date;
			}
			return now.AddDays(-1.0).Date;
		}
	}

	[WebPartStorage(Storage.None)]
	internal SPItem TodayItem
	{
		get
		{
			if (m_todayItem == null)
			{
				m_todayItem = TimeCard.GetItem(ThisDate);
			}
			return m_todayItem;
		}
		set
		{
			m_todayItem = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal ITimeCardSettings TimeCardSettings
	{
		get
		{
			if (m_timeCardSettings == null && GbwSite)
			{
				m_timeCardSettings = Microsoft.SharePoint.Applications.GroupBoard.TimeCardSettings.Create(TimeCardList.ID);
			}
			return m_timeCardSettings;
		}
		set
		{
			m_timeCardSettings = value;
		}
	}

	protected SPList TimeCardList
	{
		get
		{
			if (m_timeCard == null && GbwSite)
			{
				m_timeCardList = GroupBoardUtility.TimeCardList;
				GroupBoardUtility.Assert(m_timeCardList != null);
			}
			return m_timeCardList;
		}
		set
		{
			m_timeCardList = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal ITimeCard TimeCard
	{
		get
		{
			if (m_timeCard == null && !m_accessDenied && GbwSite)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						TimeCardQuery timeCardQuery = new TimeCardQuery(DateTime.Today.AddDays(-1.0), DateTime.Today.AddDays(1.0));
						m_timeCard = new TimeCard(TimeCardList, Holidays.CreateWithViewId(TimeCardSettings.NonWorkingDaysView), TimeCardSettings, timeCardQuery.Query);
						m_timeCard.Setup();
					}
					catch (UnauthorizedAccessException)
					{
						m_timeCard = null;
						m_accessDenied = true;
					}
				}
			}
			return m_timeCard;
		}
		set
		{
			m_timeCard = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal SPWeb ThisWeb
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(Context);
			}
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	[WebPartStorage(Storage.None)]
	internal bool GbwSite
	{
		get
		{
			SPWeb thisWeb = ThisWeb;
			return thisWeb.WebTemplateId == 15;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public TimeCardWebPart()
	{
	}

	internal static bool TimeGeq(DateTime arg1, DateTime arg2)
	{
		if (arg1.Hour > arg2.Hour)
		{
			return true;
		}
		if (arg1.Hour == arg2.Hour && arg1.Minute >= arg2.Minute)
		{
			return true;
		}
		return false;
	}

	private void InitButton(string fieldName, LinkButton button)
	{
		if (button != null)
		{
			if (TodayItem[fieldName] != null)
			{
				button.Text = SPHttpUtility.HtmlEncode((string)TodayItem[fieldName]);
				button.Enabled = false;
			}
			else if (!TimeCard.DoesUserHavePermission())
			{
				button.Enabled = false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (TimeCard == null)
		{
			return;
		}
		EnsureChildControls();
		TitleUrl = TimeCard.DefaultViewUrl;
		StartButton.Click += delegate(object o, EventArgs evt)
		{
			OnButtonClicked(o, evt, "Start");
		};
		if (TimeCardSettings.CalcDetails)
		{
			OutButton.Click += delegate(object o, EventArgs evt)
			{
				OnButtonClicked(o, evt, "Out");
			};
			InButton.Click += delegate(object o, EventArgs evt)
			{
				OnButtonClicked(o, evt, "In");
			};
		}
		EndButton.Click += delegate(object o, EventArgs evt)
		{
			OnButtonClicked(o, evt, "End");
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (TimeCard != null)
		{
			InitButton("Start", StartButton);
			InitButton("Out", OutButton);
			InitButton("In", InButton);
			InitButton("End", EndButton);
			DataBind();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (TimeCard != null)
		{
			RenderingTemplateContainer templateContainer = TemplateContainer;
			Template.InstantiateIn(templateContainer);
			Controls.Add(templateContainer);
			TimeCardWebPartToday timeCardWebPartToday = (TimeCardWebPartToday)templateContainer.FindControl("TodayControl");
			timeCardWebPartToday.TimeCard = TimeCard;
			timeCardWebPartToday.Today = ThisDate;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		SPWeb thisWeb = ThisWeb;
		if (!thisWeb.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) || m_accessDenied)
		{
			RenderDescription(output, SPResource.GetString("RequestAccessMessage1"));
		}
		else
		{
			base.RenderWebPart(output);
		}
	}

	private static void RenderDescription(HtmlTextWriter output, string description)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-summarycustombody");
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:5;");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.WriteLine(SPEncode.HtmlEncode(description));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void OnButtonClicked(object sender, EventArgs e, string fieldName)
	{
		SPWeb thisWeb = ThisWeb;
		SPList whereAboutsList = GroupBoardUtility.GetWhereAboutsList(thisWeb);
		SPUser logonUser = GroupBoardUtility.LogonUser;
		Collection<int> usersGrantedPermissionsToWeb = GroupBoardUtility.GetUsersGrantedPermissionsToWeb(thisWeb);
		if (usersGrantedPermissionsToWeb.Contains(logonUser.ID))
		{
			string empty = string.Empty;
			string stIn = string.Empty;
			string stOOF = string.Empty;
			string stHome = string.Empty;
			GroupBoardUtility.GetWAChoices(ref stIn, ref stOOF, ref stHome);
			switch (fieldName)
			{
			default:
				return;
			case "Start":
				empty = stIn;
				break;
			case "Out":
				empty = stOOF;
				break;
			case "In":
				empty = stIn;
				break;
			case "End":
				empty = stHome;
				break;
			}
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"Name\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Where>";
			SPListItemCollection items = whereAboutsList.GetItems(sPQuery);
			if (items.Count == 1)
			{
				SPListItem sPListItem = items[0];
				sPListItem["Whereabout"] = empty;
				sPListItem["From"] = null;
				sPListItem["Until"] = null;
				sPListItem["GoFromHome"] = 0;
				sPListItem["GoingHome"] = 0;
				sPListItem.Update();
			}
		}
	}

	private Control FindGrandChildControl(string controlId)
	{
		return TemplateContainer.FindControl("ModeSwitcher")?.FindControl(controlId);
	}
}
