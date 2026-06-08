using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class ActionParameterBuilder : MetadataObjectBuilder
{
	private const string ColNameIndex = "Index";

	private const string ColNameActionId = "ActionId";

	private static Type actionParameterType = typeof(ActionParameter);

	private static FieldInfo indexField = actionParameterType.GetField("index", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo actionIdField = actionParameterType.GetField("actionId", BindingFlags.Instance | BindingFlags.NonPublic);

	internal ActionParameterBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["ActionId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "actionId");
		}
		actionIdField.SetValue(s, Convert.ToUInt32((int)sqlReader["ActionId"]));
		if ((byte)sqlReader["Index"] < 0)
		{
			throw new InvalidMetadataObjectException(s, "index");
		}
		indexField.SetValue(s, (byte)sqlReader["Index"]);
	}
}
