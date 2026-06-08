using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class ActionBuilder : MetadataObjectBuilder
{
	private static Type actionType = typeof(Action);

	private static FieldInfo entityField = actionType.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo positionField = actionType.GetField("position", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isOpenedInNewWindowField = actionType.GetField("isOpenedInNewWindow", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo urlField = actionType.GetField("url", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo imageUrlField = actionType.GetField("imageUrl", BindingFlags.Instance | BindingFlags.NonPublic);

	internal ActionBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		base.MaterializeInto(s, mds);
		ActionStruct actionStruct = mds as ActionStruct;
		if (actionStruct.EntityId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "EntityId", ExceptionHelper.Instance);
		}
		entityField.SetValue(s, Entity.GetById(actionStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
		if (actionStruct.Position > 0)
		{
			positionField.SetValue(s, actionStruct.Position);
			isOpenedInNewWindowField.SetValue(s, actionStruct.IsOpenedInNewWindow);
			urlField.SetValue(s, actionStruct.Url);
			imageUrlField.SetValue(s, actionStruct.ImageUrl);
			ULS.SendTraceTag(962998840u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Action fields");
			return;
		}
		throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "Position", ExceptionHelper.Instance);
	}
}
