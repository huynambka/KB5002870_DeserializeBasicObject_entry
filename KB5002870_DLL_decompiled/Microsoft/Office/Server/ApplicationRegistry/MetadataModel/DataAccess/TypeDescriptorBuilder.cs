using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class TypeDescriptorBuilder : MetadataObjectBuilder
{
	private const string ColNameParameterId = "ParameterId";

	private const string ColNameParentTypeDescriptorId = "ParentTypeDescriptorId";

	private const string ColNameTypeName = "TypeName";

	private const string ColNameInterpretedTypeName = "InterpretedTypeName";

	private const string ColNameContainsIdentifier = "ContainsIdentifier";

	private const string ColNameIdentifierId = "IdentifierId";

	private const string ColNameContainsFilterDescriptor = "ContainsFilterDescriptor";

	private const string ColNameFilterDescriptorId = "FilterDescriptorId";

	private const string ColNameIsCollection = "IsCollection";

	private static Type typeDescriptorType = typeof(TypeDescriptor);

	private static FieldInfo parameterIdField = typeDescriptorType.GetField("parameterId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo parentTypeDescriptorIdField = typeDescriptorType.GetField("parentTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo typeNameField = typeDescriptorType.GetField("typeName", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo interpretedTypeNameField = typeDescriptorType.GetField("interpretedTypeName", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo containsIdentifierField = typeDescriptorType.GetField("containsIdentifier", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo identifierIdField = typeDescriptorType.GetField("identifierId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo containsFilterDescriptorField = typeDescriptorType.GetField("containsFilterDescriptor", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterDescriptorIdField = typeDescriptorType.GetField("filterDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isCollectionField = typeDescriptorType.GetField("isCollection", BindingFlags.Instance | BindingFlags.NonPublic);

	internal TypeDescriptorBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["ParameterId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "ParameterId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["ParameterId"]);
		parameterIdField.SetValue(s, num);
		if (sqlReader["ParentTypeDescriptorId"] != DBNull.Value && sqlReader["ParentTypeDescriptorId"] != null)
		{
			if ((int)sqlReader["ParentTypeDescriptorId"] < 1 || (int)sqlReader["ParentTypeDescriptorId"] == s.Id)
			{
				throw new InvalidMetadataObjectException(s, "ParentTypeDescriptorId");
			}
			uint num2 = Convert.ToUInt32((int)sqlReader["ParentTypeDescriptorId"]);
			parentTypeDescriptorIdField.SetValue(s, num2);
		}
		else
		{
			parentTypeDescriptorIdField.SetValue(s, 0u);
		}
		typeNameField.SetValue(s, (string)sqlReader["TypeName"]);
		interpretedTypeNameField.SetValue(s, (string)sqlReader["InterpretedTypeName"]);
		containsIdentifierField.SetValue(s, (bool)sqlReader["ContainsIdentifier"]);
		if (sqlReader["IdentifierId"] != DBNull.Value && sqlReader["IdentifierId"] != null)
		{
			if ((int)sqlReader["IdentifierId"] < 1)
			{
				throw new InvalidMetadataObjectException(s, "IdentifierId");
			}
			if (!(bool)sqlReader["ContainsIdentifier"])
			{
				throw new InvalidMetadataObjectException(s, "ContainsIdentifier");
			}
			uint num3 = Convert.ToUInt32((int)sqlReader["IdentifierId"]);
			identifierIdField.SetValue(s, num3);
		}
		else
		{
			identifierIdField.SetValue(s, 0u);
		}
		containsFilterDescriptorField.SetValue(s, (bool)sqlReader["ContainsFilterDescriptor"]);
		if (sqlReader["FilterDescriptorId"] != DBNull.Value && sqlReader["FilterDescriptorId"] != null)
		{
			if ((int)sqlReader["FilterDescriptorId"] < 1)
			{
				throw new InvalidMetadataObjectException(s, "FilterDescriptorId");
			}
			if (!(bool)sqlReader["ContainsFilterDescriptor"])
			{
				throw new InvalidMetadataObjectException(s, "ContainsFilterDescriptor");
			}
			uint num4 = Convert.ToUInt32((int)sqlReader["FilterDescriptorId"]);
			filterDescriptorIdField.SetValue(s, num4);
		}
		else
		{
			filterDescriptorIdField.SetValue(s, 0u);
		}
		isCollectionField.SetValue(s, (bool)sqlReader["IsCollection"]);
		ValidateIdentifierId((TypeDescriptor)s);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987687u, ULSCat.msoulscat_SPS_BusinessData, "Materialized TypeDescriptor fields");
		}
	}

	protected virtual void ValidateIdentifierId(TypeDescriptor s)
	{
		if (s.IsIdentifierSet)
		{
			Identifier identifier = s.GetIdentifier();
			Type type = null;
			try
			{
				type = Type.GetType(s.TypeName, throwOnError: true);
			}
			catch (TypeLoadException inner)
			{
				throw new InvalidMetadataObjectException(null, inner, s, "TypeName");
			}
			catch (FileNotFoundException inner2)
			{
				throw new InvalidMetadataObjectException(null, inner2, s, "TypeName");
			}
			catch (FileLoadException inner3)
			{
				throw new InvalidMetadataObjectException(null, inner3, s, "TypeName");
			}
			catch (ArgumentException inner4)
			{
				throw new InvalidMetadataObjectException(null, inner4, s, "TypeName");
			}
			try
			{
				Type.GetType(s.InterpretedTypeName, throwOnError: true);
			}
			catch (TypeLoadException inner5)
			{
				throw new InvalidMetadataObjectException(null, inner5, s, "InterpretedTypeName");
			}
			catch (FileNotFoundException inner6)
			{
				throw new InvalidMetadataObjectException(null, inner6, s, "InterpretedTypeName");
			}
			catch (FileLoadException inner7)
			{
				throw new InvalidMetadataObjectException(null, inner7, s, "InterpretedTypeName");
			}
			catch (ArgumentException inner8)
			{
				throw new InvalidMetadataObjectException(null, inner8, s, "InterpretedTypeName");
			}
			if (identifier.IdentifierType != type)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8765), new object[3] { s.Name, s.Id, s.TypeName }), s, "TypeName");
			}
		}
	}
}
