using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema", IncludeInSchema = false)]
public enum ItemsChoiceType1
{
	Aggregations,
	CalendarSettings,
	CalendarViewStyles,
	Formats,
	GroupByFooter,
	GroupByHeader,
	InlineEdit,
	JS,
	JSLink,
	Joins,
	List,
	ListFormBody,
	MetaData,
	Method,
	Mobile,
	MobileItemLimit,
	OpenApplicationExtension,
	PagedClientCallbackRowset,
	PagedRecurrenceRowset,
	PagedRowset,
	ParameterBindings,
	ProjectedFields,
	Query,
	RowLimit,
	RowLimitExceeded,
	Script,
	Toolbar,
	View,
	ViewBidiHeader,
	ViewBody,
	ViewData,
	ViewEmpty,
	ViewFields,
	ViewFooter,
	ViewHeader,
	ViewStyle,
	WebParts,
	Xsl,
	XslLink
}
