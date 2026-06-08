using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class TransformerToolBarCell : Table
{
	private readonly TableCell _buttonCell = new TableCell();

	private readonly Image _buttonImage = new Image();

	private string _text;

	private string _linkID;

	private string _enableImage;

	private string _disableImage;

	private TransformerToolBar.DisplayMode _displayMode;

	private string _resourcePath;

	public EventHandler<EventArgs> OnLinkClick;

	public TransformerToolBar.DisplayMode DisplayMode
	{
		set
		{
			_displayMode = value;
		}
	}

	public string EnableImage
	{
		set
		{
			_enableImage = value;
		}
	}

	public string DisabledImage
	{
		set
		{
			_disableImage = value;
		}
	}

	public string Text
	{
		set
		{
			_text = value;
		}
	}

	public string LinkID
	{
		set
		{
			_linkID = value;
		}
	}

	public string ResourcePath
	{
		get
		{
			return _resourcePath;
		}
		set
		{
			_resourcePath = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (Page != null)
		{
			Page.RegisterRequiresControlState(this);
		}
		base.OnInit(e);
	}

	protected override void LoadControlState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadControlState(array[0]);
		Enabled = (bool)array[1];
	}

	protected override object SaveControlState()
	{
		return new object[2]
		{
			base.SaveControlState(),
			Enabled
		};
	}

	protected override void OnLoad(EventArgs e)
	{
		TableRow tableRow = new TableRow();
		_buttonCell.CssClass = "ms-toolbar ms-rtetoolbarunsel";
		_buttonCell.Wrap = false;
		_buttonCell.VerticalAlign = VerticalAlign.Middle;
		LinkButton linkButton = new LinkButton();
		linkButton.ID = _linkID;
		linkButton.CssClass = "RemoveConnectionLink";
		if (OnLinkClick != null)
		{
			linkButton.Click += OnLinkClick.Invoke;
		}
		if (_displayMode == TransformerToolBar.DisplayMode.ImageAndText)
		{
			_buttonImage.ImageAlign = ImageAlign.Left;
			linkButton.Controls.Add(_buttonImage);
		}
		linkButton.Controls.Add(new LiteralControl(_text));
		_buttonCell.Controls.Add(linkButton);
		tableRow.Cells.Add(_buttonCell);
		Rows.Add(tableRow);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Enabled)
		{
			_buttonCell.Attributes["onmouseover"] = "this.className='ms-toolbar ms-rtetoolbarhov'";
			_buttonCell.Attributes["onmouseout"] = "this.className='ms-toolbar ms-rtetoolbarunsel'";
			if (_displayMode == TransformerToolBar.DisplayMode.ImageAndText)
			{
				Uri uri = new Uri(ResourcePath + _enableImage);
				_buttonImage.ImageUrl = uri.OriginalString;
			}
		}
		else
		{
			_buttonCell.Attributes.Remove("onmouseover");
			_buttonCell.Attributes.Remove("onmouseout");
			if (_displayMode == TransformerToolBar.DisplayMode.ImageAndText)
			{
				Uri uri2 = new Uri(ResourcePath + _disableImage);
				_buttonImage.ImageUrl = uri2.OriginalString;
			}
		}
	}
}
