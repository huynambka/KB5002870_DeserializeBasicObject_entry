using System.Web.UI;

namespace Microsoft.SharePoint;

internal class PlaceHolderAspNetMarkupControl : Control
{
	private static Control _placeHolderControl;

	public static Control GetPlaceHolderControl()
	{
		if (_placeHolderControl == null)
		{
			_placeHolderControl = new PlaceHolderAspNetMarkupControl();
		}
		return _placeHolderControl;
	}
}
