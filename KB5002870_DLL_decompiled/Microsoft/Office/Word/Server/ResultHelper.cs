using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Word.Server;

internal static class ResultHelper
{
	public static Result GetResultFromWacPipeError(ConversionResult result)
	{
		return (Result)result;
	}
}
