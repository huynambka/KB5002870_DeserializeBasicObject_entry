using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class LanguagePackReportsUploader : PWABIReportContentUploader
{
	private CultureInfo[] cultures;

	public LanguagePackReportsUploader(SPWeb pwaWeb, CultureInfo[] langPackCultures)
		: base(pwaWeb, new ProjectServerReportCenter.ContentTarget[1] { ProjectServerReportCenter.ContentTarget.ForOData })
	{
		cultures = langPackCultures;
	}

	protected override IEnumerable<CultureInfo> GetCulturesForProvisioning()
	{
		List<CultureInfo> list = new List<CultureInfo>();
		string sourceRootFolderName = SharePointHelperUtility.GetSourceRootFolderName();
		CultureInfo[] array = cultures;
		foreach (CultureInfo cultureInfo in array)
		{
			if (SharePointHelperUtility.CheckIfReportCenterContentExistsForLanguage(sourceRootFolderName, cultureInfo.LCID))
			{
				list.Add(cultureInfo);
			}
		}
		return list;
	}
}
