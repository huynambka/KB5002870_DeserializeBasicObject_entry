using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class Property : Argument
{
	public static class PropertyNames
	{
		public const string Extension = "Item.Extension";

		public const string DisplayName = "Item.DisplayName";

		public const string WhenCreated = "Item.WhenCreated";

		public const string WhenModified = "Item.WhenModified";

		public const string Creator = "Item.Creator";

		public const string LastModifier = "Item.LastModifier";

		public const string ExpiryTime = "Item.ExpiryTime";

		public const string CreationAgeInDays = "Item.CreationAgeInDays";

		public const string CreationAgeInMonths = "Item.CreationAgeInMonths";

		public const string CreationAgeInYears = "Item.CreationAgeInYears";

		public const string ModificationAgeInDays = "Item.ModificationAgeInDays";

		public const string ModificationAgeInMonths = "Item.ModificationAgeInMonths";

		public const string ModificationAgeInYears = "Item.ModificationAgeInYears";

		public const string TaggedAgeInDays = "Item.TaggedAgeInDays";

		public const string TaggedAgeInMonths = "Item.TaggedAgeInMonths";

		public const string TaggedAgeInYears = "Item.TaggedAgeInYears";

		public const string EventAgeInDays = "Item.EventAgeInDays";

		public const string EventAgeInMonths = "Item.EventAgeInMonths";

		public const string EventAgeInYears = "Item.EventAgeInYears";

		public const string ComplianceTag = "Item.ComplianceTag";

		public const string ClassificationDiscovered = "Item.ClassificationDiscovered";

		public const string Labels = "Item.Labels";

		public const string AccessScope = "Item.AccessScope";

		public const string Metadata = "Item.Metadata";

		public const string SharedBy = "Item.SharedBy";

		public const string SharedTimeUtc = "Item.SharedTimeUtc";

		public const string ProcessingLimitExceeded = "Item.ProcessingLimitExceeded";

		public const string ContentTypeIsNotSupported = "Item.ContentTypeIsNotSupported";

		public const string RetentionProperty = "Item.Retention";
	}

	public string Name { get; set; }

	public string SupplementalInfo { get; set; }

	public Property(string propertyName, Type type)
		: base(type)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new CompliancePolicyValidationException("Property name must not be empty");
		}
		Name = propertyName;
	}

	public static Property CreateProperty(string propertyName, string typeName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new CompliancePolicyValidationException("Property name must not be empty");
		}
		switch (propertyName)
		{
		case "Item.SharedBy":
			return new Property(propertyName, typeof(IEnumerable<string>));
		case "Item.SharedTimeUtc":
			return new Property(propertyName, typeof(DateTime));
		case "Item.ClassificationDiscovered":
			return new Property(propertyName, typeof(IDictionary<Guid, ClassificationResult>));
		case "Item.ProcessingLimitExceeded":
		case "Item.ContentTypeIsNotSupported":
			return new Property(propertyName, typeof(bool));
		default:
			if (string.IsNullOrWhiteSpace(typeName))
			{
				return new Property(propertyName, typeof(string));
			}
			try
			{
				return new Property(propertyName, Type.GetType(typeName));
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

	public override object GetValue(PolicyEvaluationContext context)
	{
		object obj = OnGetValue(context);
		if (obj != null)
		{
			Type type = obj.GetType();
			if (type != base.Type && !base.Type.IsAssignableFrom(type))
			{
				if (context.Tracer != null)
				{
					context.Tracer.TraceError("Property value is of the wrong type: {0}", type);
				}
				return null;
			}
		}
		return obj;
	}

	public static Property CreateProperty(ConditionData conditionData, CreationContext creationContext)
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
		if (creationContext != null)
		{
			property = creationContext.CreateProperty(value, value2);
		}
		if (property == null)
		{
			property = CreateProperty(value, value2);
		}
		property.SupplementalInfo = value3;
		return property;
	}

	protected virtual object OnGetValue(PolicyEvaluationContext context)
	{
		return Name switch
		{
			"Item.CreationAgeInDays" => (int)(DateTime.UtcNow - context.SourceItem.WhenCreatedUtc).TotalDays, 
			"Item.Extension" => context.SourceItem.Extension, 
			"Item.DisplayName" => context.SourceItem.DisplayName, 
			"Item.WhenCreated" => context.SourceItem.WhenCreatedUtc, 
			"Item.WhenModified" => context.SourceItem.WhenLastModifiedUtc, 
			"Item.Creator" => context.SourceItem.Creator, 
			"Item.LastModifier" => context.SourceItem.LastModifier, 
			"Item.ExpiryTime" => context.SourceItem.ExpiryTime, 
			"Item.ClassificationDiscovered" => context.SourceItem.ClassificationDiscovered, 
			"Item.AccessScope" => context.SourceItem.AccessScope, 
			"Item.Metadata" => context.SourceItem.Metadata, 
			"Item.SharedBy" => context.SourceItem.SharedBy, 
			"Item.SharedTimeUtc" => context.SourceItem.SharedTimeUtc, 
			"Item.ProcessingLimitExceeded" => context.SourceItem.ProcessingLimitExceeded, 
			"Item.ContentTypeIsNotSupported" => context.SourceItem.ContentTypeIsNotSupported, 
			_ => null, 
		};
	}
}
