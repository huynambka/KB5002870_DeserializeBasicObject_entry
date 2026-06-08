using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class MetadataObjectBuilder
{
	internal const string ColNameId = "Id";

	private const string ColNameName = "Name";

	private const string ColNameIsCached = "IsCached";

	internal static int dbgMaterializationSleepTime = 0;

	private static Type metadataObjectType = typeof(MetadataObject);

	private static FieldInfo idField = metadataObjectType.GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo nameField = metadataObjectType.GetField("name", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isCachedField = metadataObjectType.GetField("isCached", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MetadataObjectBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal virtual void MaterializeInto(MetadataObject mo, SqlDataReader sqlReader)
	{
		if ((int)sqlReader["Id"] < 1)
		{
			throw new InvalidMetadataObjectException(mo, "Id");
		}
		uint num = Convert.ToUInt32((int)sqlReader["Id"]);
		idField.SetValue(mo, num);
		nameField.SetValue(mo, (string)sqlReader["Name"]);
		isCachedField.SetValue(mo, (bool)sqlReader["IsCached"]);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987638u, ULSCat.msoulscat_SPS_BusinessData, "Materialized MetadataObject fields");
		}
	}
}
