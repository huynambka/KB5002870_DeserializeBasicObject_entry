using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Events;

public class CssErrorEvent : Event
{
	private CssParseError _code;

	private TextPosition _position;

	public TextPosition Position => _position;

	public int Code => _code.GetCode();

	public string Message => _code.GetMessage();

	public CssErrorEvent(CssParseError code, TextPosition position)
		: base(EventNames.ParseError)
	{
		_code = code;
		_position = position;
	}
}
