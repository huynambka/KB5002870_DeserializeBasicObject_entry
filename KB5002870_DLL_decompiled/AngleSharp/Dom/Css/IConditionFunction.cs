namespace AngleSharp.Dom.Css;

public interface IConditionFunction : ICssNode, IStyleFormattable
{
	bool Check();
}
