using System;
using System.Reflection;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003815 RID: 14357
	internal class AssociationBuilder : MethodInstanceBuilder
	{
		// Token: 0x0602123A RID: 135738 RVA: 0x00B7FCA4 File Offset: 0x00B7DEA4
		internal AssociationBuilder()
		{
		}

		// Token: 0x0602123B RID: 135739 RVA: 0x00B7FCAC File Offset: 0x00B7DEAC
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			base.MaterializeInto(s, mds);
			AssociationStruct associationStruct = mds as AssociationStruct;
			if (associationStruct.AssociationGroupId != 0U)
			{
				AssociationBuilder.associationGroupField.SetValue(s, AssociationGroup.GetById(associationStruct.AssociationGroupId, s.MetadataCatalog.MaterializerFactory));
			}
			ULS.SendTraceTag(1647866227U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Association fields");
		}

		// Token: 0x0401AE47 RID: 110151
		private static Type associationType = typeof(Association);

		// Token: 0x0401AE48 RID: 110152
		private static FieldInfo associationGroupField = AssociationBuilder.associationType.GetField("associationGroup", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
