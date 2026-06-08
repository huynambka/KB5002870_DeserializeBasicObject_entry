using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003820 RID: 14368
	internal class EntityBuilder : DataClassBuilder
	{
		// Token: 0x06021274 RID: 135796 RVA: 0x00B80A84 File Offset: 0x00B7EC84
		internal EntityBuilder()
		{
		}

		// Token: 0x06021275 RID: 135797 RVA: 0x00B80A8C File Offset: 0x00B7EC8C
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			EntityStruct entityStruct = mds as EntityStruct;
			base.MaterializeInto(s, entityStruct);
			if (entityStruct.EstimatedInstanceCount < 0U)
			{
				throw new InvalidMetadataObjectException(s, "EstimatedInstanceCount", ExceptionHelper.Instance);
			}
			EntityBuilder.estimatedInstanceCountField.SetValue(s, entityStruct.EstimatedInstanceCount);
			if (entityStruct.CacheUsage == CacheUsage.Default)
			{
				entityStruct.CacheUsage = CacheUsage.Online;
			}
			EntityBuilder.defaultOperationModeField.SetValue(s, new OperationMode(entityStruct.CacheUsage));
			ULS.SendTraceTag(962998888U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Entity fields");
		}

		// Token: 0x0401AE53 RID: 110163
		private static Type entityType = typeof(Entity);

		// Token: 0x0401AE54 RID: 110164
		private static FieldInfo estimatedInstanceCountField = EntityBuilder.entityType.GetField("estimatedInstanceCount", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE55 RID: 110165
		private static FieldInfo defaultOperationModeField = EntityBuilder.entityType.GetField("defaultOperationMode", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
