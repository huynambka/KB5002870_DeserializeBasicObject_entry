using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003837 RID: 14391
	internal class MethodBuilder : MetadataObjectBuilder
	{
		// Token: 0x060212F1 RID: 135921 RVA: 0x00B82D77 File Offset: 0x00B80F77
		internal MethodBuilder()
		{
		}

		// Token: 0x060212F2 RID: 135922 RVA: 0x00B82D80 File Offset: 0x00B80F80
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			MethodStruct methodStruct = mds as MethodStruct;
			base.MaterializeInto(s, mds);
			if (methodStruct.EntityId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "DataClassId", ExceptionHelper.Instance);
			}
			MethodBuilder.dataClassField.SetValue(s, DataClass.GetById(methodStruct.EntityId, s.MetadataCatalog.MaterializerFactory));
			MethodBuilder.isStaticField.SetValue(s, methodStruct.IsStatic);
			MethodBuilder.lobNameField.SetValue(s, methodStruct.LobName);
			ULS.SendTraceTag(962998901U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Method fields");
		}

		// Token: 0x0401AE7C RID: 110204
		private static Type methodType = typeof(Method);

		// Token: 0x0401AE7D RID: 110205
		private static FieldInfo dataClassField = MethodBuilder.methodType.GetField("dataClass", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE7E RID: 110206
		private static FieldInfo isStaticField = MethodBuilder.methodType.GetField("isStatic", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE7F RID: 110207
		private static FieldInfo lobNameField = MethodBuilder.methodType.GetField("lobName", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
