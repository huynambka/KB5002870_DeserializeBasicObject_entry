using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Serializable]
internal sealed class DuplicateTemplateException : InfoPathException
{
	public DuplicateTemplateException()
	{
	}

	public DuplicateTemplateException(string name)
		: base(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorDeployDuplicateIdentity), new object[1] { name }))
	{
	}

	public DuplicateTemplateException(string name, Exception innerException)
		: base(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorDeployDuplicateIdentity), new object[1] { name }), innerException)
	{
	}

	public DuplicateTemplateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
