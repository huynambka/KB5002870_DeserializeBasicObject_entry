using AngleSharp.Attributes;

namespace AngleSharp.Dom.Navigator;

[DomName("NavigatorOnLine")]
[DomNoInterfaceObject]
public interface INavigatorOnline
{
	[DomName("onLine")]
	bool IsOnline { get; }
}
