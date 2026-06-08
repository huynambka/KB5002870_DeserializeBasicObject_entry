using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class DataClassBuilder : MetadataObjectBuilder
{
	private static Type dataClassType = typeof(DataClass);

	private static FieldInfo lobSystemField = dataClassType.GetField("lobSystem", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo versionField = dataClassType.GetField("version", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo activeField = dataClassType.GetField("active", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo namespaceField = dataClassType.GetField("namespace", BindingFlags.Instance | BindingFlags.NonPublic);

	internal DataClassBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DataClassStruct dataClassStruct = mds as DataClassStruct;
		base.MaterializeInto(s, mds);
		if (dataClassStruct.LobSystemId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "LobSystemId", ExceptionHelper.Instance);
		}
		lobSystemField.SetValue(s, LobSystem.GetById(dataClassStruct.LobSystemId, s.MetadataCatalog.MaterializerFactory));
		versionField.SetValue(s, dataClassStruct.Version);
		activeField.SetValue(s, dataClassStruct.Active);
		namespaceField.SetValue(s, dataClassStruct.Namespace);
		ULS.SendTraceTag(962998886u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized DataClass fields");
	}
}
