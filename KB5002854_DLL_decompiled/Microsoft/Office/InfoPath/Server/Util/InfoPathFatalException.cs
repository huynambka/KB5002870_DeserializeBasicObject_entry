using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
public class InfoPathFatalException : InfoPathException
{
	public InfoPathFatalException()
	{
	}

	public InfoPathFatalException(string message)
		: base(message)
	{
	}

	public InfoPathFatalException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal InfoPathFatalException(InfoPathResourceManager.Ids id, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args))
	{
	}

	internal InfoPathFatalException(InfoPathResourceManager.Ids id, Exception innerException, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args), innerException)
	{
	}

	protected InfoPathFatalException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
