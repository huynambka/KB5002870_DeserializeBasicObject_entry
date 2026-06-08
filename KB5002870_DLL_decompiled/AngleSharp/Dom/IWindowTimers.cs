using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("WindowTimers")]
[DomNoInterfaceObject]
public interface IWindowTimers
{
	[DomName("setTimeout")]
	int SetTimeout(Action<IWindow> handler, int timeout = 0);

	[DomName("clearTimeout")]
	void ClearTimeout(int handle = 0);

	[DomName("setInterval")]
	int SetInterval(Action<IWindow> handler, int timeout = 0);

	[DomName("clearInterval")]
	void ClearInterval(int handle = 0);
}
