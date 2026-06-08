using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class ConversionResultHelper
{
	public const int ResultTypeShift = 16;

	public static ConversionResult GetConversionResult(ServerResultCode serverResultCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		if ((int)serverResultCode == 0)
		{
			return ConversionResult.Success;
		}
		return (ConversionResult)(serverResultCode | 0x20000);
	}

	public static ResultType GetResultType(ConversionResult result)
	{
		int num = 65535;
		return (ResultType)((int)result & ~num);
	}

	public static ServerResultCode GetServerResultCode(ConversionResult result)
	{
		return (ServerResultCode)(result & (ConversionResult)(-131073));
	}

	public static bool IsTemporaryError(ConversionResult result)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if (result != ConversionResult.ServiceBusy && result != ConversionResult.NoManagerAvailable && result != ConversionResult.DocumentFileExtensionDisabled && result != ConversionResult.CantFindSourceDocument && (GetResultType(result) != ResultType.ServerResult || (int)GetServerResultCode(result) != 115))
		{
			if (GetResultType(result) == ResultType.ServerResult)
			{
				return (int)GetServerResultCode(result) == 120;
			}
			return false;
		}
		return true;
	}

	public static string ToString(ConversionResult result)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (GetResultType(result) == ResultType.ServerResult)
		{
			return ((object)GetServerResultCode(result)/*cast due to .constrained prefix*/).ToString();
		}
		return result.ToString();
	}
}
