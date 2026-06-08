using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003814 RID: 14356
	internal class MethodInstanceBuilder : MetadataObjectBuilder
	{
		// Token: 0x06021237 RID: 135735 RVA: 0x00B7FB6D File Offset: 0x00B7DD6D
		internal MethodInstanceBuilder()
		{
		}

		// Token: 0x06021238 RID: 135736 RVA: 0x00B7FB78 File Offset: 0x00B7DD78
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			MethodInstanceStruct methodInstanceStruct = mds as MethodInstanceStruct;
			base.MaterializeInto(s, methodInstanceStruct);
			if (methodInstanceStruct.MethodId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "MethodId", ExceptionHelper.Instance);
			}
			MethodInstanceBuilder.methodField.SetValue(s, Method.GetById(methodInstanceStruct.MethodId, s.MetadataCatalog.MaterializerFactory));
			MethodInstance methodInstance = s as MethodInstance;
			MethodInstanceBuilder.returnTypeDescriptorIdField.SetValue(methodInstance, methodInstanceStruct.ReturnTypeDescriptorId);
			MethodInstanceBuilder.methodInstanceTypeField.SetValue(s, methodInstanceStruct.MethodInstanceType);
			MethodInstanceBuilder.isDefaultField.SetValue(s, methodInstanceStruct.IsDefault);
			ULS.SendTraceTag(962998902U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized MethodInstance fields");
		}

		// Token: 0x0401AE42 RID: 110146
		private static Type methodInstanceDotNetType = typeof(MethodInstance);

		// Token: 0x0401AE43 RID: 110147
		private static FieldInfo methodField = MethodInstanceBuilder.methodInstanceDotNetType.GetField("method", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE44 RID: 110148
		private static FieldInfo returnTypeDescriptorIdField = MethodInstanceBuilder.methodInstanceDotNetType.GetField("returnTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE45 RID: 110149
		private static FieldInfo methodInstanceTypeField = MethodInstanceBuilder.methodInstanceDotNetType.GetField("methodInstanceType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE46 RID: 110150
		private static FieldInfo isDefaultField = MethodInstanceBuilder.methodInstanceDotNetType.GetField("isDefault", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
