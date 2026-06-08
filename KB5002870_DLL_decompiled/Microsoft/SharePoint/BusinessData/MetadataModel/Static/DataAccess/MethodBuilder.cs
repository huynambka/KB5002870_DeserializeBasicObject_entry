using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class MethodBuilder : MetadataObjectBuilder
{
	private static Type methodType = typeof(Method);

	private static FieldInfo dataClassField = methodType.GetField("dataClass", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isStaticField = methodType.GetField("isStatic", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobNameField = methodType.GetField("lobName", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MethodBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MethodStruct methodStruct = mds as MethodStruct;
		base.MaterializeInto(s, mds);
		if (methodStruct.EntityId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "DataClassId", ExceptionHelper.Instance);
		}
		dataClassField.SetValue(s, DataClass.GetById(methodStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
		isStaticField.SetValue(s, methodStruct.IsStatic);
		lobNameField.SetValue(s, methodStruct.LobName);
		ULS.SendTraceTag(962998901u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Method fields");
	}
}
