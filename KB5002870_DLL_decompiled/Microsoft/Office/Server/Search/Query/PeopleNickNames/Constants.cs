using System;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal static class Constants
{
	internal static readonly Guid GenericTenantIdGuid = Guid.Empty;

	internal static readonly int DefaultContainerCount = -1;

	internal static readonly double SingleAnnotationConfidenceMultiplier = 0.0;

	internal static readonly int ResourceBuildRetryInterval = 5;

	internal static readonly string StoreProcedureName_GetPeopleNickNames = "dbo.proc_MSS_GetParameterizedLanguageResources";

	internal static readonly Guid[] UnSupportedRankingModelsIds = new Guid[2]
	{
		new Guid("C8BDD081-7379-4c71-AAC8-61B6AA6E25A6"),
		new Guid("02B657FE-924F-4b2b-BB91-4A12BAF9929A")
	};
}
