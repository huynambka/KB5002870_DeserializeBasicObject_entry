using AngleSharp.Attributes;

namespace AngleSharp.Dom.Navigator;

[DomName("Navigator")]
public interface INavigator : INavigatorId, INavigatorContentUtilities, INavigatorStorageUtilities, INavigatorOnline
{
}
