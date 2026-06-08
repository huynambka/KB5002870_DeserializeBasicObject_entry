using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ThoughtTagSort : WebControl
{
	private UpdatePanel _upd1;

	private LinkButton _lnkAlpha;

	private LinkButton _lnkSize;

	private EventHandler _selectedChanged;

	private bool _isSortBySizeSelected;

	internal bool IsSortBySizeSelected
	{
		get
		{
			return _isSortBySizeSelected;
		}
		set
		{
			_isSortBySizeSelected = value;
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

	public ThoughtTagSort()
	{
		_upd1 = new UpdatePanel();
		_upd1.RenderMode = UpdatePanelRenderMode.Inline;
		_upd1.UpdateMode = UpdatePanelUpdateMode.Always;
		_lnkAlpha = new LinkButton();
		_lnkAlpha.ID = "ab";
		_lnkAlpha.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7780));
		_lnkAlpha.Click += _lnkAlpha_Click;
		_lnkSize = new LinkButton();
		_lnkSize.ID = "sz";
		_lnkSize.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7781));
		_lnkSize.Click += _lnkSize_Click;
	}

	private void _lnkAlpha_Click(object sender, EventArgs e)
	{
		_isSortBySizeSelected = false;
		OnSortSelectedChanged(e);
	}

	private void _lnkSize_Click(object sender, EventArgs e)
	{
		_isSortBySizeSelected = true;
		OnSortSelectedChanged(e);
	}

	protected override void OnInit(EventArgs e)
	{
		_upd1.ContentTemplateContainer.Controls.Add(_lnkAlpha);
		_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl(" | "));
		_upd1.ContentTemplateContainer.Controls.Add(_lnkSize);
		Controls.Add(_upd1);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (_isSortBySizeSelected)
		{
			_lnkSize.CssClass = "sortselect";
			_lnkAlpha.CssClass = "sortdefault";
		}
		else
		{
			_lnkSize.CssClass = "sortdefault";
			_lnkAlpha.CssClass = "sortselect";
		}
		base.OnPreRender(e);
	}

	private void OnSortSelectedChanged(EventArgs e)
	{
		if (_selectedChanged != null)
		{
			_selectedChanged(this, e);
		}
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[2] { obj, _isSortBySizeSelected };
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
				_isSortBySizeSelected = (bool)array[1];
			}
		}
	}
}
