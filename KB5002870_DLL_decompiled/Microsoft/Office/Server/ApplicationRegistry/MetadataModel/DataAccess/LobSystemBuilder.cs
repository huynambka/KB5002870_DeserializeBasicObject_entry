using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class LobSystemBuilder : MetadataObjectBuilder
{
	private const string SpGetSystemById = "proc_ar_GetSystemById";

	private const string ColNameLobSystemUtilityTypeName = "SystemUtilityTypeName";

	private const string ColNameLobSystemEntityTypeName = "SystemEntityTypeName";

	private const string ColNameLobSystemConnectionManagerTypeName = "ConnectionFactoryTypeName";

	private static Type lobSystemType = typeof(LobSystem);

	private static FieldInfo lobSystemUtilityTypeField = lobSystemType.GetField("lobSystemUtilityType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemEntityTypeField = lobSystemType.GetField("lobSystemEntityType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemEntityConstructorSharedField = lobSystemType.GetField("lobSystemEntityConstructorShared", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemEntityConstructorIndividualField = lobSystemType.GetField("lobSystemEntityConstructorIndividual", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemConnectionManagerTypeField = lobSystemType.GetField("lobSystemConnectionManagerType", BindingFlags.Instance | BindingFlags.NonPublic);

	internal LobSystemBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		try
		{
			Type type = Type.GetType((string)sqlReader["SystemUtilityTypeName"], throwOnError: true);
			lobSystemUtilityTypeField.SetValue(s, type);
		}
		catch (TypeLoadException inner)
		{
			throw new InvalidMetadataObjectException(null, inner, s, "LobSystemUtilityTypeName");
		}
		catch (FileNotFoundException inner2)
		{
			throw new InvalidMetadataObjectException(null, inner2, s, "LobSystemUtilityTypeName");
		}
		catch (FileLoadException inner3)
		{
			throw new InvalidMetadataObjectException(null, inner3, s, "LobSystemUtilityTypeName");
		}
		catch (ArgumentException inner4)
		{
			throw new InvalidMetadataObjectException(null, inner4, s, "LobSystemUtilityTypeName");
		}
		Type type2 = null;
		try
		{
			type2 = Type.GetType((string)sqlReader["SystemEntityTypeName"], throwOnError: true);
			lobSystemEntityTypeField.SetValue(s, type2);
		}
		catch (TypeLoadException inner5)
		{
			throw new InvalidMetadataObjectException(null, inner5, s, "LobSystemEntityTypeName");
		}
		catch (FileNotFoundException inner6)
		{
			throw new InvalidMetadataObjectException(null, inner6, s, "LobSystemEntityTypeName");
		}
		catch (FileLoadException inner7)
		{
			throw new InvalidMetadataObjectException(null, inner7, s, "LobSystemEntityTypeName");
		}
		catch (ArgumentException inner8)
		{
			throw new InvalidMetadataObjectException(null, inner8, s, "LobSystemEntityTypeName");
		}
		try
		{
			ConstructorInfo constructor = type2.GetConstructor(new Type[2]
			{
				typeof(SharedEntityState),
				typeof(object)
			});
			if (constructor == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8711), new object[1] { s.Id }), s, "LobSystemEntityTypeName");
			}
			lobSystemEntityConstructorSharedField.SetValue(s, constructor);
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8976), new object[1] { s.Id }));
		}
		try
		{
			ConstructorInfo constructor2 = type2.GetConstructor(new Type[4]
			{
				typeof(Entity),
				typeof(TypeDescriptor),
				typeof(object),
				typeof(LobSystemInstance)
			});
			if (constructor2 == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8711), new object[1] { s.Id }), s, "LobSystemEntityTypeName");
			}
			lobSystemEntityConstructorIndividualField.SetValue(s, constructor2);
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8976), new object[1] { s.Id }));
		}
		try
		{
			Type type3 = Type.GetType((string)sqlReader["ConnectionFactoryTypeName"], throwOnError: true);
			lobSystemConnectionManagerTypeField.SetValue(s, type3);
		}
		catch (TypeLoadException inner9)
		{
			throw new InvalidMetadataObjectException(null, inner9, s, "LobSystemConnectionManagerTypeName");
		}
		catch (FileNotFoundException inner10)
		{
			throw new InvalidMetadataObjectException(null, inner10, s, "LobSystemConnectionManagerTypeName");
		}
		catch (FileLoadException inner11)
		{
			throw new InvalidMetadataObjectException(null, inner11, s, "LobSystemConnectionManagerTypeName");
		}
		catch (ArgumentException inner12)
		{
			throw new InvalidMetadataObjectException(null, inner12, s, "LobSystemConnectionManagerTypeName");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987634u, ULSCat.msoulscat_SPS_BusinessData, "Materialized LobSystem fields");
		}
	}
}
