using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("History")]
public interface IHistory
{
	[DomName("length")]
	int Length { get; }

	[DomName("state")]
	object State { get; }

	[DomName("go")]
	void Go(int delta = 0);

	[DomName("back")]
	void Back();

	[DomName("forward")]
	void Forward();

	[DomName("pushState")]
	void PushState(object data, string title, string url = null);

	[DomName("replaceState")]
	void ReplaceState(object data, string title, string url = null);
}
