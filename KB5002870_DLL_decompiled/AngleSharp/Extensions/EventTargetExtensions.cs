using System;
using System.Diagnostics;
using AngleSharp.Dom;
using AngleSharp.Dom.Events;

namespace AngleSharp.Extensions;

[DebuggerStepThrough]
internal static class EventTargetExtensions
{
	public static bool FireSimpleEvent(this IEventTarget target, string eventName, bool bubble = false, bool cancelable = false)
	{
		Event obj = new Event();
		obj.IsTrusted = true;
		obj.Init(eventName, bubble, cancelable);
		return obj.Dispatch(target);
	}

	public static bool Fire(this IEventTarget target, Event eventData)
	{
		eventData.IsTrusted = true;
		return eventData.Dispatch(target);
	}

	public static bool Fire<T>(this IEventTarget target, Action<T> initializer, IEventTarget targetOverride = null) where T : Event, new()
	{
		T val = new T
		{
			IsTrusted = true
		};
		initializer(val);
		return val.Dispatch(targetOverride ?? target);
	}
}
