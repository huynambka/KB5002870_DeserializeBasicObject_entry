using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class ParameterBuilder : MetadataObjectBuilder
{
	private const string ColNameMethodId = "MethodId";

	private const string ColNameOrdinalNumber = "OrdinalNumber";

	private const string ColNameDirection = "Direction";

	private const string ColNameTypeReflectorTypeName = "TypeReflectorTypeName";

	private static Type parameterType = typeof(Parameter);

	private static FieldInfo methodIdField = parameterType.GetField("methodId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo ordinalNumberField = parameterType.GetField("ordinalNumber", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo directionField = parameterType.GetField("direction", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo typeReflectorField = parameterType.GetField("typeReflector", BindingFlags.Instance | BindingFlags.NonPublic);

	internal ParameterBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["MethodId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "MethodId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["MethodId"]);
		methodIdField.SetValue(s, num);
		byte b = (byte)sqlReader["OrdinalNumber"];
		if (b >= 0)
		{
			ordinalNumberField.SetValue(s, b);
			int num2 = Convert.ToInt32((byte)sqlReader["Direction"]);
			if (Enum.IsDefined(typeof(DirectionType), num2))
			{
				directionField.SetValue(s, Enum.ToObject(typeof(DirectionType), num2));
				try
				{
					Type type = Type.GetType((string)sqlReader["TypeReflectorTypeName"], throwOnError: true);
					object obj = null;
					try
					{
						obj = Activator.CreateInstance(type);
					}
					catch (TargetInvocationException ex)
					{
						if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(925987682u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating TypeReflector Type: " + type.AssemblyQualifiedName);
							Exception ex2 = ex;
							int num3 = 1;
							while (ex2 != null)
							{
								PortalLog.LogStringTag(925987683u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num3 + ": ");
								PortalLog.LogStringTag(925987684u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
								ex2 = ex2.InnerException;
								num3 = checked(num3 + 1);
							}
						}
						throw ex.InnerException;
					}
					if (!(obj is ITypeReflector))
					{
						throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8983), s, "TypeReflectorTypeName");
					}
					typeReflectorField.SetValue(s, obj);
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, s, "TypeReflectorTypeName");
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, s, "TypeReflectorTypeName");
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, s, "TypeReflectorTypeName");
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, s, "TypeReflectorTypeName");
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987685u, ULSCat.msoulscat_SPS_BusinessData, "Materialized Parameter fields");
				}
				return;
			}
			throw new InvalidMetadataObjectException(s, "Direction");
		}
		throw new InvalidMetadataObjectException(s, "OrdinalNumber");
	}
}
