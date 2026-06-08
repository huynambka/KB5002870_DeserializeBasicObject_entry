using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class LobSystemInstanceBuilder : MetadataObjectBuilder
{
	private const string ColNameLobSystemId = "SystemId";

	private static Type lobSystemInstanceType = typeof(LobSystemInstance);

	private static FieldInfo lobSystemIdField = lobSystemInstanceType.GetField("lobSystemId", BindingFlags.Instance | BindingFlags.NonPublic);

	internal LobSystemInstanceBuilder()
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
		lobSystemIdField.SetValue(s, Convert.ToUInt32((int)sqlReader["SystemId"]));
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987635u, ULSCat.msoulscat_SPS_BusinessData, "Materialized LobSystemInstance fields");
		}
	}
}
