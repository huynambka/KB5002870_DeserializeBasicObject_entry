using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class DesignCheckerVerificationContext : ConversionContext
{
	internal override bool DesignChecking => true;

	internal override bool UseSeparateAppDomain => false;

	internal DesignCheckerVerificationContext()
		: base(ConversionMode.Verification)
	{
	}

	internal override void OnAfterSolutionInformationParse(SolutionInformation information)
	{
		if (!information.IsWorkflowForm)
		{
			SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
			SPSite val = siteAndWebCache.EnsureRequestSite();
			if (!InstalledSolutions.IsSupportFeaturePresent(val))
			{
				ULS.SendTraceTag(1831953208u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "DesignChecker was called on a site where InfoPath Forms Services is disabled.");
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ErrorRequestSiteMissingVerifyWebService, val.Url);
			}
		}
		base.OnAfterSolutionInformationParse(information);
	}

	internal override void OnPostConversion(Solution solution)
	{
		base.OnPostConversion(solution);
		if (ConversionContext.ActivateInPTC(solution.Information))
		{
			ConversionContext.CheckForPTCConversion(solution, base.ConverterLog);
		}
	}
}
