using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal sealed class ViewStateException : InfoPathException
{
	internal ViewStateException()
	{
		base.BypassWatson = true;
	}

	internal ViewStateException(string message)
		: base(message)
	{
		base.BypassWatson = true;
	}

	internal ViewStateException(string message, Exception innerException)
		: base(message, innerException)
	{
		base.BypassWatson = true;
	}

	internal ViewStateException(InfoPathResourceManager.Ids id, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args))
	{
		base.BypassWatson = true;
	}
}
