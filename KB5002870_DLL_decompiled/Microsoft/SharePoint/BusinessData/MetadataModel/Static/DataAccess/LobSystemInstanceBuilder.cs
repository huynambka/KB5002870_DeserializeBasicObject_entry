using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class LobSystemInstanceBuilder : MetadataObjectBuilder
{
	private static Type lobSystemInstanceType = typeof(LobSystemInstance);

	private static FieldInfo lobSystemField = lobSystemInstanceType.GetField("lobSystem", BindingFlags.Instance | BindingFlags.NonPublic);

	internal LobSystemInstanceBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		LobSystemInstanceStruct lobSystemInstanceStruct = mds as LobSystemInstanceStruct;
		base.MaterializeInto(s, mds);
		if (lobSystemInstanceStruct.LobSystemId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "LobSystemId", ExceptionHelper.Instance);
		}
		lobSystemField.SetValue(s, LobSystem.GetById(lobSystemInstanceStruct.LobSystemId, s.MetadataCatalog.MaterializerFactory));
		ULS.SendTraceTag(962998897u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized LobSystemInstance fields");
	}
}
