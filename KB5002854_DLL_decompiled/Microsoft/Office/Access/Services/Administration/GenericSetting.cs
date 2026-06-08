using System.ComponentModel;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

[DefaultProperty("Value")]
internal abstract class GenericSetting<T> : ValueSetting
{
	private T m_value;

	public virtual T Value
	{
		get
		{
			return m_value;
		}
		protected set
		{
			m_value = value;
		}
	}

	internal override object ValueAsObject => Value;

	internal GenericSetting()
	{
	}

	internal GenericSetting(AccessServicesWebServiceApplication applicationObject)
		: base(applicationObject)
	{
	}

	public override string ToString()
	{
		return Value.ToString();
	}

	public override bool Equals(object obj)
	{
		GenericSetting<T> comparand = obj as GenericSetting<T>;
		if (object.ReferenceEquals(obj, null))
		{
			return false;
		}
		return Equals(comparand);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	internal virtual bool Equals(GenericSetting<T> comparand)
	{
		if (object.ReferenceEquals(comparand, null))
		{
			return false;
		}
		if (object.ReferenceEquals(comparand, this))
		{
			return true;
		}
		return Value.Equals(comparand.Value);
	}

	internal override string Serialize()
	{
		return m_value.ToString();
	}

	internal override void Deserialize(string context)
	{
		SetValueInternal(context);
	}

	internal override void InitializeValue()
	{
		SetValueDirect(ObtainValue());
	}

	internal override void UpdateValue()
	{
		if (!((SPPersistedObject)(object)base.ApplicationObject == (SPPersistedObject)null) && base.PropertyAccessor != null && base.IsDirty)
		{
			base.ApplicationObject.SetValue(base.PropertyAccessor, Value, shouldUpdate: false);
			ClearDirty();
		}
	}

	internal override void SetValueDirect(object newValue)
	{
		Value = (T)newValue;
	}
}
