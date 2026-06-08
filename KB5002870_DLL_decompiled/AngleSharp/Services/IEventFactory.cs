using AngleSharp.Dom.Events;

namespace AngleSharp.Services;

public interface IEventFactory
{
	Event Create(string name);
}
