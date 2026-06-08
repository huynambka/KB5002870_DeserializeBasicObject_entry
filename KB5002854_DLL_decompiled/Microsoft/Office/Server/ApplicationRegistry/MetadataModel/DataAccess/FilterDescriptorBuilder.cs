using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class FilterDescriptorBuilder : MetadataObjectBuilder
{
	private const string ColNameMethodId = "MethodId";

	private const string ColNameTypeName = "TypeName";

	private static Type filterDescriptorType = typeof(FilterDescriptor);

	private static FieldInfo methodIdField = filterDescriptorType.GetField("methodId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterTypeField = filterDescriptorType.GetField("filterType", BindingFlags.Instance | BindingFlags.NonPublic);

	internal FilterDescriptorBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject mo, SqlDataReader sqlReader)
	{
		base.MaterializeInto(mo, sqlReader);
		if ((int)sqlReader["MethodId"] < 1)
		{
			throw new InvalidMetadataObjectException(mo, "MethodId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["MethodId"]);
		methodIdField.SetValue(mo, num);
		try
		{
			Type type = Type.GetType((string)sqlReader["TypeName"], throwOnError: true);
			filterTypeField.SetValue(mo, type);
			if (!type.IsSubclassOf(typeof(FilterBase)))
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8972), mo, "FilterType");
			}
		}
		catch (TypeLoadException inner)
		{
			throw new InvalidMetadataObjectException(null, inner, mo, "FilterType");
		}
		catch (FileNotFoundException inner2)
		{
			throw new InvalidMetadataObjectException(null, inner2, mo, "FilterType");
		}
		catch (FileLoadException inner3)
		{
			throw new InvalidMetadataObjectException(null, inner3, mo, "FilterType");
		}
		catch (ArgumentException inner4)
		{
			throw new InvalidMetadataObjectException(null, inner4, mo, "FilterType");
		}
	}
}
