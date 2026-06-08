using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostCustomFieldChangedEventArgs : PostEventArgs
{
	private Guid m_customFieldTypeGuid;

	private ReportingCustomFieldMetadataDataSet m_customFieldMetadataDataSet;

	public Guid CustomFieldTypeGuid => m_customFieldTypeGuid;

	public ReportingCustomFieldMetadataDataSet CustomFieldMetadataDataSet => m_customFieldMetadataDataSet;

	protected ReportingPostCustomFieldChangedEventArgs()
	{
	}

	public ReportingPostCustomFieldChangedEventArgs(Guid customFieldTypeGuid, ReportingCustomFieldMetadataDataSet customFieldMetadataDataSet)
	{
		m_customFieldTypeGuid = customFieldTypeGuid;
		m_customFieldMetadataDataSet = customFieldMetadataDataSet;
	}

	public override string ToString()
	{
		ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = m_customFieldMetadataDataSet.CustomFieldMetadata[0];
		return string.Format(CultureInfo.InvariantCulture, "Custom Field UID: '{0}' Metadata: CustomFieldTypeUID = {1} SecondaryCustomFieldTypeUID = {2} ParentEntityTypeGuid = {3} CustomFieldName = {4} CustomFieldType = {5} LookupTableUID = {6} IsMultiValueEnabled = {7} HasWeights = {8} AssignmentRollDown = {9}", m_customFieldTypeGuid, customFieldMetadataRow.CustomFieldTypeUID, customFieldMetadataRow.IsSecondaryCustomFieldTypeUIDNull() ? "null" : customFieldMetadataRow.SecondaryCustomFieldTypeUID.ToString(null, CultureInfo.InvariantCulture), customFieldMetadataRow.ParentEntityTypeGuid, customFieldMetadataRow.CustomFieldName, customFieldMetadataRow.CustomFieldType, customFieldMetadataRow.LookupTableUID, customFieldMetadataRow.IsMultiValueEnabled, customFieldMetadataRow.HasWeights, customFieldMetadataRow.AssignmentRollDown);
	}
}
