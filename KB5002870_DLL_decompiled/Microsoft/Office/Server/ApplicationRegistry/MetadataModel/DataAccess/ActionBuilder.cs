using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class ActionBuilder : MetadataObjectBuilder
{
	private const string ColNameEntityId = "EntityId";

	private const string ColNamePosition = "Position";

	private const string ColNameIsDisplayed = "IsDisplayed";

	private const string ColNameIsOpenedInNewWindow = "IsOpenedInNewWindow";

	private const string ColNameUrl = "Url";

	private const string ColNameImageUrl = "Icon";

	private static Type actionType = typeof(Action);

	private static FieldInfo entityIdField = actionType.GetField("entityId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo positionField = actionType.GetField("position", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isOpenedInNewWindowField = actionType.GetField("isOpenedInNewWindow", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo urlField = actionType.GetField("url", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo imageUrlField = actionType.GetField("imageUrl", BindingFlags.Instance | BindingFlags.NonPublic);

	internal ActionBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["EntityId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "EntityId");
		}
		entityIdField.SetValue(s, Convert.ToUInt32((int)sqlReader["EntityId"]));
		byte b = (byte)sqlReader["Position"];
		if (b > 0)
		{
			positionField.SetValue(s, b);
			isOpenedInNewWindowField.SetValue(s, (bool)sqlReader["IsOpenedInNewWindow"]);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987437u, ULSCat.msoulscat_SPS_BusinessData, "Materialized Action fields");
			}
			urlField.SetValue(s, (string)sqlReader["Url"]);
			if (sqlReader["Icon"] == DBNull.Value || sqlReader["Icon"] == null)
			{
				imageUrlField.SetValue(s, null);
			}
			else
			{
				imageUrlField.SetValue(s, (string)sqlReader["Icon"]);
			}
			return;
		}
		throw new InvalidMetadataObjectException(s, "Position");
	}
}
