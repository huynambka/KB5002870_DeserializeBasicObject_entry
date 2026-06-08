using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class MethodBuilder : MetadataObjectBuilder
{
	private const string ColNameDataClassId = "ClassId";

	private const string ColNameIsStatic = "IsStatic";

	private static Type methodType = typeof(Method);

	private static FieldInfo dataClassIdField = methodType.GetField("dataClassId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isStaticField = methodType.GetField("isStatic", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MethodBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["ClassId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "DataClassId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["ClassId"]);
		dataClassIdField.SetValue(s, num);
		isStaticField.SetValue(s, (bool)sqlReader["IsStatic"]);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987639u, ULSCat.msoulscat_SPS_BusinessData, "Materialized Method fields");
		}
	}
}
