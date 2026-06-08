using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200380E RID: 14350
	internal class ActionBuilder : MetadataObjectBuilder
	{
		// Token: 0x0602121F RID: 135711 RVA: 0x00B7F4EE File Offset: 0x00B7D6EE
		internal ActionBuilder()
		{
		}

		// Token: 0x06021220 RID: 135712 RVA: 0x00B7F4F8 File Offset: 0x00B7D6F8
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			base.MaterializeInto(s, mds);
			ActionStruct actionStruct = mds as ActionStruct;
			if (actionStruct.EntityId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "EntityId", ExceptionHelper.Instance);
			}
			ActionBuilder.entityField.SetValue(s, Entity.GetById(actionStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
			if (actionStruct.Position > 0)
			{
				ActionBuilder.positionField.SetValue(s, actionStruct.Position);
				ActionBuilder.isOpenedInNewWindowField.SetValue(s, actionStruct.IsOpenedInNewWindow);
				ActionBuilder.urlField.SetValue(s, actionStruct.Url);
				ActionBuilder.imageUrlField.SetValue(s, actionStruct.ImageUrl);
				ULS.SendTraceTag(962998840U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Action fields");
				return;
			}
			throw new InvalidMetadataObjectException(s, "Position", ExceptionHelper.Instance);
		}

		// Token: 0x0401AE39 RID: 110137
		private static Type actionType = typeof(Action);

		// Token: 0x0401AE3A RID: 110138
		private static FieldInfo entityField = ActionBuilder.actionType.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE3B RID: 110139
		private static FieldInfo positionField = ActionBuilder.actionType.GetField("position", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE3C RID: 110140
		private static FieldInfo isOpenedInNewWindowField = ActionBuilder.actionType.GetField("isOpenedInNewWindow", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE3D RID: 110141
		private static FieldInfo urlField = ActionBuilder.actionType.GetField("url", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE3E RID: 110142
		private static FieldInfo imageUrlField = ActionBuilder.actionType.GetField("imageUrl", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
