using System;

namespace Microsoft.Office.Project.Server.Library;

public static class DatabaseConstants
{
	internal const string ConsolidatedVersionId = "567C9882-6EF2-4B40-8597-EA6DF7366683";

	internal const string ContentDBVersionId = "A3DF1728-45F9-4E78-8177-FB5A83CD3225";

	public static readonly Guid ConsolidatedVersionGuid = new Guid("567C9882-6EF2-4B40-8597-EA6DF7366683");

	public static readonly Guid ContentDBVersionGuid = new Guid("A3DF1728-45F9-4E78-8177-FB5A83CD3225");

	internal static readonly Guid BuildVersionGuid = Guid.Empty;
}
