using System;
using System.Reflection;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class AssociationBuilder : MethodInstanceBuilder
{
	private static Type associationType = typeof(Association);

	private static FieldInfo associationGroupField = associationType.GetField("associationGroup", BindingFlags.Instance | BindingFlags.NonPublic);

	internal AssociationBuilder()
	{
	}

	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		base.MaterializeInto(s, mds);
		AssociationStruct associationStruct = mds as AssociationStruct;
		if (associationStruct.AssociationGroupId != 0)
		{
			associationGroupField.SetValue(s, AssociationGroup.GetById(associationStruct.AssociationGroupId, s.MetadataCatalog.MaterializerFactory));
		}
		ULS.SendTraceTag(1647866227u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Association fields");
	}
}
