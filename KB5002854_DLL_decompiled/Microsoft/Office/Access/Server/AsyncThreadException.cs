using System;

namespace Microsoft.Office.Access.Server;

internal sealed class AsyncThreadException : Exception, ICloneable
{
	internal AsyncThreadException(Exception innerException)
		: base("An un-cloneable exception occurred. Check the inner exception for details.", innerException)
	{
	}

	public object Clone()
	{
		return new AsyncThreadException(base.InnerException);
	}
}
