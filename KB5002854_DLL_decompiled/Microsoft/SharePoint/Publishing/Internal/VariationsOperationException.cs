using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationsOperationException : Exception
{
	private VariationCreateUpdateError variationsError;

	internal VariationCreateUpdateError VariationsError => variationsError;

	private VariationsOperationException()
	{
	}

	internal VariationsOperationException(VariationCreateUpdateError error)
		: base(error.ErrorMessage)
	{
		variationsError = error;
	}
}
