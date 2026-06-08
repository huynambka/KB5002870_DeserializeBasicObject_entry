using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381B RID: 14363
	internal class DataClassBuilder : MetadataObjectBuilder
	{
		// Token: 0x06021260 RID: 135776 RVA: 0x00B8055C File Offset: 0x00B7E75C
		internal DataClassBuilder()
		{
		}

		// Token: 0x06021261 RID: 135777 RVA: 0x00B80564 File Offset: 0x00B7E764
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			DataClassStruct dataClassStruct = mds as DataClassStruct;
			base.MaterializeInto(s, mds);
			if (dataClassStruct.LobSystemId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "LobSystemId", ExceptionHelper.Instance);
			}
			DataClassBuilder.lobSystemField.SetValue(s, LobSystem.GetById(dataClassStruct.LobSystemId, s.MetadataCatalog.MaterializerFactory));
			DataClassBuilder.versionField.SetValue(s, dataClassStruct.Version);
			DataClassBuilder.activeField.SetValue(s, dataClassStruct.Active);
			DataClassBuilder.namespaceField.SetValue(s, dataClassStruct.Namespace);
			ULS.SendTraceTag(962998886U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized DataClass fields");
		}

		// Token: 0x0401AE4C RID: 110156
		private static Type dataClassType = typeof(DataClass);

		// Token: 0x0401AE4D RID: 110157
		private static FieldInfo lobSystemField = DataClassBuilder.dataClassType.GetField("lobSystem", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE4E RID: 110158
		private static FieldInfo versionField = DataClassBuilder.dataClassType.GetField("version", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE4F RID: 110159
		private static FieldInfo activeField = DataClassBuilder.dataClassType.GetField("active", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE50 RID: 110160
		private static FieldInfo namespaceField = DataClassBuilder.dataClassType.GetField("namespace", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
