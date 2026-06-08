using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003816 RID: 14358
	internal class AssociationGroupBuilder : MetadataObjectBuilder
	{
		// Token: 0x0602123D RID: 135741 RVA: 0x00B7FD2E File Offset: 0x00B7DF2E
		internal AssociationGroupBuilder()
		{
		}

		// Token: 0x0602123E RID: 135742 RVA: 0x00B7FD38 File Offset: 0x00B7DF38
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			AssociationGroupStruct associationGroupStruct = mds as AssociationGroupStruct;
			base.MaterializeInto(s, mds);
			if (associationGroupStruct.EntityId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "EntityId", ExceptionHelper.Instance);
			}
			AssociationGroupBuilder.entityField.SetValue(s, Entity.GetById(associationGroupStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
			ULS.SendTraceTag(1647866228U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized AssociationGroup fields");
		}

		// Token: 0x0401AE49 RID: 110153
		private static Type associationGroupType = typeof(AssociationGroup);

		// Token: 0x0401AE4A RID: 110154
		private static FieldInfo entityField = AssociationGroupBuilder.associationGroupType.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
