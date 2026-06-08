using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class PictureLibrarySlideshowToolpart : EditorPart
{
	private DropDownList m_libraryList;

	private TextBox m_speed;

	private DropDownList m_viewList;

	private CheckBox m_showToolbar;

	private DropDownList m_mode;

	private DropDownList m_layout;

	private bool m_syncChanges;

	private Literal m_errorLibrary;

	private Literal m_errorDuration;

	public override bool ApplyChanges()
	{
		PictureLibrarySlideshowWebPart pictureLibrarySlideshowWebPart = (PictureLibrarySlideshowWebPart)base.WebPartToEdit;
		if (string.IsNullOrEmpty(m_libraryList.SelectedValue))
		{
			m_errorLibrary = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("NoPictureLibrarySelected"));
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
		pictureLibrarySlideshowWebPart.LibraryGuid = new Guid(m_libraryList.SelectedValue);
		pictureLibrarySlideshowWebPart.ViewGuid = new Guid(m_viewList.SelectedValue);
		pictureLibrarySlideshowWebPart.Layout = (SPPictureLibrarySlideshowDisplayStyle)m_layout.SelectedIndex;
		pictureLibrarySlideshowWebPart.Mode = (SPPictureLibrarySlideshowMode)m_mode.SelectedIndex;
		int num = 0;
		try
		{
			num = Convert.ToInt32(m_speed.Text, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
		}
		if (num <= 0 || num > 3600)
		{
			m_errorDuration = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("DurationOutOfRange"));
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
		pictureLibrarySlideshowWebPart.Speed = num;
		pictureLibrarySlideshowWebPart.ShowToolbar = m_showToolbar.Checked;
		return true;
	}

	public override void SyncChanges()
	{
		m_syncChanges = true;
	}

	protected override void CreateChildControls()
	{
		Controls.Clear();
		m_speed = new TextBox();
		m_speed.ToolTip = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartSpeedLabel");
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		m_libraryList = new DropDownList();
		m_libraryList.AutoPostBack = true;
		m_libraryList.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartLibraryLabel");
		foreach (SPList item in contextWeb.GetListsOfType(SPBaseType.DocumentLibrary))
		{
			if (item.BaseTemplate == SPListTemplateType.PictureLibrary)
			{
				m_libraryList.Items.Add(new ListItem(item.ToString(), item.ID.ToString()));
			}
		}
		m_viewList = new DropDownList();
		m_viewList.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartViewLabel");
		Controls.Add(m_viewList);
		m_mode = new DropDownList();
		m_mode.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartModeLabel");
		m_mode.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartSequentialMode"), "0"));
		m_mode.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartRandomMode"), "1"));
		m_libraryList.SelectedIndexChanged += OnLibrarySelectionChange;
		m_layout = new DropDownList();
		m_layout.Attributes["title"] = WebPartPageResource.GetString("PictureLibrarySlideshowToolpartLayoutLabel");
		m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartNoTitleOrDescriptionLayout"), "0"));
		m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartOnlyTitleBelowImageLayout"), "1"));
		m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartTitleAndDescriptionBelowImageLayout"), "2"));
		m_layout.Items.Add(new ListItem(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartTitleAndDescriptionBesideImageLayout"), "3"));
		m_showToolbar = new CheckBox();
		string text = SPHttpUtility.NoEncode(WebPartPageResource.GetString("PictureLibrarySlideshowToolpartShowToolbar"));
		m_showToolbar.Text = text;
		m_showToolbar.Attributes["title"] = text;
		if (m_syncChanges)
		{
			PictureLibrarySlideshowWebPart pictureLibrarySlideshowWebPart = (PictureLibrarySlideshowWebPart)base.WebPartToEdit;
			m_speed.Text = Convert.ToString(pictureLibrarySlideshowWebPart.Speed, CultureInfo.InvariantCulture);
			m_mode.SelectedIndex = (int)pictureLibrarySlideshowWebPart.Mode;
			m_layout.SelectedIndex = (int)pictureLibrarySlideshowWebPart.Layout;
			m_showToolbar.Checked = pictureLibrarySlideshowWebPart.ShowToolbar;
			if (pictureLibrarySlideshowWebPart.LibraryGuid != Guid.Empty)
			{
				m_libraryList.SelectedValue = pictureLibrarySlideshowWebPart.LibraryGuid.ToString();
			}
			PopulateViewDropDown();
			if (pictureLibrarySlideshowWebPart.ViewGuid != Guid.Empty)
			{
				m_viewList.SelectedValue = pictureLibrarySlideshowWebPart.ViewGuid.ToString();
			}
		}
		Controls.Add(m_speed);
		Controls.Add(m_libraryList);
		Controls.Add(m_mode);
		Controls.Add(m_layout);
		Controls.Add(m_showToolbar);
	}

	private void OnLibrarySelectionChange(object sender, EventArgs e)
	{
		PopulateViewDropDown();
	}

	private void PopulateViewDropDown()
	{
		m_viewList.Items.Clear();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (string.IsNullOrEmpty(m_libraryList.SelectedValue))
		{
			return;
		}
		Guid uniqueID = new Guid(m_libraryList.SelectedValue);
		foreach (SPView view in contextWeb.Lists[uniqueID].Views)
		{
			m_viewList.Items.Add(new ListItem(view.ToString(), view.ID.ToString()));
		}
	}

	private static void RenderOneControl(HtmlTextWriter writer, string tipName, string titleName, Control control, Literal error)
	{
		if (!string.IsNullOrEmpty(tipName) && !string.IsNullOrEmpty(titleName))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(tipName)));
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(titleName)));
			writer.RenderEndTag();
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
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

	protected override void RenderContents(HtmlTextWriter writer)
	{
		RenderOneControl(writer, "PictureLibrarySlideshowToolpartSpeedToolTip", "PictureLibrarySlideshowToolpartSpeedLiteral", m_speed, m_errorDuration);
		RenderOneControl(writer, "PictureLibrarySlideshowToolpartLibraryToolTip", "PictureLibrarySlideshowToolpartLibraryLiteral", m_libraryList, m_errorLibrary);
		RenderOneControl(writer, "PictureLibrarySlideshowToolpartViewToolTip", "PictureLibrarySlideshowToolpartViewLiteral", m_viewList, null);
		RenderOneControl(writer, "PictureLibrarySlideshowToolpartModeToolTip", "PictureLibrarySlideshowToolpartModeLiteral", m_mode, null);
		RenderOneControl(writer, "PictureLibrarySlideshowToolpartLayoutToolTip", "PictureLibrarySlideshowToolpartLayoutLiteral", m_layout, null);
		RenderOneControl(writer, null, null, m_showToolbar, null);
	}
}
