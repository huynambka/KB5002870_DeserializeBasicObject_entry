using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("InputEvent")]
public class InputEvent : Event
{
	[DomName("data")]
	public string Data { get; private set; }

	public InputEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public InputEvent(string type, bool bubbles = false, bool cancelable = false, string data = null)
	{
		Init(type, bubbles, cancelable, data ?? string.Empty);
	}

	[DomName("initInputEvent")]
	public void Init(string type, bool bubbles, bool cancelable, string data)
	{
		Init(type, bubbles, cancelable);
		Data = data;
	}
}
