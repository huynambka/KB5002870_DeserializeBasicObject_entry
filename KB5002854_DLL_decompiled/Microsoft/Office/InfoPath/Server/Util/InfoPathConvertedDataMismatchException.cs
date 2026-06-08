using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal class InfoPathConvertedDataMismatchException : InfoPathLocalizedException
{
	internal InfoPathConvertedDataMismatchException()
		: base(InfoPathResourceManager.Ids.ConvertedFilesVersionMismatch)
	{
	}

	internal InfoPathConvertedDataMismatchException(string errorMessage)
		: base(errorMessage)
	{
	}

	internal InfoPathConvertedDataMismatchException(string errorMessage, Exception innerException)
		: base(errorMessage, innerException)
	{
	}

	protected InfoPathConvertedDataMismatchException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
