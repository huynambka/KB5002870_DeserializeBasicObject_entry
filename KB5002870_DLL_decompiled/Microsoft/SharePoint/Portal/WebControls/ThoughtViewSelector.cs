using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ThoughtViewSelector : WebControl
{
	private THOUGHT_VIEWMODE _selectedViewMode;

	private string _preViewCtlID = string.Empty;

	private UpdatePanel _upd1;

	private LinkButton _lnkAll;

	private LinkButton _lnkTag;

	private LinkButton _lnkNote;

	private LinkButton _lnkPrivate;

	private LinkButton _lnkPublic;

	private bool _isPrivatePublicChangeable;

	private EventHandler _selectedChanged;

	internal bool IsPrivatePublicChangeable
	{
		set
		{
			_isPrivatePublicChangeable = value;
		}
	}

	internal string OnClientClickScript
	{
		set
		{
			_lnkAll.OnClientClick = value;
			_lnkTag.OnClientClick = value;
			_lnkNote.OnClientClick = value;
			_lnkPrivate.OnClientClick = value;
			_lnkPublic.OnClientClick = value;
		}
	}

	internal THOUGHT_VIEWMODE SelectedViewMode
	{
		get
		{
			return _selectedViewMode;
		}
		set
		{
			ChageSelectView(value);
		}
	}

	internal event EventHandler SelectedChanged
	{
		add
		{
			_selectedChanged = (EventHandler)Delegate.Combine(_selectedChanged, value);
		}
		remove
		{
			_selectedChanged = (EventHandler)Delegate.Remove(_selectedChanged, value);
		}
	}

	public ThoughtViewSelector()
	{
		_upd1 = new UpdatePanel();
		_lnkAll = new LinkButton();
		_lnkTag = new LinkButton();
		_lnkNote = new LinkButton();
		_lnkPrivate = new LinkButton();
		_lnkPublic = new LinkButton();
		_upd1.UpdateMode = UpdatePanelUpdateMode.Conditional;
		_upd1.RenderMode = UpdatePanelRenderMode.Inline;
		string cssClass = "viewdefault";
		_lnkAll.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, " {0} ", new object[1] { StringResourceManager.GetString((LocStringId)7789) }));
		_lnkAll.CssClass = cssClass;
		_lnkAll.ID = "id0";
		_lnkTag.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, " {0} ", new object[1] { StringResourceManager.GetString((LocStringId)7790) }));
		_lnkTag.CssClass = cssClass;
		_lnkTag.ID = "id1";
		_lnkNote.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, " {0} ", new object[1] { StringResourceManager.GetString((LocStringId)7791) }));
		_lnkNote.CssClass = cssClass;
		_lnkNote.ID = "id2";
		_lnkPrivate.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, " {0} ", new object[1] { StringResourceManager.GetString((LocStringId)7792) }));
		_lnkPrivate.CssClass = cssClass;
		_lnkPrivate.ID = "id3";
		_lnkPublic.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, " {0} ", new object[1] { StringResourceManager.GetString((LocStringId)7793) }));
		_lnkPublic.CssClass = cssClass;
		_lnkPublic.ID = "id4";
		_lnkAll.Click += _lnk_Click;
		_lnkTag.Click += _lnk_Click;
		_lnkNote.Click += _lnk_Click;
		_lnkPrivate.Click += _lnk_Click;
		_lnkPublic.Click += _lnk_Click;
	}

	protected override void OnInit(EventArgs e)
	{
		_upd1.ContentTemplateContainer.Controls.Add(_lnkAll);
		_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl(" | "));
		string text = string.Format(CultureInfo.InvariantCulture, "<img alt='{0}' title='{0}' src=\"/_layouts/images/socialtag.png\"  align=\"middle\" width=\"16\" height=\"16\"/>", new object[1] { HttpEncodingUtility.HtmlAttributeEncode(_lnkTag.Text) });
		_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl(text));
		_upd1.ContentTemplateContainer.Controls.Add(_lnkTag);
		_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl(" | "));
		string text2 = string.Format(CultureInfo.InvariantCulture, "<img alt='{0}' title='{0}' src=\"/_layouts/images/noteboard_16x16.png\"  align=\"middle\" width=\"16\" height=\"16\"/>", new object[1] { HttpEncodingUtility.HtmlAttributeEncode(_lnkNote.Text) });
		_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl(text2));
		_upd1.ContentTemplateContainer.Controls.Add(_lnkNote);
		Controls.Add(_upd1);
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_isPrivatePublicChangeable)
		{
			_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl("|"));
			_upd1.ContentTemplateContainer.Controls.Add(_lnkPrivate);
			_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl("|"));
			_upd1.ContentTemplateContainer.Controls.Add(_lnkPublic);
		}
		base.OnLoad(e);
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[3]
		{
			obj,
			(int)_selectedViewMode,
			_preViewCtlID
		};
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				base.LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				_selectedViewMode = (THOUGHT_VIEWMODE)array[1];
			}
			if (array[2] != null)
			{
				_preViewCtlID = (string)array[2];
			}
		}
	}

	private void _lnk_Click(object sender, EventArgs e)
	{
		LinkButton linkButton = (LinkButton)sender;
		if (linkButton == _lnkTag)
		{
			ChageSelectView(THOUGHT_VIEWMODE.TAG);
		}
		else if (linkButton == _lnkNote)
		{
			ChageSelectView(THOUGHT_VIEWMODE.NOTE);
		}
		else if (linkButton == _lnkPrivate)
		{
			ChageSelectView(THOUGHT_VIEWMODE.PRIVATE);
		}
		else if (linkButton == _lnkPublic)
		{
			ChageSelectView(THOUGHT_VIEWMODE.PUBLIC);
		}
		else
		{
			ChageSelectView(THOUGHT_VIEWMODE.ALL);
		}
		OnSelectedChanged(new EventArgs());
	}

	private void OnSelectedChanged(EventArgs e)
	{
		if (_selectedChanged != null)
		{
			_selectedChanged(this, e);
		}
	}

	private void ChageSelectView(THOUGHT_VIEWMODE selVIEW)
	{
		if (!string.IsNullOrEmpty(_preViewCtlID))
		{
			LinkButton linkButton = (LinkButton)_upd1.FindControl(_preViewCtlID);
			linkButton.CssClass = "viewdefault";
		}
		_selectedViewMode = selVIEW;
		LinkButton linkButton2 = null;
		switch (selVIEW)
		{
		case THOUGHT_VIEWMODE.ALL:
			linkButton2 = _lnkAll;
			break;
		case THOUGHT_VIEWMODE.NOTE:
			linkButton2 = _lnkNote;
			break;
		case THOUGHT_VIEWMODE.TAG:
			linkButton2 = _lnkTag;
			break;
		case THOUGHT_VIEWMODE.PRIVATE:
			linkButton2 = _lnkPrivate;
			break;
		case THOUGHT_VIEWMODE.PUBLIC:
			linkButton2 = _lnkPublic;
			break;
		case THOUGHT_VIEWMODE.NO_SELECTION:
			linkButton2 = null;
			break;
		}
		if (linkButton2 != null)
		{
			_preViewCtlID = linkButton2.ID;
			linkButton2.CssClass = "viewselect";
		}
		else
		{
			_preViewCtlID = string.Empty;
		}
	}

	internal void UpdateManually()
	{
		_upd1.Update();
	}
}
