using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("MouseEvent")]
public class MouseEvent : UiEvent
{
	[DomName("screenX")]
	public int ScreenX { get; private set; }

	[DomName("screenY")]
	public int ScreenY { get; private set; }

	[DomName("clientX")]
	public int ClientX { get; private set; }

	[DomName("clientY")]
	public int ClientY { get; private set; }

	[DomName("ctrlKey")]
	public bool IsCtrlPressed { get; private set; }

	[DomName("shiftKey")]
	public bool IsShiftPressed { get; private set; }

	[DomName("altKey")]
	public bool IsAltPressed { get; private set; }

	[DomName("metaKey")]
	public bool IsMetaPressed { get; private set; }

	[DomName("button")]
	public MouseButton Button { get; private set; }

	[DomName("buttons")]
	public MouseButtons Buttons { get; private set; }

	[DomName("relatedTarget")]
	public IEventTarget Target { get; private set; }

	public MouseEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public MouseEvent(string type, bool bubbles = false, bool cancelable = false, IWindow view = null, int detail = 0, int screenX = 0, int screenY = 0, int clientX = 0, int clientY = 0, bool ctrlKey = false, bool altKey = false, bool shiftKey = false, bool metaKey = false, MouseButton button = MouseButton.Primary, IEventTarget relatedTarget = null)
	{
		Init(type, bubbles, cancelable, view, detail, screenX, screenY, clientX, clientY, ctrlKey, altKey, shiftKey, metaKey, button, relatedTarget);
	}

	[DomName("getModifierState")]
	public bool GetModifierState(string key)
	{
		throw new NotImplementedException();
	}

	[DomName("initMouseEvent")]
	public void Init(string type, bool bubbles, bool cancelable, IWindow view, int detail, int screenX, int screenY, int clientX, int clientY, bool ctrlKey, bool altKey, bool shiftKey, bool metaKey, MouseButton button, IEventTarget target)
	{
		Init(type, bubbles, cancelable, view, detail);
		ScreenX = screenX;
		ScreenY = screenY;
		ClientX = clientX;
		ClientY = clientY;
		IsCtrlPressed = ctrlKey;
		IsMetaPressed = metaKey;
		IsShiftPressed = shiftKey;
		IsAltPressed = altKey;
		Button = button;
		Target = target;
	}
}
