using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class ActionParameterBuilder : MetadataObjectBuilder
{
	private static Type actionParameterType = typeof(ActionParameter);

	private static FieldInfo indexField = actionParameterType.GetField("index", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo actionField = actionParameterType.GetField("action", BindingFlags.Instance | BindingFlags.NonPublic);

	internal ActionParameterBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ActionParameterStruct actionParameterStruct = mds as ActionParameterStruct;
		base.MaterializeInto(s, mds);
		if (actionParameterStruct.ActionId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "actionId", ExceptionHelper.Instance);
		}
		actionField.SetValue(s, Action.GetById(actionParameterStruct.ActionId, s.MetadataCatalog.MaterializerFactory));
		if (actionParameterStruct.Index < 0)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "index", ExceptionHelper.Instance);
		}
		indexField.SetValue(s, actionParameterStruct.Index);
		ULS.SendTraceTag(962998881u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized ActionParameter fields");
	}
}
