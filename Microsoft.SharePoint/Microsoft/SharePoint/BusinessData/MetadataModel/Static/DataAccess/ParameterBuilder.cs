using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200383A RID: 14394
	internal class ParameterBuilder : MetadataObjectBuilder
	{
		// Token: 0x06021306 RID: 135942 RVA: 0x00B835D1 File Offset: 0x00B817D1
		internal ParameterBuilder()
		{
		}

		// Token: 0x06021307 RID: 135943 RVA: 0x00B835DC File Offset: 0x00B817DC
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			ParameterStruct parameterStruct = mds as ParameterStruct;
			base.MaterializeInto(s, parameterStruct);
			if (parameterStruct.MethodId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "MethodId", ExceptionHelper.Instance);
			}
			ParameterBuilder.methodField.SetValue(s, Method.GetById(parameterStruct.MethodId, s.MetadataCatalog.MaterializerFactory));
			if (parameterStruct.OrdinalNumber >= 0)
			{
				ParameterBuilder.ordinalNumberField.SetValue(s, parameterStruct.OrdinalNumber);
				ParameterBuilder.directionField.SetValue(s, parameterStruct.Direction);
				Parameter parameter = s as Parameter;
				ITypeReflector typeReflector = DataClassRuntime.Instance.GetSystemUtility(parameter.GetMethod().GetDataClass().GetLobSystem()).DefaultTypeReflector;
				if (typeReflector == null)
				{
					typeReflector = DotNetTypeReflector.Instance;
				}
				ParameterBuilder.typeReflectorField.SetValue(s, typeReflector);
				ULS.SendTraceTag(962998905U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Parameter fields");
				return;
			}
			throw new InvalidMetadataObjectException(s, "OrdinalNumber", ExceptionHelper.Instance);
		}

		// Token: 0x0401AE80 RID: 110208
		private static Type parameterType = typeof(Parameter);

		// Token: 0x0401AE81 RID: 110209
		private static FieldInfo methodField = ParameterBuilder.parameterType.GetField("method", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE82 RID: 110210
		private static FieldInfo ordinalNumberField = ParameterBuilder.parameterType.GetField("ordinalNumber", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE83 RID: 110211
		private static FieldInfo directionField = ParameterBuilder.parameterType.GetField("direction", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE84 RID: 110212
		private static FieldInfo typeReflectorField = ParameterBuilder.parameterType.GetField("typeReflector", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
