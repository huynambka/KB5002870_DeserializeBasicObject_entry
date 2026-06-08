using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal class PropertyFactory
{
	internal static Property CreateProperty(ConditionData conditionData, CreationContext creationContext)
	{
		string value = string.Empty;
		if (!conditionData.Properties.TryGetValue("property", out value))
		{
			throw new CompliancePolicyValidationException("ConditionData must contain property name.");
		}
		if (value.Equals(string.Empty))
		{
			return null;
		}
		string value2 = string.Empty;
		conditionData.Properties.TryGetValue("type", out value2);
		string value3 = string.Empty;
		conditionData.Properties.TryGetValue("suppl", out value3);
		Property property = null;
		if (value.StartsWith("Auditing.", StringComparison.InvariantCultureIgnoreCase) || value.Equals("UserId", StringComparison.InvariantCultureIgnoreCase) || value.Equals("Operation", StringComparison.InvariantCultureIgnoreCase) || value.Equals("RecordType", StringComparison.InvariantCultureIgnoreCase))
		{
			property = ((!value.StartsWith("Auditing.Parameters.", StringComparison.InvariantCultureIgnoreCase)) ? ((Property)AuditRecordProperty.CreateAuditRecordProperty(value, value2)) : ((Property)AuditRecordParametersProperty.CreateAuditRecordParametersProperty(value, value2)));
		}
		if (property == null && creationContext != null)
		{
			property = creationContext.CreateProperty(value, value2);
		}
		if (property == null)
		{
			property = Property.CreateProperty(value, value2);
		}
		property.SupplementalInfo = value3;
		return property;
	}
}
