using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal sealed class SPMruDocsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (string.IsNullOrEmpty(MruDocsSettings.Instance.MruDocsDataProviderAssemblyName))
			{
				ULS.SendTraceTag(2434689u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "Data provider assembly name not set for Mru Docs Webpart");
				throw new SPFeatureDependencyNotActivatedException(string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,MruDocsDataProviderNotSet;", "core", (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { "MruDocsDataProviderAssemblyName" }));
			}
			if (string.IsNullOrEmpty(MruDocsSettings.Instance.MruDocsDataProviderTypeName))
			{
				ULS.SendTraceTag(2434690u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "Data provider assembly name not set for Mru Docs Webpart");
				throw new SPFeatureDependencyNotActivatedException(string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,MruDocsDataProviderNotSet;", "core", (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { "MruDocsDataProviderTypeName" }));
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
