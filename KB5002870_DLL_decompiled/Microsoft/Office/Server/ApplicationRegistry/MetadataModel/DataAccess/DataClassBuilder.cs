using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DataClassBuilder : MetadataObjectBuilder
{
	private const string ColNameLobSystemId = "SystemId";

	private static Type dataClassType = typeof(DataClass);

	private static FieldInfo lobSystemIdField = dataClassType.GetField("lobSystemId", BindingFlags.Instance | BindingFlags.NonPublic);

	internal DataClassBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["SystemId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "LobSystemId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["SystemId"]);
		lobSystemIdField.SetValue(s, num);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987445u, ULSCat.msoulscat_SPS_BusinessData, "Materialized DataClass fields");
		}
	}
}
