using AngleSharp.Attributes;

namespace AngleSharp.Dom.Navigator;

[DomName("NavigatorID")]
[DomNoInterfaceObject]
public interface INavigatorId
{
	[DomName("appName")]
	string Name { get; }

	[DomName("appVersion")]
	string Version { get; }

	[DomName("platform")]
	string Platform { get; }

	[DomName("userAgent")]
	string UserAgent { get; }
}
