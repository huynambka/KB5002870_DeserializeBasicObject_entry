using AngleSharp.Attributes;

namespace AngleSharp.Dom.Navigator;

[DomName("NavigatorStorageUtils")]
[DomNoInterfaceObject]
public interface INavigatorStorageUtilities
{
	[DomName("yieldForStorageUpdates")]
	void WaitForStorageUpdates();
}
