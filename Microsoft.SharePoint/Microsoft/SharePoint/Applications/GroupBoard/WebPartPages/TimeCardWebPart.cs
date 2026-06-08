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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359A RID: 13722
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/TimeCard")]
	[Guid("B003B474-4E00-4023-AE01-D5D270A2D00D")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class TimeCardWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x0601FE69 RID: 130665 RVA: 0x00B0E420 File Offset: 0x00B0C620
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public TimeCardWebPart()
		{
		}

		// Token: 0x1700A3D3 RID: 41939
		// (get) Token: 0x0601FE6A RID: 130666 RVA: 0x00B0E433 File Offset: 0x00B0C633
		// (set) Token: 0x0601FE6B RID: 130667 RVA: 0x00B0E43B File Offset: 0x00B0C63B
		[WebPartStorage(Storage.None)]
		internal string TemplateName
		{
			get
			{
				return this.m_templateName;
			}
			set
			{
				this.m_templateName = value;
			}
		}

		// Token: 0x1700A3D4 RID: 41940
		// (get) Token: 0x0601FE6C RID: 130668 RVA: 0x00B0E444 File Offset: 0x00B0C644
		// (set) Token: 0x0601FE6D RID: 130669 RVA: 0x00B0E465 File Offset: 0x00B0C665
		[WebPartStorage(Storage.None)]
		internal ITemplate Template
		{
			get
			{
				if (this.m_Template == null)
				{
					this.m_Template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
			}
		}

		// Token: 0x1700A3D5 RID: 41941
		// (get) Token: 0x0601FE6E RID: 130670 RVA: 0x00B0E46E File Offset: 0x00B0C66E
		// (set) Token: 0x0601FE6F RID: 130671 RVA: 0x00B0E494 File Offset: 0x00B0C694
		[WebPartStorage(Storage.None)]
		internal RenderingTemplateContainer TemplateContainer
		{
			get
			{
				if (this.m_templateContainer == null)
				{
					this.m_templateContainer = new TimeCardWPTemplateContainer(this.TimeCard.DefaultViewUrl);
				}
				return this.m_templateContainer;
			}
			set
			{
				this.m_templateContainer = value;
			}
		}

		// Token: 0x1700A3D6 RID: 41942
		// (get) Token: 0x0601FE70 RID: 130672 RVA: 0x00B0E49D File Offset: 0x00B0C69D
		// (set) Token: 0x0601FE71 RID: 130673 RVA: 0x00B0E4C9 File Offset: 0x00B0C6C9
		[WebPartStorage(Storage.None)]
		internal LinkButton InButton
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_inButton == null)
				{
					this.m_inButton = (LinkButton)this.FindGrandChildControl("InButton");
				}
				return this.m_inButton;
			}
			set
			{
				this.m_inButton = value;
			}
		}

		// Token: 0x1700A3D7 RID: 41943
		// (get) Token: 0x0601FE72 RID: 130674 RVA: 0x00B0E4D2 File Offset: 0x00B0C6D2
		// (set) Token: 0x0601FE73 RID: 130675 RVA: 0x00B0E4FE File Offset: 0x00B0C6FE
		[WebPartStorage(Storage.None)]
		internal LinkButton OutButton
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_outButton == null)
				{
					this.m_outButton = (LinkButton)this.FindGrandChildControl("OutButton");
				}
				return this.m_outButton;
			}
			set
			{
				this.m_outButton = value;
			}
		}

		// Token: 0x1700A3D8 RID: 41944
		// (get) Token: 0x0601FE74 RID: 130676 RVA: 0x00B0E507 File Offset: 0x00B0C707
		// (set) Token: 0x0601FE75 RID: 130677 RVA: 0x00B0E533 File Offset: 0x00B0C733
		[WebPartStorage(Storage.None)]
		internal LinkButton StartButton
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_startButton == null)
				{
					this.m_startButton = (LinkButton)this.FindGrandChildControl("StartButton");
				}
				return this.m_startButton;
			}
			set
			{
				this.m_startButton = value;
			}
		}

		// Token: 0x1700A3D9 RID: 41945
		// (get) Token: 0x0601FE76 RID: 130678 RVA: 0x00B0E53C File Offset: 0x00B0C73C
		// (set) Token: 0x0601FE77 RID: 130679 RVA: 0x00B0E568 File Offset: 0x00B0C768
		[WebPartStorage(Storage.None)]
		internal LinkButton EndButton
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_endButton == null)
				{
					this.m_endButton = (LinkButton)this.FindGrandChildControl("EndButton");
				}
				return this.m_endButton;
			}
			set
			{
				this.m_endButton = value;
			}
		}

		// Token: 0x0601FE78 RID: 130680 RVA: 0x00B0E571 File Offset: 0x00B0C771
		internal static bool TimeGeq(DateTime arg1, DateTime arg2)
		{
			return arg1.Hour > arg2.Hour || (arg1.Hour == arg2.Hour && arg1.Minute >= arg2.Minute);
		}

		// Token: 0x1700A3DA RID: 41946
		// (get) Token: 0x0601FE79 RID: 130681 RVA: 0x00B0E5A8 File Offset: 0x00B0C7A8
		[WebPartStorage(Storage.None)]
		internal static DateTime Now
		{
			get
			{
				return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			}
		}

		// Token: 0x1700A3DB RID: 41947
		// (get) Token: 0x0601FE7A RID: 130682 RVA: 0x00B0E5C4 File Offset: 0x00B0C7C4
		protected virtual DateTime ThisDate
		{
			get
			{
				DateTime now = TimeCardWebPart.Now;
				if (TimeCardWebPart.TimeGeq(now, this.TimeCardSettings.StartTimeOfADay))
				{
					return now.Date;
				}
				return now.AddDays(-1.0).Date;
			}
		}

		// Token: 0x1700A3DC RID: 41948
		// (get) Token: 0x0601FE7B RID: 130683 RVA: 0x00B0E60A File Offset: 0x00B0C80A
		// (set) Token: 0x0601FE7C RID: 130684 RVA: 0x00B0E631 File Offset: 0x00B0C831
		[WebPartStorage(Storage.None)]
		internal SPItem TodayItem
		{
			get
			{
				if (this.m_todayItem == null)
				{
					this.m_todayItem = this.TimeCard.GetItem(this.ThisDate);
				}
				return this.m_todayItem;
			}
			set
			{
				this.m_todayItem = value;
			}
		}

		// Token: 0x1700A3DD RID: 41949
		// (get) Token: 0x0601FE7D RID: 130685 RVA: 0x00B0E63A File Offset: 0x00B0C83A
		// (set) Token: 0x0601FE7E RID: 130686 RVA: 0x00B0E668 File Offset: 0x00B0C868
		[WebPartStorage(Storage.None)]
		internal ITimeCardSettings TimeCardSettings
		{
			get
			{
				if (this.m_timeCardSettings == null && this.GbwSite)
				{
					this.m_timeCardSettings = Microsoft.SharePoint.Applications.GroupBoard.TimeCardSettings.Create(this.TimeCardList.ID);
				}
				return this.m_timeCardSettings;
			}
			set
			{
				this.m_timeCardSettings = value;
			}
		}

		// Token: 0x1700A3DE RID: 41950
		// (get) Token: 0x0601FE7F RID: 130687 RVA: 0x00B0E671 File Offset: 0x00B0C871
		// (set) Token: 0x0601FE80 RID: 130688 RVA: 0x00B0E6A5 File Offset: 0x00B0C8A5
		protected SPList TimeCardList
		{
			get
			{
				if (this.m_timeCard == null && this.GbwSite)
				{
					this.m_timeCardList = GroupBoardUtility.TimeCardList;
					GroupBoardUtility.Assert(this.m_timeCardList != null);
				}
				return this.m_timeCardList;
			}
			set
			{
				this.m_timeCardList = value;
			}
		}

		// Token: 0x1700A3DF RID: 41951
		// (get) Token: 0x0601FE81 RID: 130689 RVA: 0x00B0E6B0 File Offset: 0x00B0C8B0
		// (set) Token: 0x0601FE82 RID: 130690 RVA: 0x00B0E790 File Offset: 0x00B0C990
		[WebPartStorage(Storage.None)]
		internal ITimeCard TimeCard
		{
			get
			{
				if (this.m_timeCard == null && !this.m_accessDenied && this.GbwSite)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							TimeCardQuery timeCardQuery = new TimeCardQuery(DateTime.Today.AddDays(-1.0), DateTime.Today.AddDays(1.0));
							this.m_timeCard = new TimeCard(this.TimeCardList, Holidays.CreateWithViewId(this.TimeCardSettings.NonWorkingDaysView), this.TimeCardSettings, timeCardQuery.Query);
							this.m_timeCard.Setup();
						}
						catch (UnauthorizedAccessException)
						{
							this.m_timeCard = null;
							this.m_accessDenied = true;
						}
					}
				}
				return this.m_timeCard;
			}
			set
			{
				this.m_timeCard = value;
			}
		}

		// Token: 0x0601FE83 RID: 130691 RVA: 0x00B0E79C File Offset: 0x00B0C99C
		private void InitButton(string fieldName, LinkButton button)
		{
			if (button == null)
			{
				return;
			}
			if (this.TodayItem[fieldName] != null)
			{
				button.Text = SPHttpUtility.HtmlEncode((string)this.TodayItem[fieldName]);
				button.Enabled = false;
				return;
			}
			if (!this.TimeCard.DoesUserHavePermission())
			{
				button.Enabled = false;
			}
		}

		// Token: 0x0601FE84 RID: 130692 RVA: 0x00B0E7F3 File Offset: 0x00B0C9F3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601FE85 RID: 130693 RVA: 0x00B0E838 File Offset: 0x00B0CA38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.TimeCard == null)
			{
				return;
			}
			this.EnsureChildControls();
			this.TitleUrl = this.TimeCard.DefaultViewUrl;
			this.StartButton.Click += delegate(object o, EventArgs evt)
			{
				this.OnButtonClicked(o, evt, "Start");
			};
			if (this.TimeCardSettings.CalcDetails)
			{
				this.OutButton.Click += delegate(object o, EventArgs evt)
				{
					this.OnButtonClicked(o, evt, "Out");
				};
				this.InButton.Click += delegate(object o, EventArgs evt)
				{
					this.OnButtonClicked(o, evt, "In");
				};
			}
			this.EndButton.Click += delegate(object o, EventArgs evt)
			{
				this.OnButtonClicked(o, evt, "End");
			};
		}

		// Token: 0x0601FE86 RID: 130694 RVA: 0x00B0E8E4 File Offset: 0x00B0CAE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.TimeCard == null)
			{
				return;
			}
			this.InitButton("Start", this.StartButton);
			this.InitButton("Out", this.OutButton);
			this.InitButton("In", this.InButton);
			this.InitButton("End", this.EndButton);
			this.DataBind();
		}

		// Token: 0x0601FE87 RID: 130695 RVA: 0x00B0E94C File Offset: 0x00B0CB4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.TimeCard == null)
			{
				return;
			}
			RenderingTemplateContainer templateContainer = this.TemplateContainer;
			this.Template.InstantiateIn(templateContainer);
			this.Controls.Add(templateContainer);
			TimeCardWebPartToday timeCardWebPartToday = (TimeCardWebPartToday)templateContainer.FindControl("TodayControl");
			timeCardWebPartToday.TimeCard = this.TimeCard;
			timeCardWebPartToday.Today = this.ThisDate;
		}

		// Token: 0x1700A3E0 RID: 41952
		// (get) Token: 0x0601FE88 RID: 130696 RVA: 0x00B0E9B5 File Offset: 0x00B0CBB5
		// (set) Token: 0x0601FE89 RID: 130697 RVA: 0x00B0E9D6 File Offset: 0x00B0CBD6
		[WebPartStorage(Storage.None)]
		internal SPWeb ThisWeb
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = SPControl.GetContextWeb(this.Context);
				}
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x1700A3E1 RID: 41953
		// (get) Token: 0x0601FE8A RID: 130698 RVA: 0x00B0E9E0 File Offset: 0x00B0CBE0
		[WebPartStorage(Storage.None)]
		internal bool GbwSite
		{
			get
			{
				SPWeb thisWeb = this.ThisWeb;
				return thisWeb.WebTemplateId == 15;
			}
		}

		// Token: 0x0601FE8B RID: 130699 RVA: 0x00B0EA00 File Offset: 0x00B0CC00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			SPWeb thisWeb = this.ThisWeb;
			if (!thisWeb.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) || this.m_accessDenied)
			{
				TimeCardWebPart.RenderDescription(output, SPResource.GetString("RequestAccessMessage1", new object[0]));
				return;
			}
			base.RenderWebPart(output);
		}

		// Token: 0x0601FE8C RID: 130700 RVA: 0x00B0EA48 File Offset: 0x00B0CC48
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

		// Token: 0x0601FE8D RID: 130701 RVA: 0x00B0EAD8 File Offset: 0x00B0CCD8
		private void OnButtonClicked(object sender, EventArgs e, string fieldName)
		{
			SPWeb thisWeb = this.ThisWeb;
			SPList whereAboutsList = GroupBoardUtility.GetWhereAboutsList(thisWeb);
			SPUser logonUser = GroupBoardUtility.LogonUser;
			Collection<int> usersGrantedPermissionsToWeb = GroupBoardUtility.GetUsersGrantedPermissionsToWeb(thisWeb);
			if (usersGrantedPermissionsToWeb.Contains(logonUser.ID))
			{
				string text = string.Empty;
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				GroupBoardUtility.GetWAChoices(ref empty, ref empty2, ref empty3);
				if (fieldName != null)
				{
					if (!(fieldName == "Start"))
					{
						if (!(fieldName == "Out"))
						{
							if (!(fieldName == "In"))
							{
								if (!(fieldName == "End"))
								{
									return;
								}
								text = empty3;
							}
							else
							{
								text = empty;
							}
						}
						else
						{
							text = empty2;
						}
					}
					else
					{
						text = empty;
					}
					SPListItemCollection items = whereAboutsList.GetItems(new SPQuery
					{
						Query = "<Where><Eq><FieldRef Name=\"Name\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Where>"
					});
					if (items.Count == 1)
					{
						SPListItem splistItem = items[0];
						splistItem["Whereabout"] = text;
						splistItem["From"] = null;
						splistItem["Until"] = null;
						splistItem["GoFromHome"] = 0;
						splistItem["GoingHome"] = 0;
						splistItem.Update();
						return;
					}
					return;
				}
				return;
			}
		}

		// Token: 0x0601FE8E RID: 130702 RVA: 0x00B0EC14 File Offset: 0x00B0CE14
		private Control FindGrandChildControl(string controlId)
		{
			Control control = this.TemplateContainer.FindControl("ModeSwitcher");
			if (control != null)
			{
				return control.FindControl(controlId);
			}
			return null;
		}

		// Token: 0x04019FFD RID: 106493
		private const string WHEREABOUTS_QUERY = "<Where><Eq><FieldRef Name=\"Name\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Where>";

		// Token: 0x04019FFE RID: 106494
		private string m_templateName = "GroupBoardTimeCardWebPartTemplate";

		// Token: 0x04019FFF RID: 106495
		private ITemplate m_Template;

		// Token: 0x0401A000 RID: 106496
		private RenderingTemplateContainer m_templateContainer;

		// Token: 0x0401A001 RID: 106497
		private LinkButton m_inButton;

		// Token: 0x0401A002 RID: 106498
		private LinkButton m_outButton;

		// Token: 0x0401A003 RID: 106499
		private LinkButton m_startButton;

		// Token: 0x0401A004 RID: 106500
		private LinkButton m_endButton;

		// Token: 0x0401A005 RID: 106501
		private SPItem m_todayItem;

		// Token: 0x0401A006 RID: 106502
		private ITimeCardSettings m_timeCardSettings;

		// Token: 0x0401A007 RID: 106503
		private SPList m_timeCardList;

		// Token: 0x0401A008 RID: 106504
		private bool m_accessDenied;

		// Token: 0x0401A009 RID: 106505
		private ITimeCard m_timeCard;

		// Token: 0x0401A00A RID: 106506
		private SPWeb m_web;
	}
}
