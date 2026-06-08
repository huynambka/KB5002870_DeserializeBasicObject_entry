using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal interface IProjectFieldProvider
{
	WorkflowStageSummaryData CurrentStageData { get; }

	ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable ProjectCustomFields { get; }

	ProjectCenterDataSet.ProjectSummariesRow ProjectSummaryRow { get; }

	bool IsEditable { get; }

	bool IsVisibilityMode { get; }

	string EptName { get; }

	TextConverter Converter { get; }

	string Currency { get; }

	ViewField ViewRowForCustomField(Guid customFieldUid);

	CustomFieldDataSet.CustomFieldsRow DefinitionRowForCustomField(Guid customFieldUid);

	WorkflowDataSet.WorkflowStageCustomFieldsRow WorkflowRowForCustomField(Guid customFieldUid);

	Security.FieldAccessID FieldPermissions(Guid customFieldUid);

	string LookupProjectOwnerName();

	LookupTableDataSet DataSetForLookupTable(Guid lookupTableUniqueId);

	string LookupDisplayListSeparator();
}
