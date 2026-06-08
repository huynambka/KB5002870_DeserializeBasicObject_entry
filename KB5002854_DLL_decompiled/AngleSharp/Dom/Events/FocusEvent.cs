using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("FocusEvent")]
public class FocusEvent : UiEvent
{
	[DomName("relatedTarget")]
	public IEventTarget Target { get; private set; }

	public FocusEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public FocusEvent(string type, bool bubbles = false, bool cancelable = false, IWindow view = null, int detail = 0, IEventTarget target = null)
	{
		Init(type, bubbles, cancelable, view, detail, target);
	}

	[DomName("initFocusEvent")]
	public void Init(string type, bool bubbles, bool cancelable, IWindow view, int detail, IEventTarget target)
	{
		Init(type, bubbles, cancelable, view, detail);
		Target = target;
	}
}
