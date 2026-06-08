using System;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class RulesException : InfoPathLocalizedException
{
	public override string UserMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RulesNotApplied);

	public RulesException(Exception innerException, string errorMessage)
		: base(errorMessage, innerException)
	{
	}
}
