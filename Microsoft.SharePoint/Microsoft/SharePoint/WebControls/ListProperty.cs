using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002218 RID: 8728
	[ToolboxData("<{0}:ListProperty runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListProperty : SPControl
	{
		// Token: 0x170065DF RID: 26079
		// (get) Token: 0x060156D0 RID: 87760 RVA: 0x0083D484 File Offset: 0x0083B684
		// (set) Token: 0x060156D1 RID: 87761 RVA: 0x0083D4C9 File Offset: 0x0083B6C9
		public string List
		{
			get
			{
				if (this.m_strList == null)
				{
					Guid listId = SPContext.Current.ListId;
					if (listId != Guid.Empty)
					{
						this.m_strList = listId.ToString("B");
					}
				}
				return this.m_strList;
			}
			set
			{
				this.m_strList = value;
			}
		}

		// Token: 0x170065E0 RID: 26080
		// (get) Token: 0x060156D2 RID: 87762 RVA: 0x0083D4D2 File Offset: 0x0083B6D2
		// (set) Token: 0x060156D3 RID: 87763 RVA: 0x0083D4DA File Offset: 0x0083B6DA
		public string CssClass
		{
			get
			{
				return this.m_strCssClass;
			}
			set
			{
				this.m_strCssClass = value;
			}
		}

		// Token: 0x170065E1 RID: 26081
		// (get) Token: 0x060156D4 RID: 87764 RVA: 0x0083D4E3 File Offset: 0x0083B6E3
		// (set) Token: 0x060156D5 RID: 87765 RVA: 0x0083D4EB File Offset: 0x0083B6EB
		public string Property
		{
			get
			{
				return this.m_strProperty;
			}
			set
			{
				this.m_strProperty = value;
			}
		}

		// Token: 0x060156D6 RID: 87766 RVA: 0x0083D4F4 File Offset: 0x0083B6F4
		private void RenderValue(HtmlTextWriter output, string s)
		{
			if (this.CssClass != null)
			{
				output.Write("<div class='");
				SPHttpUtility.HtmlEncode(this.CssClass, output);
				output.Write("'>");
				output.Write(SPHttpUtility.NoEncode(s));
				output.Write("</div>");
				return;
			}
			output.Write(s);
		}

		// Token: 0x060156D7 RID: 87767 RVA: 0x0083D54C File Offset: 0x0083B74C
		private void RenderLink(HtmlTextWriter output, string url, string title)
		{
			new HyperLink
			{
				NavigateUrl = url,
				Text = SPHttpUtility.HtmlEncode(title)
			}.RenderControl(output);
		}

		// Token: 0x060156D8 RID: 87768 RVA: 0x0083D57C File Offset: 0x0083B77C
		private string SolutionActionTitle(SPList list)
		{
			string text = null;
			string value;
			if (list != null && list.BaseTemplate == SPListTemplateType.SolutionCatalog && this.Context != null && this.Context.Request != null && (value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "Op")) != null)
			{
				if (!(value == "ACT"))
				{
					if (!(value == "DEA"))
					{
						if (value == "UPG")
						{
							text = SPResource.GetString("solutiongallery_PageTitleUpgrade", new object[0]);
						}
					}
					else
					{
						text = SPResource.GetString("solutiongallery_PageTitleDeactivate", new object[0]);
					}
				}
				else
				{
					text = SPResource.GetString("solutiongallery_PageTitleActivate", new object[0]);
				}
			}
			return text;
		}

		// Token: 0x060156D9 RID: 87769 RVA: 0x0083D630 File Offset: 0x0083B830
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (string.Equals(this.Property, "TitleBreadcrumb"))
			{
				this.m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
				this.m_separatorArrow.ClassName = "s4-lvtitleseparator";
				this.Controls.Add(this.m_separatorArrow);
			}
		}

		// Token: 0x060156DA RID: 87770 RVA: 0x0083D688 File Offset: 0x0083B888
		private void BuildRenderBreadcrumb(HtmlTextWriter output, SPList currentList)
		{
			SPContext spcontext = SPContext.Current;
			if (currentList == null || spcontext == null)
			{
				return;
			}
			string title = currentList.Title;
			string titleOrFolderName = currentList.TitleOrFolderName;
			string rootFolderUrl = currentList.RootFolderUrl;
			string rootFolderUrl2 = spcontext.RootFolderUrl;
			if (!string.IsNullOrEmpty(title))
			{
				new HyperLink
				{
					NavigateUrl = rootFolderUrl,
					Text = SPHttpUtility.HtmlEncode(title)
				}.RenderControl(output);
			}
			if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(titleOrFolderName) || string.Equals(rootFolderUrl, rootFolderUrl2, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (this.m_separatorArrow != null)
			{
				this.m_separatorArrow.RenderControl(output);
			}
			string text = string.Empty;
			if (!string.IsNullOrEmpty(rootFolderUrl2) && rootFolderUrl2.StartsWith(rootFolderUrl, StringComparison.OrdinalIgnoreCase))
			{
				text = rootFolderUrl2.Substring(rootFolderUrl.Length);
			}
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(text) && text.Length >= titleOrFolderName.Length)
			{
				text2 = text.Substring(0, text.Length - titleOrFolderName.Length);
			}
			if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, "/", StringComparison.OrdinalIgnoreCase))
			{
				string text3 = string.Empty;
				string[] array = text2.Split(new char[] { '/' });
				foreach (string text4 in array)
				{
					if (!string.IsNullOrEmpty(text4))
					{
						string text5 = HttpUtility.UrlDecode(text4);
						text3 = text3 + "&gt; " + SPHttpUtility.HtmlEncode(text5) + " ";
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					output.Write("<span class=\"s4-lvhidesubfolders\" title=\"" + text3 + ">\">&#133;</span>");
				}
			}
			if (!string.IsNullOrEmpty(titleOrFolderName))
			{
				output.Write(SPHttpUtility.HtmlEncode(titleOrFolderName));
			}
		}

		// Token: 0x060156DB RID: 87771 RVA: 0x0083D838 File Offset: 0x0083BA38
		private void RenderViewTitle(HtmlTextWriter output)
		{
			string text = SPResource.GetString("ViewSelectorDefaultText", new object[0]);
			SPViewContext viewContext = SPContext.Current.ViewContext;
			if (viewContext != null && viewContext.View != null)
			{
				SPView view = viewContext.View;
				if (!string.IsNullOrEmpty(view.Title))
				{
					text = view.Title;
				}
			}
			this.RenderValue(output, SPHttpUtility.HtmlEncode(text));
		}

		// Token: 0x060156DC RID: 87772 RVA: 0x0083D894 File Offset: 0x0083BA94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ListProperty Control Render"))
			{
				if (this.Context != null && !SPContext.Current.InSavePostBack)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					SPRequest request = contextWeb.Request;
					SPList list = SPContext.Current.List;
					string property;
					if (list != null && (property = this.Property) != null)
					{
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015037-1 == null)
						{
							<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015037-1 = new Dictionary<string, int>(7)
							{
								{ "Title", 0 },
								{ "TitleOrFolder", 1 },
								{ "Description", 2 },
								{ "SolutionActionTitle", 3 },
								{ "TitleBreadcrumb", 4 },
								{ "CurrentViewTitle", 5 },
								{ "LinkTitle", 6 }
							};
						}
						int num;
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015037-1.TryGetValue(property, out num))
						{
							switch (num)
							{
							case 0:
								if (!string.IsNullOrEmpty(list.Title))
								{
									this.RenderValue(output, SPHttpUtility.HtmlEncode(list.Title));
								}
								return;
							case 1:
							{
								string titleOrFolderName = list.TitleOrFolderName;
								if (!string.IsNullOrEmpty(titleOrFolderName))
								{
									this.RenderValue(output, SPHttpUtility.HtmlEncode(titleOrFolderName));
								}
								return;
							}
							case 2:
								if (!string.IsNullOrEmpty(list.Description))
								{
									this.RenderValue(output, SPHttpUtility.NoEncode(SPUtility.AutoHyperLinking(contextWeb, list.Description)));
								}
								return;
							case 3:
							{
								string text = this.SolutionActionTitle(list);
								if (!string.IsNullOrEmpty(text))
								{
									this.RenderValue(output, SPHttpUtility.HtmlEncode(text));
								}
								return;
							}
							case 4:
								this.BuildRenderBreadcrumb(output, list);
								return;
							case 5:
								this.RenderViewTitle(output);
								return;
							case 6:
							{
								string title = list.Title;
								string rootFolderUrl = list.RootFolderUrl;
								this.RenderLink(output, rootFolderUrl, title);
								return;
							}
							}
						}
					}
					if ("RelativeFolderPath" == this.Property)
					{
						string text2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
						if (string.IsNullOrEmpty(text2) && SPMeeting.IsMeetingWorkspaceWeb(contextWeb))
						{
							contextWeb.MeetingInformation.InitInstanceInfo();
							text2 = contextWeb.MeetingInformation.GetListViewRootFolder(this.List, text2, null);
						}
						if (text2 != null && text2.Length > 0)
						{
							if ("*" != text2)
							{
								request.SetVar(contextWeb.Url, "RootFolder", text2);
							}
						}
						else
						{
							this.Property = null;
						}
					}
					if (!string.IsNullOrEmpty(this.List) && !string.IsNullOrEmpty(this.Property))
					{
						SPStringCallback spstringCallback = new SPStringCallback();
						request.RenderListProperty(base.PageUri.ToString(), this.List, this.Property, spstringCallback);
						string stringResult = spstringCallback.StringResult;
						if (!string.IsNullOrEmpty(stringResult))
						{
							this.RenderValue(output, stringResult);
						}
					}
				}
			}
		}

		// Token: 0x0400DE2F RID: 56879
		private string m_strList;

		// Token: 0x0400DE30 RID: 56880
		private string m_strCssClass;

		// Token: 0x0400DE31 RID: 56881
		private string m_strProperty;

		// Token: 0x0400DE32 RID: 56882
		private ClusteredDirectionalSeparatorArrow m_separatorArrow;
	}
}
