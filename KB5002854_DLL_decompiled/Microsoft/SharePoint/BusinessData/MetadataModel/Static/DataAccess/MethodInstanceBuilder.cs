using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class MethodInstanceBuilder : MetadataObjectBuilder
{
	private static Type methodInstanceDotNetType = typeof(MethodInstance);

	private static FieldInfo methodField = methodInstanceDotNetType.GetField("method", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo returnTypeDescriptorIdField = methodInstanceDotNetType.GetField("returnTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo methodInstanceTypeField = methodInstanceDotNetType.GetField("methodInstanceType", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isDefaultField = methodInstanceDotNetType.GetField("isDefault", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MethodInstanceBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MethodInstanceStruct methodInstanceStruct = mds as MethodInstanceStruct;
		base.MaterializeInto(s, methodInstanceStruct);
		if (methodInstanceStruct.MethodId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "MethodId", ExceptionHelper.Instance);
		}
		methodField.SetValue(s, Method.GetById(methodInstanceStruct.MethodId, s.MetadataCatalog.MaterializerFactory));
		MethodInstance obj = s as MethodInstance;
		returnTypeDescriptorIdField.SetValue(obj, methodInstanceStruct.ReturnTypeDescriptorId);
		methodInstanceTypeField.SetValue(s, methodInstanceStruct.MethodInstanceType);
		isDefaultField.SetValue(s, methodInstanceStruct.IsDefault);
		ULS.SendTraceTag(962998902u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized MethodInstance fields");
	}
}
