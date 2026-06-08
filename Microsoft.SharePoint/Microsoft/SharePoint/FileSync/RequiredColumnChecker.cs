using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349A RID: 13466
	internal class RequiredColumnChecker : BaseFeatureChecker
	{
		// Token: 0x0601F675 RID: 128629 RVA: 0x00ACACB8 File Offset: 0x00AC8EB8
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			SPFieldCollection fields = list.Fields;
			if (fields != null)
			{
				foreach (object obj in fields)
				{
					SPField spfield = (SPField)obj;
					if ((spfield.Required || spfield.ValidationFormula != null) && spfield.InternalName != "FileLeafRef")
					{
						ULS.SendTraceTag(18409481U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Required column or validation formula present. InternalName [{0}] Required [{1}]", new object[] { spfield.InternalName, spfield.Required });
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x1700A1F5 RID: 41461
		// (get) Token: 0x0601F676 RID: 128630 RVA: 0x00ACAD78 File Offset: 0x00AC8F78
		public override SyncRestrictedFeatureCheckType Type
		{
			get
			{
				return SyncRestrictedFeatureCheckType.NonRealTime;
			}
		}

		// Token: 0x1700A1F6 RID: 41462
		// (get) Token: 0x0601F677 RID: 128631 RVA: 0x00ACAD7B File Offset: 0x00AC8F7B
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3019, "Sync on library with required column or field with validation formula is not supported.");
			}
		}
	}
}
