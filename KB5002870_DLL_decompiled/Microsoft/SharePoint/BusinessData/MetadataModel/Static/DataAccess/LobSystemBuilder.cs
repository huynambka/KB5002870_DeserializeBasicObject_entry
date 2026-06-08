using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class LobSystemBuilder : MetadataObjectBuilder
{
	private static Type lobSystemType = typeof(LobSystem);

	private static FieldInfo lobSystemTypeField = lobSystemType.GetField("lobSystemType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemUtilityTypeField = lobSystemType.GetField("lobSystemUtilityType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobSystemConnectionManagerTypeField = lobSystemType.GetField("lobSystemConnectionManagerType", BindingFlags.Instance | BindingFlags.NonPublic);

	internal LobSystemBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		LobSystemStruct lobSystemStruct = mds as LobSystemStruct;
		base.MaterializeInto(s, lobSystemStruct);
		SystemType systemType = lobSystemStruct.SystemType;
		lobSystemTypeField.SetValue(s, systemType);
		try
		{
			SystemType val = systemType;
			switch (val - 1)
			{
			case 0:
				lobSystemUtilityTypeField.SetValue(s, typeof(DbSystemUtility));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(DbConnectionManager));
				break;
			case 8:
				lobSystemUtilityTypeField.SetValue(s, typeof(DotNetAssemblySystemUtility));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(DotNetAssemblyConnectionManager));
				break;
			case 7:
				lobSystemUtilityTypeField.SetValue(s, typeof(WcfSystemUtility));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(WcfConnectionManager));
				break;
			case 9:
				lobSystemUtilityTypeField.SetValue(s, typeof(ODataSystemUtility));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(ODataConnectionManager));
				break;
			case 1:
				lobSystemUtilityTypeField.SetValue(s, typeof(WebServiceSystemUtility));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(WebServiceConnectionManager));
				break;
			case 5:
			{
				object obj = null;
				if (!((IReadOnlyDictionary<string, object>)(object)s.GetProperties()).TryGetValue("SystemUtilityTypeName", ref obj))
				{
					throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_MissingCustomSystemUtilityTypeNameProperty"), new object[1] { s.Name }));
				}
				string text = obj as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_InvalidCustomSystemUtilityTypeNameProperty"), new object[1] { s.Name }));
				}
				lobSystemUtilityTypeField.SetValue(s, Type.GetType(text, throwOnError: true));
				lobSystemConnectionManagerTypeField.SetValue(s, typeof(NullConnectionManager));
				break;
			}
			case 2:
			case 3:
			case 4:
			case 6:
				break;
			}
		}
		catch (TypeLoadException ex)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex, (IMetadataObject)(object)s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
		}
		catch (FileNotFoundException ex2)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex2, (IMetadataObject)(object)s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
		}
		catch (FileLoadException ex3)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex3, (IMetadataObject)(object)s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
		}
		catch (ArgumentException ex4)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex4, (IMetadataObject)(object)s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998896u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized LobSystem fields");
	}
}
