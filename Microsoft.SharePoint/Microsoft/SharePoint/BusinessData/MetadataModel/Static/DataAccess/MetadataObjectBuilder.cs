using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200380D RID: 14349
	internal class MetadataObjectBuilder
	{
		// Token: 0x0602121C RID: 135708 RVA: 0x00B7F409 File Offset: 0x00B7D609
		internal MetadataObjectBuilder()
		{
		}

		// Token: 0x0602121D RID: 135709 RVA: 0x00B7F414 File Offset: 0x00B7D614
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal virtual void MaterializeInto(MetadataObject mo, MetadataObjectStruct mos)
		{
			if (mos.Id < 1U)
			{
				throw new InvalidMetadataObjectException(mo, "Id", ExceptionHelper.Instance);
			}
			MetadataObjectBuilder.idField.SetValue(mo, mos.Id);
			MetadataObjectBuilder.nameField.SetValue(mo, mos.Name);
			MetadataObjectBuilder.isCachedField.SetValue(mo, mos.IsCached);
			ULS.SendTraceTag(962998900U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized MetadataObject fields");
		}

		// Token: 0x0401AE34 RID: 110132
		internal static int dbgMaterializationSleepTime;

		// Token: 0x0401AE35 RID: 110133
		private static Type metadataObjectType = typeof(MetadataObject);

		// Token: 0x0401AE36 RID: 110134
		private static FieldInfo idField = MetadataObjectBuilder.metadataObjectType.GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE37 RID: 110135
		private static FieldInfo nameField = MetadataObjectBuilder.metadataObjectType.GetField("name", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE38 RID: 110136
		private static FieldInfo isCachedField = MetadataObjectBuilder.metadataObjectType.GetField("isCached", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
