using System;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal sealed class InfoPathControlNotFoundException : InfoPathLocalizedException
{
	public InfoPathControlNotFoundException(string message)
		: base(message)
	{
	}

	public InfoPathControlNotFoundException()
		: base(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InfoPathControlNotFoundExceptionMessage), InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InfoPathControlNotFoundExceptionDetails))
	{
	}
}
