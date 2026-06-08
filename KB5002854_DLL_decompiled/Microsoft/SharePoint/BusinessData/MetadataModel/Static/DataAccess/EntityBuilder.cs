using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class EntityBuilder : DataClassBuilder
{
	private static Type entityType = typeof(Entity);

	private static FieldInfo estimatedInstanceCountField = entityType.GetField("estimatedInstanceCount", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo defaultOperationModeField = entityType.GetField("defaultOperationMode", BindingFlags.Instance | BindingFlags.NonPublic);

	internal EntityBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		EntityStruct entityStruct = mds as EntityStruct;
		base.MaterializeInto(s, (MetadataObjectStruct)entityStruct);
		if (entityStruct.EstimatedInstanceCount < 0)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "EstimatedInstanceCount", ExceptionHelper.Instance);
		}
		estimatedInstanceCountField.SetValue(s, entityStruct.EstimatedInstanceCount);
		if ((int)entityStruct.CacheUsage == 0)
		{
			entityStruct.CacheUsage = (CacheUsage)1;
		}
		defaultOperationModeField.SetValue(s, (object)new OperationMode(entityStruct.CacheUsage));
		ULS.SendTraceTag(962998888u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Entity fields");
	}
}
