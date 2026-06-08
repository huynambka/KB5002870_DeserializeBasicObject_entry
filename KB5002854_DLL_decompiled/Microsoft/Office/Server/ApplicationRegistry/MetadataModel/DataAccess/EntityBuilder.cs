using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class EntityBuilder : DataClassBuilder
{
	private const string ColNameEstimatedInstanceCount = "EstimatedInstanceCount";

	private static Type entityType = typeof(Entity);

	private static FieldInfo estimatedInstanceCountField = entityType.GetField("estimatedInstanceCount", BindingFlags.Instance | BindingFlags.NonPublic);

	internal EntityBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["EstimatedInstanceCount"] < 0)
		{
			throw new InvalidMetadataObjectException(s, "EstimatedInstanceCount");
		}
		uint num = Convert.ToUInt32((int)sqlReader["EstimatedInstanceCount"]);
		estimatedInstanceCountField.SetValue(s, num);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987447u, ULSCat.msoulscat_SPS_BusinessData, "Materialized Entity fields");
		}
	}
}
