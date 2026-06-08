namespace AngleSharp.Dom.Css;

public interface IMediaFeature : ICssNode, IStyleFormattable
{
	string Name { get; }

	bool IsMinimum { get; }

	bool IsMaximum { get; }

	string Value { get; }

	bool HasValue { get; }
}
