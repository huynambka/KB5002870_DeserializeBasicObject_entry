using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EA9 RID: 11945
	internal sealed class PictureLibrarySlideshowToolpart : EditorPart
	{
		// Token: 0x0601CE4D RID: 118349 RVA: 0x009DF43C File Offset: 0x009DD63C
		public override bool ApplyChanges()
		{
			PictureLibrarySlideshowWebPart pictureLibrarySlideshowWebPart = (PictureLibrarySlideshowWebPart)base.WebPartToEdit;
			if (string.IsNullOrEmpty(this.m_libraryList.SelectedValue))
			{
				this.m_errorLibrary = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("NoPictureLibrarySelected"));
				throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
			}
			pictureLibrarySlideshowWebPart.LibraryGuid = new Guid(this.m_libraryList.SelectedValue);
			pictureLibrarySlideshowWebPart.ViewGuid = new Guid(this.m_viewList.SelectedValue);
			pictureLibrarySlideshowWebPart.Layout = (SPPictureLibrarySlideshowDisplayStyle)this.m_layout.SelectedIndex;
			pictureLibrarySlideshowWebPart.Mode = (SPPictureLibrarySlideshowMode)this.m_mode.SelectedIndex;
			int num = 0;
			try
			{
				num = Convert.ToInt32(this.m_speed.Text, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
			if (num <= 0 || num > 3600)
			{
				this.m_errorDuration = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("DurationOutOfRange"));
				throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
			}
			pictureLibrarySlideshowWebPart.Speed = num;
			pictureLibrarySlideshowWebPart.ShowToolbar = this.m_showToolbar.Checked;
			return true;
		}

		// Token: 0x0601CE4E RID: 118350 RVA: 0x009DF554 File Offset: 0x009DD754
		public override void SyncChanges()
		{
			this.m_syncChanges = true;
		}

		// Token: 0x0601CE4F RID: 118351 RVA: 0x009DF560 File Offset: 0x009DD760
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.m_speed = new TextBox();
			this.m_speed.ToolTip = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartSpeedLabel");
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			this.m_libraryList = new DropDownList();
			this.m_libraryList.AutoPostBack = true;
			this.m_libraryList.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartLibraryLabel");
			foreach (object obj in contextWeb.GetListsOfType(SPBaseType.DocumentLibrary))
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == SPListTemplateType.PictureLibrary)
				{
					this.m_libraryList.Items.Add(new ListItem(splist.ToString(), splist.ID.ToString()));
				}
			}
			this.m_viewList = new DropDownList();
			this.m_viewList.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartViewLabel");
			this.Controls.Add(this.m_viewList);
			this.m_mode = new DropDownList();
			this.m_mode.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartModeLabel");
			this.m_mode.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartSequentialMode"), "0"));
			this.m_mode.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartRandomMode"), "1"));
			this.m_libraryList.SelectedIndexChanged += this.OnLibrarySelectionChange;
			this.m_layout = new DropDownList();
			this.m_layout.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartLayoutLabel");
			this.m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartNoTitleOrDescriptionLayout"), "0"));
			this.m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartOnlyTitleBelowImageLayout"), "1"));
			this.m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartTitleAndDescriptionBelowImageLayout"), "2"));
			this.m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartTitleAndDescriptionBesideImageLayout"), "3"));
			this.m_showToolbar = new CheckBox();
			string text = SPHttpUtility.NoEncode(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartShowToolbar"));
			this.m_showToolbar.Text = text;
			this.m_showToolbar.Attributes["title"] = text;
			if (this.m_syncChanges)
			{
				PictureLibrarySlideshowWebPart pictureLibrarySlideshowWebPart = (PictureLibrarySlideshowWebPart)base.WebPartToEdit;
				this.m_speed.Text = Convert.ToString(pictureLibrarySlideshowWebPart.Speed, CultureInfo.InvariantCulture);
				this.m_mode.SelectedIndex = (int)pictureLibrarySlideshowWebPart.Mode;
				this.m_layout.SelectedIndex = (int)pictureLibrarySlideshowWebPart.Layout;
				this.m_showToolbar.Checked = pictureLibrarySlideshowWebPart.ShowToolbar;
				if (pictureLibrarySlideshowWebPart.LibraryGuid != Guid.Empty)
				{
					this.m_libraryList.SelectedValue = pictureLibrarySlideshowWebPart.LibraryGuid.ToString();
				}
				this.PopulateViewDropDown();
				if (pictureLibrarySlideshowWebPart.ViewGuid != Guid.Empty)
				{
					this.m_viewList.SelectedValue = pictureLibrarySlideshowWebPart.ViewGuid.ToString();
				}
			}
			this.Controls.Add(this.m_speed);
			this.Controls.Add(this.m_libraryList);
			this.Controls.Add(this.m_mode);
			this.Controls.Add(this.m_layout);
			this.Controls.Add(this.m_showToolbar);
		}

		// Token: 0x0601CE50 RID: 118352 RVA: 0x009DF940 File Offset: 0x009DDB40
		private void OnLibrarySelectionChange(object sender, EventArgs e)
		{
			this.PopulateViewDropDown();
		}

		// Token: 0x0601CE51 RID: 118353 RVA: 0x009DF948 File Offset: 0x009DDB48
		private void PopulateViewDropDown()
		{
			this.m_viewList.Items.Clear();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (!string.IsNullOrEmpty(this.m_libraryList.SelectedValue))
			{
				Guid guid = new Guid(this.m_libraryList.SelectedValue);
				foreach (object obj in contextWeb.Lists[guid].Views)
				{
					SPView spview = (SPView)obj;
					this.m_viewList.Items.Add(new ListItem(spview.ToString(), spview.ID.ToString()));
				}
			}
		}

		// Token: 0x0601CE52 RID: 118354 RVA: 0x009DFA1C File Offset: 0x009DDC1C
		private static void RenderOneControl(HtmlTextWriter writer, string tipName, string titleName, Control control, Literal error)
		{
			if (!string.IsNullOrEmpty(tipName) && !string.IsNullOrEmpty(titleName))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(tipName)));
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(titleName)));
				writer.RenderEndTag();
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			control.RenderControl(writer);
			if (error != null)
			{
				writer.WriteLine("<br/>");
				error.RenderControl(writer);
				writer.WriteLine("<br/>");
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0601CE53 RID: 118355 RVA: 0x009DFADC File Offset: 0x009DDCDC
		protected override void RenderContents(HtmlTextWriter writer)
		{
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, "PictureLibrarySlideshowToolpartSpeedToolTip", "PictureLibrarySlideshowToolpartSpeedLiteral", this.m_speed, this.m_errorDuration);
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, "PictureLibrarySlideshowToolpartLibraryToolTip", "PictureLibrarySlideshowToolpartLibraryLiteral", this.m_libraryList, this.m_errorLibrary);
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, "PictureLibrarySlideshowToolpartViewToolTip", "PictureLibrarySlideshowToolpartViewLiteral", this.m_viewList, null);
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, "PictureLibrarySlideshowToolpartModeToolTip", "PictureLibrarySlideshowToolpartModeLiteral", this.m_mode, null);
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, "PictureLibrarySlideshowToolpartLayoutToolTip", "PictureLibrarySlideshowToolpartLayoutLiteral", this.m_layout, null);
			PictureLibrarySlideshowToolpart.RenderOneControl(writer, null, null, this.m_showToolbar, null);
		}

		// Token: 0x040180E6 RID: 98534
		private DropDownList m_libraryList;

		// Token: 0x040180E7 RID: 98535
		private TextBox m_speed;

		// Token: 0x040180E8 RID: 98536
		private DropDownList m_viewList;

		// Token: 0x040180E9 RID: 98537
		private CheckBox m_showToolbar;

		// Token: 0x040180EA RID: 98538
		private DropDownList m_mode;

		// Token: 0x040180EB RID: 98539
		private DropDownList m_layout;

		// Token: 0x040180EC RID: 98540
		private bool m_syncChanges;

		// Token: 0x040180ED RID: 98541
		private Literal m_errorLibrary;

		// Token: 0x040180EE RID: 98542
		private Literal m_errorDuration;
	}
}
