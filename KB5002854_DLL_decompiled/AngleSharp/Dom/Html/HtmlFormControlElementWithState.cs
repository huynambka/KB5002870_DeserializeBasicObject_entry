using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal abstract class HtmlFormControlElementWithState : HtmlFormControlElement
{
	internal bool CanContainRangeEndpoint { get; private set; }

	internal bool ShouldSaveAndRestoreFormControlState { get; private set; }

	public HtmlFormControlElementWithState(Document owner, string name, string prefix, NodeFlags flags = NodeFlags.None)
		: base(owner, name, prefix, flags)
	{
		CanContainRangeEndpoint = false;
	}

	internal abstract FormControlState SaveControlState();

	internal abstract void RestoreFormControlState(FormControlState state);
}
