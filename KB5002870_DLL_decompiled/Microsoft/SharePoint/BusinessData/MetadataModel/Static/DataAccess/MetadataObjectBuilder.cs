using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class MetadataObjectBuilder
{
	internal static int dbgMaterializationSleepTime;

	private static Type metadataObjectType = typeof(MetadataObject);

	private static FieldInfo idField = metadataObjectType.GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo nameField = metadataObjectType.GetField("name", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo isCachedField = metadataObjectType.GetField("isCached", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MetadataObjectBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal virtual void MaterializeInto(MetadataObject mo, MetadataObjectStruct mos)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (mos.Id < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)mo, "Id", ExceptionHelper.Instance);
		}
		idField.SetValue(mo, mos.Id);
		nameField.SetValue(mo, mos.Name);
		isCachedField.SetValue(mo, mos.IsCached);
		ULS.SendTraceTag(962998900u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized MetadataObject fields");
	}
}
