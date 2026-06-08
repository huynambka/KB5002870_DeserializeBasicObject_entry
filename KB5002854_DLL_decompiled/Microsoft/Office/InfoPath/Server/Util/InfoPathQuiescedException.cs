using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
public class InfoPathQuiescedException : InfoPathException
{
	public InfoPathQuiescedException()
	{
		base.BypassWatson = true;
	}

	public InfoPathQuiescedException(string message)
		: base(message)
	{
		base.BypassWatson = true;
	}

	public InfoPathQuiescedException(string message, Exception innerException)
		: base(message, innerException)
	{
		base.BypassWatson = true;
	}

	internal InfoPathQuiescedException(InfoPathResourceManager.Ids id, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args))
	{
		base.BypassWatson = true;
	}

	internal InfoPathQuiescedException(InfoPathResourceManager.Ids id, Exception innerException, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args), innerException)
	{
		base.BypassWatson = true;
	}

	protected InfoPathQuiescedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		base.BypassWatson = true;
	}
}
