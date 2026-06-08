using AngleSharp.Dom.Css;
using AngleSharp.Html;

namespace AngleSharp.Dom.Events;

public class CssParseEvent : Event
{
	public ICssStyleSheet StyleSheet { get; private set; }

	public CssParseEvent(ICssStyleSheet styleSheet, bool completed)
		: base(completed ? EventNames.ParseEnd : EventNames.ParseStart)
	{
		StyleSheet = styleSheet;
	}
}
