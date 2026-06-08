using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

public sealed class SPChromeSettings
{
	private System.Web.UI.WebControls.WebParts.WebPart _part;

	private SPChrome _spChrome;

	private Menu _menu;

	internal bool _menuAccessed;

	private bool _useDefaultStyles;

	internal bool _useDefaultStylesSet;

	private bool _overflowAuto;

	internal bool _overflowAutoSet;

	public Menu Menu
	{
		get
		{
			_menuAccessed = true;
			if (_menu == null)
			{
				_menu = _spChrome._spChromeHelper.GetMenuToRender(_part, dontUseDefaultMenu: true);
			}
			return _menu;
		}
	}

	public bool UseDefaultStyles
	{
		get
		{
			return _useDefaultStyles;
		}
		set
		{
			_useDefaultStyles = value;
			_useDefaultStylesSet = true;
		}
	}

	public bool OverflowAuto
	{
		get
		{
			return _overflowAuto;
		}
		set
		{
			_overflowAuto = value;
			_overflowAutoSet = true;
		}
	}

	public SPChromeSettings(System.Web.UI.WebControls.WebParts.WebPart part, SPChrome spChrome)
	{
		_part = part;
		_spChrome = spChrome;
	}
}
