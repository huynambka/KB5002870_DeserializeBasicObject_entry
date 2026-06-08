using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public abstract class PolicyConfigurationBase
{
	private static IDictionary<string, string> basePropertyNameMapping = new Dictionary<string, string>
	{
		{
			"Workload",
			PolicyConfigBaseSchema.Workload
		},
		{
			"Name",
			PolicyConfigBaseSchema.Name
		},
		{
			"Version",
			PolicyConfigBaseSchema.Version
		}
	};

	[DataMember]
	public ConfigurationObjectType ObjectType { get; set; }

	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public Guid ObjectId { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public ChangeType ChangeType { get; set; }

	[DataMember]
	public Workload Workload { get; set; }

	[DataMember]
	public DateTime? WhenCreatedUTC { get; set; }

	[DataMember]
	public DateTime? WhenChangedUTC { get; set; }

	[DataMember]
	public PolicyVersion Version { get; set; }

	protected static IDictionary<string, string> BasePropertyNameMapping => basePropertyNameMapping;

	protected virtual IDictionary<string, string> PropertyNameMapping => basePropertyNameMapping;

	public PolicyConfigurationBase(ConfigurationObjectType objectType)
	{
		ObjectType = objectType;
	}

	public PolicyConfigurationBase(ConfigurationObjectType objectType, Guid tenantId, Guid objectId)
		: this(objectType)
	{
		TenantId = tenantId;
		ObjectId = objectId;
	}

	public virtual void MergeInto(PolicyConfigBase originalObject, bool isObjectSync, PolicyConfigProvider policyConfigProvider, BindingResolutionProvider bindingResolutionProvider)
	{
		ArgumentValidator.ThrowIfNull("originalObject", originalObject);
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public;
		PropertyInfo[] properties = GetType().GetProperties(bindingAttr);
		foreach (PropertyInfo propertyInfo in properties)
		{
			string name = propertyInfo.Name;
			if (!PropertyNameMapping.ContainsKey(name))
			{
				continue;
			}
			string name2 = PropertyNameMapping[name];
			MethodInfo setMethod = originalObject.GetType().GetProperty(name2, bindingAttr).GetSetMethod();
			if (propertyInfo.PropertyType.Name == typeof(IncrementalAttribute<>).Name)
			{
				if (Utility.GetIncrementalProperty(this, name, out var result))
				{
					setMethod.Invoke(originalObject, new object[1] { result });
				}
			}
			else
			{
				object value = propertyInfo.GetValue(this);
				setMethod.Invoke(originalObject, new object[1] { value });
			}
		}
	}
}
