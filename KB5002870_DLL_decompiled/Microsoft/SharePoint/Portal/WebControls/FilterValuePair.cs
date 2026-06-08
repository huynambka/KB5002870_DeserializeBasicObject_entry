using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

public struct FilterValuePair
{
	private string _value;

	private string description;

	public string Description
	{
		get
		{
			if (!string.IsNullOrEmpty(description))
			{
				return description;
			}
			if (_value != null)
			{
				return _value;
			}
			return StringResourceManager.GetString(LocStringId.Filters_EmptyValueLabel);
		}
		set
		{
			description = value;
		}
	}

	public bool HasDescription
	{
		get
		{
			if (!string.IsNullOrEmpty(description))
			{
				return description != _value;
			}
			return false;
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public FilterValuePair(string value)
	{
		_value = value;
		description = null;
	}

	public FilterValuePair(string value, string description)
	{
		_value = value;
		this.description = description;
	}

	public override bool Equals(object o)
	{
		if (o is FilterValuePair)
		{
			return this == (FilterValuePair)o;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((_value != null) ? _value.GetHashCode() : 0) ^ ((description != null) ? description.GetHashCode() : 0);
	}

	public static bool operator ==(FilterValuePair a, FilterValuePair b)
	{
		if (a.Value == b.Value)
		{
			return a.Description == b.Description;
		}
		return false;
	}

	public static bool operator !=(FilterValuePair a, FilterValuePair b)
	{
		if (!(a.Value != b.Value))
		{
			return a.Description != b.Description;
		}
		return true;
	}
}
