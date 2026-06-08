using System;
using System.Collections.Generic;

namespace Owin.Loader;

internal class NullLoader
{
	private static readonly NullLoader Singleton = new NullLoader();

	public static Func<string, IList<string>, Action<IAppBuilder>> Instance => Singleton.Load;

	public Action<IAppBuilder> Load(string startup, IList<string> errors)
	{
		return null;
	}
}
