using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F64 RID: 3940
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class ButtonSection : UserControl
	{
		// Token: 0x170030C6 RID: 12486
		// (get) Token: 0x0600A01E RID: 40990 RVA: 0x004115D6 File Offset: 0x0040F7D6
		// (set) Token: 0x0600A01F RID: 40991 RVA: 0x004115DE File Offset: 0x0040F7DE
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Buttons
		{
			get
			{
				return this._Template_Buttons;
			}
			set
			{
				this._Template_Buttons = value;
			}
		}

		// Token: 0x170030C7 RID: 12487
		// (get) Token: 0x0600A020 RID: 40992 RVA: 0x004115E8 File Offset: 0x0040F7E8
		// (set) Token: 0x0600A021 RID: 40993 RVA: 0x00411611 File Offset: 0x0040F811
		public bool ShowLargeFileText
		{
			get
			{
				object obj = this.ViewState["ShowLargeFileText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowLargeFileText"] = value;
			}
		}

		// Token: 0x170030C8 RID: 12488
		// (get) Token: 0x0600A022 RID: 40994 RVA: 0x0041162C File Offset: 0x0040F82C
		// (set) Token: 0x0600A023 RID: 40995 RVA: 0x0041165D File Offset: 0x0040F85D
		public bool ShowSectionLine
		{
			get
			{
				object obj = this.ViewState["ShowSectionLine"];
				if (obj == null)
				{
					return !this.TopButtons;
				}
				return (bool)obj;
			}
			set
			{
				this.ViewState["ShowSectionLine"] = value;
			}
		}

		// Token: 0x170030C9 RID: 12489
		// (get) Token: 0x0600A024 RID: 40996 RVA: 0x00411678 File Offset: 0x0040F878
		// (set) Token: 0x0600A025 RID: 40997 RVA: 0x004116A1 File Offset: 0x0040F8A1
		public bool TopButtons
		{
			get
			{
				object obj = this.ViewState["TopButtons"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["TopButtons"] = value;
			}
		}

		// Token: 0x170030CA RID: 12490
		// (get) Token: 0x0600A026 RID: 40998 RVA: 0x004116BC File Offset: 0x0040F8BC
		// (set) Token: 0x0600A027 RID: 40999 RVA: 0x004116E5 File Offset: 0x0040F8E5
		public bool SmallSectionLine
		{
			get
			{
				object obj = this.ViewState["SmallSectionLine"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["SmallSectionLine"] = value;
			}
		}

		// Token: 0x170030CB RID: 12491
		// (get) Token: 0x0600A028 RID: 41000 RVA: 0x00411700 File Offset: 0x0040F900
		// (set) Token: 0x0600A029 RID: 41001 RVA: 0x00411729 File Offset: 0x0040F929
		public bool ShowStandardCancelButton
		{
			get
			{
				object obj = this.ViewState["ShowStandardCancelButton"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowStandardCancelButton"] = value;
			}
		}

		// Token: 0x170030CC RID: 12492
		// (get) Token: 0x0600A02A RID: 41002 RVA: 0x00411744 File Offset: 0x0040F944
		// (set) Token: 0x0600A02B RID: 41003 RVA: 0x0041176D File Offset: 0x0040F96D
		public short CancelButtonTabIndex
		{
			get
			{
				object obj = this.ViewState["CancelButtonTabIndex"];
				if (obj == null)
				{
					return 0;
				}
				return (short)obj;
			}
			set
			{
				this.ViewState["CancelButtonTabIndex"] = value;
			}
		}

		// Token: 0x170030CD RID: 12493
		// (get) Token: 0x0600A02C RID: 41004 RVA: 0x00411788 File Offset: 0x0040F988
		// (set) Token: 0x0600A02D RID: 41005 RVA: 0x004117B2 File Offset: 0x0040F9B2
		public int BottomSpacing
		{
			get
			{
				object obj = this.ViewState["BottomSpacing"];
				if (obj == null)
				{
					return 40;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["BottomSpacing"] = value;
			}
		}

		// Token: 0x170030CE RID: 12494
		// (get) Token: 0x0600A02E RID: 41006 RVA: 0x004117CC File Offset: 0x0040F9CC
		// (set) Token: 0x0600A02F RID: 41007 RVA: 0x004117F6 File Offset: 0x0040F9F6
		public int TopSpacing
		{
			get
			{
				object obj = this.ViewState["TopSpacing"];
				if (obj == null)
				{
					return 10;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["TopSpacing"] = value;
			}
		}

		// Token: 0x170030CF RID: 12495
		// (get) Token: 0x0600A030 RID: 41008 RVA: 0x0041180E File Offset: 0x0040FA0E
		protected string SectionLineHeight
		{
			get
			{
				if (this.SmallSectionLine)
				{
					return "1px";
				}
				return "2px";
			}
		}

		// Token: 0x170030D0 RID: 12496
		// (get) Token: 0x0600A031 RID: 41009 RVA: 0x00411824 File Offset: 0x0040FA24
		// (set) Token: 0x0600A032 RID: 41010 RVA: 0x00411851 File Offset: 0x0040FA51
		public string ControlToShowProgress
		{
			get
			{
				object obj = this.ViewState["ControlToShowProgress"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ControlToShowProgress"] = value;
			}
		}

		// Token: 0x0600A033 RID: 41011 RVA: 0x00411864 File Offset: 0x0040FA64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Buttons != null)
			{
				this.RptControls.Controls.Clear();
				this.Template_Buttons.InstantiateIn(this.RptControls);
			}
			ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
			if (!base.IsPostBack && this.ImageProgress != null)
			{
				this.ImageProgress.Style.Add(HtmlTextWriterStyle.Display, "none");
				if (!string.IsNullOrWhiteSpace(this.ControlToShowProgress))
				{
					object obj = this.RptControls.FindControl(this.ControlToShowProgress);
					if (obj != null)
					{
						Button button = obj as Button;
						if (button != null)
						{
							string text = button.Attributes["onclick"] + string.Format(CultureInfo.InvariantCulture, "SubmitButtonOnClick('{0}');", new object[] { button.ClientID });
							button.Attributes.Add("onclick", text);
						}
						else
						{
							HtmlInputButton htmlInputButton = obj as HtmlInputButton;
							if (htmlInputButton != null)
							{
								string text2 = htmlInputButton.Attributes["onclick"] + string.Format(CultureInfo.InvariantCulture, "SubmitButtonOnClick('{0}');", new object[] { htmlInputButton.ClientID });
								htmlInputButton.Attributes.Add("onclick", text2);
							}
						}
					}
				}
			}
			if (!base.IsPostBack && this.LargeFileDiv != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.List != null)
			{
				string text3 = Thread.CurrentThread.CurrentUICulture.Name.ToLowerInvariant();
				this.LargeFileDiv.InnerHtml = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("L_LargeFileWarning", new object[0]) + "&nbsp;&nbsp;", new object[]
				{
					"<a style='white-space:nowrap' onclick=\"window.open('http://office.microsoft.com/" + text3 + "/support/sync-a-library-to-your-computer-HA102832401.aspx', '_blank')\" href='#'>",
					"</a>"
				});
				string text4;
				string text5;
				TakeOfflineCommandHelpers.GetScriptCode(SPContext.Current.Web, SPContext.Current.List, SPContext.Current, out text4, out text5);
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				htmlAnchor.Attributes.Add("style", "white-space:nowrap");
				htmlAnchor.Attributes.Add("onclick", text4);
				htmlAnchor.HRef = "javascript:";
				htmlAnchor.Title = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonTooltip", new object[0]);
				htmlAnchor.InnerHtml = "<span>" + SPResource.GetString(CultureInfo.CurrentUICulture, "L_LargeFileSync", new object[0]) + "</span>";
				this.LargeFileDiv.Controls.Add(htmlAnchor);
				this.LargeFileDiv.Attributes.Add("isHidden", text5);
			}
		}

		// Token: 0x0600A034 RID: 41012 RVA: 0x00411B2C File Offset: 0x0040FD2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.PlaceHolderButtonCancel.Visible = this.ShowStandardCancelButton;
			if (this.PlaceHolderButtonCancel.Visible)
			{
				this.BtnCancel.Attributes.Add("onclick", SPHttpUtility.NoEncode(ButtonHelpers.GetCancelButtonOnClick(this.Page, this.Context)));
				this.BtnCancel.Attributes.Add("accesskey", SPHttpUtility.HtmlEncode(SPResource.GetString("CancelButtonAccessKey", new object[0])));
				if (this.ViewState["CancelButtonTabIndex"] != null)
				{
					this.BtnCancel.Attributes["TabIndex"] = this.CancelButtonTabIndex.ToString(CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x04005BF3 RID: 23539
		private const string c_showProgessOnclick = "SubmitButtonOnClick('{0}');";

		// Token: 0x04005BF4 RID: 23540
		private ITemplate _Template_Buttons;

		// Token: 0x04005BF5 RID: 23541
		protected Control RptControls;

		// Token: 0x04005BF6 RID: 23542
		protected PlaceHolder PlaceHolderButtonCancel;

		// Token: 0x04005BF7 RID: 23543
		protected HtmlInputButton BtnCancel;

		// Token: 0x04005BF8 RID: 23544
		protected HtmlImage ImageProgress;

		// Token: 0x04005BF9 RID: 23545
		protected HtmlGenericControl LargeFileDiv;
	}
}
