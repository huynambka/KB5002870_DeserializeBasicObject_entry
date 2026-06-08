using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal class AuditRecordParametersProperty : Property
{
	public const string ParametersPrefix = "Auditing.Parameters.";

	public const string ParametersPropertyName = "Parameters";

	public const string EOPCmdletParametersPropertyName = "NonPIIParameters";

	private static readonly Assembly DIPolicyAgentAssembly = Assembly.Load("Microsoft.Exchange.Hygiene.DataInsights.DIPolicyAgent");

	private static readonly Assembly OfficeAuditAssembly = Assembly.Load("Microsoft.Office.Audit");

	private string PropertyName
	{
		get
		{
			if (base.Name.StartsWith("Auditing.Parameters."))
			{
				return base.Name.Remove(0, "Auditing.Parameters.".Length);
			}
			return base.Name;
		}
	}

	public AuditRecordParametersProperty(string propertyName, Type type)
		: base(propertyName, type)
	{
	}

	public static AuditRecordParametersProperty CreateAuditRecordParametersProperty(string propertyName, string typeName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new CompliancePolicyValidationException("Property name must not be empty");
		}
		switch (propertyName)
		{
		case "Item.SharedBy":
			return new AuditRecordParametersProperty(propertyName, typeof(IEnumerable<string>));
		case "Item.ClassificationDiscovered":
			return new AuditRecordParametersProperty(propertyName, typeof(IDictionary<Guid, ClassificationResult>));
		case "Item.ProcessingLimitExceeded":
		case "Item.ContentTypeIsNotSupported":
			return new AuditRecordParametersProperty(propertyName, typeof(bool));
		default:
			if (string.IsNullOrWhiteSpace(typeName))
			{
				return new AuditRecordParametersProperty(propertyName, typeof(string));
			}
			try
			{
				return new AuditRecordParametersProperty(propertyName, Type.GetType(typeName));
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
		Type enumType = OfficeAuditAssembly.GetType("Microsoft.Office.Audit.Schema.AuditLogRecordType", throwOnError: false);
		Type type3 = OfficeAuditAssembly.GetType("Microsoft.Office.Audit.Schema.SecurityComplianceCenter.SecurityComplianceCenterEOPCmdletAuditRecord", throwOnError: false);
		Type type4 = OfficeAuditAssembly.GetType("Microsoft.Office.Audit.Schema.ExchangeAdmin.ExchangeAdminAuditRecord", throwOnError: false);
		Type type5 = OfficeAuditAssembly.GetType("Microsoft.Office.Audit.Schema.NameValuePair", throwOnError: false);
		object value = type.GetProperty("Record").GetValue(context.SourceItem);
		object value2 = type.GetProperty("RecordType").GetValue(context.SourceItem);
		object value3 = type2.GetProperty("Instance").GetValue(Activator.CreateInstance(type2));
		_ = (Type)type2.GetMethod("GetAuditRecordType").Invoke(value3, new object[1] { value2 });
		if (value2.Equals(Enum.Parse(enumType, "SecurityComplianceCenterEOPCmdlet")))
		{
			string text = type3.GetProperty("NonPIIParameters").GetValue(value).ToString();
			string[] array = text.Split(' ');
			foreach (string text2 in array)
			{
				if (text2.ToLower() == PropertyName.ToLower())
				{
					return PropertyName;
				}
			}
			return null;
		}
		if (value2.Equals(Enum.Parse(enumType, "ExchangeAdmin")))
		{
			IEnumerable enumerable = type4.GetProperty("Parameters").GetValue(value) as IEnumerable;
			foreach (object item in enumerable)
			{
				string text3 = type5.GetProperty("Name").GetValue(item).ToString();
				if (text3.ToLower() == PropertyName.ToLower())
				{
					return type5.GetProperty("Value").GetValue(item).ToString();
				}
			}
			return null;
		}
		return null;
	}
}
