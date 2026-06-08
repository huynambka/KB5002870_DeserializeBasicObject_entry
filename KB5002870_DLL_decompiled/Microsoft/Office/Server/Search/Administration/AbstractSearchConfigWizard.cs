using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class AbstractSearchConfigWizard
{
	internal abstract Guid SearchAppGuid { get; }

	internal abstract SearchServiceApplication SearchApplication { get; set; }

	internal abstract string SearchAppName { get; }

	internal abstract void UpdateSearchService();

	internal abstract SearchServiceApplication ProvisionSearchServiceApplication();

	internal abstract void UpdateProperties();

	internal abstract AbstractSearchConfigWizard GetFarmSearchConfigWizard();

	internal abstract List<SearchConfigWizardFinishStageId> GetSearchConfigurationActionList();

	internal abstract void SetProvisionStartingTime(SearchConfigWizardFinishStageId stageId, DateTime provisionStartingTime);

	internal abstract DateTime GetProvisionStartingTime(SearchConfigWizardFinishStageId stageId);

	internal abstract void SetProvisionTime(SearchConfigWizardFinishStageId stageId, TimeSpan provisionTime);
}
