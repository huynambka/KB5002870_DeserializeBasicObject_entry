using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterResponseSizeException : DataAdapterException
{
	public override string UserMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterResponseSizeMessage);

	internal DataAdapterResponseSizeException(string dataAdapterName, string parameter2)
		: base(new DataAdapterInformation(dataAdapterName, DataAdapterKind.Query), DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.ResponseExceedsDataConnectionResponseSizeError, string.Empty, parameter2)
	{
	}
}
