using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003811 RID: 14353
	internal class ActionParameterBuilder : MetadataObjectBuilder
	{
		// Token: 0x0602122B RID: 135723 RVA: 0x00B7F871 File Offset: 0x00B7DA71
		internal ActionParameterBuilder()
		{
		}

		// Token: 0x0602122C RID: 135724 RVA: 0x00B7F87C File Offset: 0x00B7DA7C
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			ActionParameterStruct actionParameterStruct = mds as ActionParameterStruct;
			base.MaterializeInto(s, mds);
			if (actionParameterStruct.ActionId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "actionId", ExceptionHelper.Instance);
			}
			ActionParameterBuilder.actionField.SetValue(s, Action.GetById(actionParameterStruct.ActionId, s.MetadataCatalog.MaterializerFactory));
			if (actionParameterStruct.Index < 0)
			{
				throw new InvalidMetadataObjectException(s, "index", ExceptionHelper.Instance);
			}
			ActionParameterBuilder.indexField.SetValue(s, actionParameterStruct.Index);
			ULS.SendTraceTag(962998881U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized ActionParameter fields");
		}

		// Token: 0x0401AE3F RID: 110143
		private static Type actionParameterType = typeof(ActionParameter);

		// Token: 0x0401AE40 RID: 110144
		private static FieldInfo indexField = ActionParameterBuilder.actionParameterType.GetField("index", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE41 RID: 110145
		private static FieldInfo actionField = ActionParameterBuilder.actionParameterType.GetField("action", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
