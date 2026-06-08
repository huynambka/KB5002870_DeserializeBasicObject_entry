using System;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class InfoPathEffectiveXmlSchemaTypeException : InfoPathLocalizedException
{
	public virtual ArgumentException InnerArgumentException => (ArgumentException)base.InnerException;

	public InfoPathEffectiveXmlSchemaTypeException(ArgumentException ae)
		: base(InfoPathResourceManager.Ids.ServerGenericError, ae)
	{
	}

	protected InfoPathEffectiveXmlSchemaTypeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
