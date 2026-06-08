using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public abstract class PolicyConfigBase
{
	private class ChangeTrackingField
	{
		private object data;

		public bool IsModified { get; private set; }

		public object Data
		{
			get
			{
				return data;
			}
			set
			{
				data = value;
				IsModified = true;
			}
		}

		public void ResetChangeTracking()
		{
			IsModified = false;
		}

		public ChangeTrackingField Clone()
		{
			return (ChangeTrackingField)MemberwiseClone();
		}
	}

	private HybridDictionary changeTrackingFields = new HybridDictionary();

	public virtual Guid Identity
	{
		get
		{
			object obj = this[PolicyConfigBaseSchema.Identity];
			if (obj != null)
			{
				return (Guid)obj;
			}
			return Guid.Empty;
		}
		set
		{
			this[PolicyConfigBaseSchema.Identity] = value;
		}
	}

	public virtual string Name
	{
		get
		{
			return (string)this[PolicyConfigBaseSchema.Name];
		}
		set
		{
			this[PolicyConfigBaseSchema.Name] = value;
		}
	}

	public virtual Workload Workload
	{
		get
		{
			object obj = this[PolicyConfigBaseSchema.Workload];
			if (obj != null)
			{
				return (Workload)obj;
			}
			return Workload.None;
		}
		set
		{
			this[PolicyConfigBaseSchema.Workload] = value;
		}
	}

	public virtual DateTime? WhenCreatedUTC
	{
		get
		{
			return (DateTime?)this[PolicyConfigBaseSchema.WhenCreatedUTC];
		}
		set
		{
			this[PolicyConfigBaseSchema.WhenCreatedUTC] = value;
		}
	}

	public virtual DateTime? WhenChangedUTC
	{
		get
		{
			return (DateTime?)this[PolicyConfigBaseSchema.WhenChangedUTC];
		}
		set
		{
			this[PolicyConfigBaseSchema.WhenChangedUTC] = value;
		}
	}

	public ChangeType ObjectState
	{
		get
		{
			object obj = this[PolicyConfigBaseSchema.ObjectState];
			if (obj != null)
			{
				return (ChangeType)obj;
			}
			return ChangeType.Add;
		}
		private set
		{
			this[PolicyConfigBaseSchema.ObjectState] = value;
		}
	}

	public PolicyVersion Version
	{
		get
		{
			return (PolicyVersion)this[PolicyConfigBaseSchema.Version];
		}
		set
		{
			this[PolicyConfigBaseSchema.Version] = value;
		}
	}

	public abstract ConfigurationObjectType ObjectType { get; }

	internal object RawObject { get; set; }

	protected object this[string key]
	{
		get
		{
			return ((ChangeTrackingField)changeTrackingFields[key])?.Data;
		}
		set
		{
			ChangeTrackingField changeTrackingField = (ChangeTrackingField)changeTrackingFields[key];
			if (changeTrackingField == null)
			{
				changeTrackingField = new ChangeTrackingField();
				changeTrackingFields[key] = changeTrackingField;
			}
			changeTrackingField.Data = value;
			if (!PolicyConfigBaseSchema.ObjectState.Equals(key) && ObjectState == ChangeType.None)
			{
				ObjectState = ChangeType.Update;
			}
		}
	}

	public virtual void ResetChangeTracking()
	{
		ObjectState = ChangeType.None;
		foreach (object value in changeTrackingFields.Values)
		{
			((ChangeTrackingField)value).ResetChangeTracking();
		}
	}

	public virtual void MarkAsDeleted()
	{
		ObjectState = ChangeType.Delete;
	}

	public virtual void MarkAsUpdated()
	{
		ObjectState = ChangeType.Update;
	}

	public bool IsModified(string key)
	{
		ArgumentValidator.ThrowIfNull("key", key);
		return ((ChangeTrackingField)changeTrackingFields[key])?.IsModified ?? false;
	}

	public virtual void Validate()
	{
		if (string.IsNullOrEmpty(Name))
		{
			throw new ArgumentException("Name can't be null or empty");
		}
	}

	public void SetMode(Mode mode)
	{
		if (this is PolicyDefinitionConfig)
		{
			((PolicyDefinitionConfig)this).Mode = mode;
			return;
		}
		if (this is PolicyRuleConfig)
		{
			((PolicyRuleConfig)this).Mode = mode;
			return;
		}
		if (this is PolicyBindingConfig)
		{
			((PolicyBindingConfig)this).Mode = mode;
			return;
		}
		throw new NotSupportedException("the object type is not supported: " + GetType().Name);
	}

	public Mode GetMode()
	{
		if (this is PolicyDefinitionConfig)
		{
			return ((PolicyDefinitionConfig)this).Mode;
		}
		if (this is PolicyRuleConfig)
		{
			return ((PolicyRuleConfig)this).Mode;
		}
		if (this is PolicyBindingConfig)
		{
			return ((PolicyBindingConfig)this).Mode;
		}
		throw new NotSupportedException("the object type is not supported: " + GetType().Name);
	}

	internal PolicyConfigBase Clone()
	{
		PolicyConfigBase policyConfigBase = (PolicyConfigBase)MemberwiseClone();
		policyConfigBase.changeTrackingFields = new HybridDictionary();
		foreach (DictionaryEntry changeTrackingField in changeTrackingFields)
		{
			policyConfigBase.changeTrackingFields[changeTrackingField.Key] = ((ChangeTrackingField)changeTrackingFields[changeTrackingField.Key]).Clone();
		}
		return policyConfigBase;
	}
}
