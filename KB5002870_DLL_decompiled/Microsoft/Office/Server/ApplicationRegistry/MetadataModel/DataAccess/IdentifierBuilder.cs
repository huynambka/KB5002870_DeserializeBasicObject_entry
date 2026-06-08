using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class IdentifierBuilder : MetadataObjectBuilder
{
	private const string ColNameEntityId = "EntityId";

	private const string ColNameTypeName = "TypeName";

	private const string ColNameOrdinalNumber = "OrdinalNumber";

	private static Type identifierType = typeof(Identifier);

	private static FieldInfo entityIdField = identifierType.GetField("entityId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo identifierTypeField = identifierType.GetField("identifierType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo ordinalNumberField = identifierType.GetField("ordinalNumber", BindingFlags.Instance | BindingFlags.NonPublic);

	internal IdentifierBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject mo, SqlDataReader sqlReader)
	{
		base.MaterializeInto(mo, sqlReader);
		if ((int)sqlReader["EntityId"] < 1)
		{
			throw new InvalidMetadataObjectException(mo, "EntityId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["EntityId"]);
		entityIdField.SetValue(mo, num);
		try
		{
			Type type = Type.GetType((string)sqlReader["TypeName"], throwOnError: true);
			identifierTypeField.SetValue(mo, type);
			if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(string)) && !(type == typeof(DateTime)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(decimal)) && !(type == typeof(char)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(Guid)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8688), new object[1] { type.FullName }), mo, "IdentifierType");
			}
		}
		catch (TypeLoadException inner)
		{
			throw new InvalidMetadataObjectException(null, inner, mo, "IdentifierType");
		}
		catch (FileNotFoundException inner2)
		{
			throw new InvalidMetadataObjectException(null, inner2, mo, "IdentifierType");
		}
		catch (FileLoadException inner3)
		{
			throw new InvalidMetadataObjectException(null, inner3, mo, "IdentifierType");
		}
		catch (ArgumentException inner4)
		{
			throw new InvalidMetadataObjectException(null, inner4, mo, "IdentifierType");
		}
		byte b = (byte)sqlReader["OrdinalNumber"];
		if (b >= 0)
		{
			ordinalNumberField.SetValue(mo, b);
			return;
		}
		throw new InvalidMetadataObjectException(mo, "OrdinalNumber");
	}
}
