using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003832 RID: 14386
	internal class LobSystemInstanceBuilder : MetadataObjectBuilder
	{
		// Token: 0x060212C6 RID: 135878 RVA: 0x00B82076 File Offset: 0x00B80276
		internal LobSystemInstanceBuilder()
		{
		}

		// Token: 0x060212C7 RID: 135879 RVA: 0x00B82080 File Offset: 0x00B80280
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			LobSystemInstanceStruct lobSystemInstanceStruct = mds as LobSystemInstanceStruct;
			base.MaterializeInto(s, mds);
			if (lobSystemInstanceStruct.LobSystemId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "LobSystemId", ExceptionHelper.Instance);
			}
			LobSystemInstanceBuilder.lobSystemField.SetValue(s, LobSystem.GetById(lobSystemInstanceStruct.LobSystemId, s.MetadataCatalog.MaterializerFactory));
			ULS.SendTraceTag(962998897U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized LobSystemInstance fields");
		}

		// Token: 0x0401AE64 RID: 110180
		private static Type lobSystemInstanceType = typeof(LobSystemInstance);

		// Token: 0x0401AE65 RID: 110181
		private static FieldInfo lobSystemField = LobSystemInstanceBuilder.lobSystemInstanceType.GetField("lobSystem", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
