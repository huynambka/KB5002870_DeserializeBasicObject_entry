using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class AssociationGroupBuilder : MetadataObjectBuilder
{
	private static Type associationGroupType = typeof(AssociationGroup);

	private static FieldInfo entityField = associationGroupType.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic);

	internal AssociationGroupBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		AssociationGroupStruct associationGroupStruct = mds as AssociationGroupStruct;
		base.MaterializeInto(s, mds);
		if (associationGroupStruct.EntityId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "EntityId", ExceptionHelper.Instance);
		}
		entityField.SetValue(s, Entity.GetById(associationGroupStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
		ULS.SendTraceTag(1647866228u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized AssociationGroup fields");
	}
}
