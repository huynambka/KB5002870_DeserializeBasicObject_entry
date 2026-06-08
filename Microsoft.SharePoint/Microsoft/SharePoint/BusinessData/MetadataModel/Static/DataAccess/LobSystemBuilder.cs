using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003831 RID: 14385
	internal class LobSystemBuilder : MetadataObjectBuilder
	{
		// Token: 0x060212C3 RID: 135875 RVA: 0x00B81D2D File Offset: 0x00B7FF2D
		internal LobSystemBuilder()
		{
		}

		// Token: 0x060212C4 RID: 135876 RVA: 0x00B81D38 File Offset: 0x00B7FF38
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			LobSystemStruct lobSystemStruct = mds as LobSystemStruct;
			base.MaterializeInto(s, lobSystemStruct);
			SystemType systemType = lobSystemStruct.SystemType;
			LobSystemBuilder.lobSystemTypeField.SetValue(s, systemType);
			try
			{
				switch (systemType)
				{
				case SystemType.Database:
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, typeof(DbSystemUtility));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(DbConnectionManager));
					break;
				case SystemType.WebService:
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, typeof(WebServiceSystemUtility));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(WebServiceConnectionManager));
					break;
				case SystemType.Custom:
				{
					object obj = null;
					if (!s.GetProperties().TryGetValue("SystemUtilityTypeName", out obj))
					{
						throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_MissingCustomSystemUtilityTypeNameProperty"), new object[] { s.Name }));
					}
					string text = obj as string;
					if (string.IsNullOrEmpty(text))
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_InvalidCustomSystemUtilityTypeNameProperty"), new object[] { s.Name }));
					}
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, Type.GetType(text, true));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(NullConnectionManager));
					break;
				}
				case SystemType.Wcf:
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, typeof(WcfSystemUtility));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(WcfConnectionManager));
					break;
				case SystemType.DotNetAssembly:
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, typeof(DotNetAssemblySystemUtility));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(DotNetAssemblyConnectionManager));
					break;
				case SystemType.OData:
					LobSystemBuilder.lobSystemUtilityTypeField.SetValue(s, typeof(ODataSystemUtility));
					LobSystemBuilder.lobSystemConnectionManagerTypeField.SetValue(s, typeof(ODataConnectionManager));
					break;
				}
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataObjectException(null, ex, s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataObjectException(null, ex2, s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataObjectException(null, ex3, s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataObjectException(null, ex4, s, "LobSystemUtilityTypeName", ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998896U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized LobSystem fields");
		}

		// Token: 0x0401AE60 RID: 110176
		private static Type lobSystemType = typeof(LobSystem);

		// Token: 0x0401AE61 RID: 110177
		private static FieldInfo lobSystemTypeField = LobSystemBuilder.lobSystemType.GetField("lobSystemType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE62 RID: 110178
		private static FieldInfo lobSystemUtilityTypeField = LobSystemBuilder.lobSystemType.GetField("lobSystemUtilityType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE63 RID: 110179
		private static FieldInfo lobSystemConnectionManagerTypeField = LobSystemBuilder.lobSystemType.GetField("lobSystemConnectionManagerType", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
