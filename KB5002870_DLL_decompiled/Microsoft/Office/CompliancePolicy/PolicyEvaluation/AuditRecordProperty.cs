using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class AuditRecordProperty : Property
{
	public const string PropertyPrefix = "Auditing.";

	public const string OperationPropertyName = "Operation";

	public const string UserIdPropertyName = "UserId";

	public const string RecordTypePropertyName = "RecordType";

	private static readonly Assembly DIPolicyAgentAssembly = Assembly.Load("Microsoft.Exchange.Hygiene.DataInsights.DIPolicyAgent");

	private static readonly Assembly OfficeAuditAssembly = Assembly.Load("Microsoft.Office.Audit");

	private string PropertyName
	{
		get
		{
			if (base.Name.StartsWith("Auditing."))
			{
				return base.Name.Remove(0, "Auditing.".Length);
			}
			return base.Name;
		}
	}

	public AuditRecordProperty(string propertyName, Type type)
		: base(propertyName, type)
	{
	}

	public static AuditRecordProperty CreateAuditRecordProperty(string propertyName, string typeName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new CompliancePolicyValidationException("Property name must not be empty");
		}
		switch (propertyName)
		{
		case "Item.SharedBy":
			return new AuditRecordProperty(propertyName, typeof(IEnumerable<string>));
		case "Item.ClassificationDiscovered":
			return new AuditRecordProperty(propertyName, typeof(IDictionary<Guid, ClassificationResult>));
		case "Item.ProcessingLimitExceeded":
		case "Item.ContentTypeIsNotSupported":
			return new AuditRecordProperty(propertyName, typeof(bool));
		default:
			if (string.IsNullOrWhiteSpace(typeName))
			{
				return new AuditRecordProperty(propertyName, typeof(string));
			}
			try
			{
				return new AuditRecordProperty(propertyName, Type.GetType(typeName));
			}
			catch (TargetInvocationException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (TypeLoadException)
			{
			}
			catch (FileLoadException)
			{
			}
			catch (BadImageFormatException)
			{
			}
			return null;
		}
	}

	protected override object OnGetValue(PolicyEvaluationContext context)
	{
		Type type = DIPolicyAgentAssembly.GetType("Microsoft.Exchange.Hygiene.DataInsights.DIPolicyAgent.DISingleEventAlertComplianceItem", throwOnError: false);
		Type type2 = OfficeAuditAssembly.GetType("Microsoft.Office.Audit.Schema.DefaultRecordTypeResolver", throwOnError: false);
		object value = type.GetProperty("Record").GetValue(context.SourceItem);
		object value2 = type.GetProperty("RecordType").GetValue(context.SourceItem);
		object value3 = type2.GetProperty("Instance").GetValue(Activator.CreateInstance(type2));
		Type type3 = (Type)type2.GetMethod("GetAuditRecordType").Invoke(value3, new object[1] { value2 });
		PropertyInfo property = type3.GetProperty(PropertyName);
		if (property == null)
		{
			return null;
		}
		return property.GetValue(value).ToString().ToLower();
	}
}
