namespace Microsoft.Office.Server.Search.RankerTuning;

internal sealed class ExceptionsStrings
{
	internal static readonly string ModelNotTunableException = "This model's parameters cannot be changed";

	internal static readonly string NoLinearStageException = "This model does not contain a linear stage";

	internal static readonly string CannotCreateFirstStageClone = "This method can only be called on a linear model";

	private ExceptionsStrings()
	{
	}
}
