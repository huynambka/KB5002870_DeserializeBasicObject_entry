using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("TouchEvent")]
public class TouchEvent : UiEvent
{
	[DomName("touches")]
	public ITouchList Touches { get; private set; }

	[DomName("targetTouches")]
	public ITouchList TargetTouches { get; private set; }

	[DomName("changedTouches")]
	public ITouchList ChangedTouches { get; private set; }

	[DomName("altKey")]
	public bool IsAltPressed { get; private set; }

	[DomName("metaKey")]
	public bool IsMetaPressed { get; private set; }

	[DomName("ctrlKey")]
	public bool IsCtrlPressed { get; private set; }

	[DomName("shiftKey")]
	public bool IsShiftPressed { get; private set; }

	public TouchEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public TouchEvent(string type, bool bubbles = false, bool cancelable = false, IWindow view = null, int detail = 0, ITouchList touches = null, ITouchList targetTouches = null, ITouchList changedTouches = null, bool ctrlKey = false, bool altKey = false, bool shiftKey = false, bool metaKey = false)
	{
		Init(type, bubbles, cancelable, view, detail);
	}

	[DomName("initTouchEvent")]
	public void Init(string type, bool bubbles, bool cancelable, IWindow view, int detail, ITouchList touches, ITouchList targetTouches, ITouchList changedTouches, bool ctrlKey, bool altKey, bool shiftKey, bool metaKey)
	{
		Init(type, bubbles, cancelable, view, detail);
		Touches = touches;
		TargetTouches = targetTouches;
		ChangedTouches = changedTouches;
		IsCtrlPressed = ctrlKey;
		IsShiftPressed = shiftKey;
		IsMetaPressed = metaKey;
		IsAltPressed = altKey;
	}
}
