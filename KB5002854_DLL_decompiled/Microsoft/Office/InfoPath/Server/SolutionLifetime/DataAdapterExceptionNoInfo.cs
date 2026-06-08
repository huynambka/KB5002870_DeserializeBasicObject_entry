using System;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class DataAdapterExceptionNoInfo : DataAdapterException
{
	internal DataAdapterExceptionNoInfo(DataAdapterExceptionType type, string dataAdapterName, DataAdapterKind kind, InfoPathResourceManager.Ids messageId, params string[] parameters)
		: base(new DataAdapterInformation(dataAdapterName, kind), type, null, messageId, parameters)
	{
	}
}
