using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal interface ICustomFieldDefinitionDataProvider
{
	bool IsMultiValue { get; }

	bool IsGraphicalIndicator { get; }

	bool ShowGraphicalIndicatorToolTip { get; }

	bool IsLeafOnly { get; }

	bool IsRequired { get; }

	ConversionType? ConvType { get; }

	Guid Uid { get; }

	int PropId { get; }

	Guid? SecondaryUid { get; }

	int? SecondaryPropId { get; }

	Guid? LookupTableUid { get; }

	string Formula { get; }

	CustomField.SummaryRollup SummaryRollup { get; }

	bool IsEnterprise { get; }

	bool IsAggregate { get; }

	string Name { get; }

	object DefaultValue { get; }

	bool HasDefaultValue { get; }

	CustomFieldEntityType EntityType { get; }
}
