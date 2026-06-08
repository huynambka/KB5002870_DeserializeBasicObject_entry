using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Filter
{
	private string name;

	private string value;

	private FilterType type;

	private FilterOperator op;

	private bool isValueProfileProperty;

	public string Name
	{
		get
		{
			if (name != null)
			{
				return name;
			}
			return string.Empty;
		}
		set
		{
			name = value;
		}
	}

	public FilterType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public FilterOperator Operator
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return op;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			op = value;
		}
	}

	public string EncodedName => EncodeName(name, type);

	public string EncodedOperator => EncodeOperator(op);

	public string Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public bool IsValueProfileProperty
	{
		get
		{
			return isValueProfileProperty;
		}
		set
		{
			isValueProfileProperty = value;
		}
	}

	public static string EncodeName(string name, FilterType type)
	{
		return EncodeNamePrefix(type) + name;
	}

	internal static Filter FromEncoded(string encodedName)
	{
		return FromEncoded(encodedName, null, null);
	}

	internal static Filter FromEncoded(string encodedName, string encodedOp, string value)
	{
		int num = encodedName.IndexOf('_');
		Filter filter = new Filter();
		filter.Name = encodedName.Substring(checked(num + 1));
		filter.Value = value;
		filter.Type = (FilterType)int.Parse(encodedName.Substring(0, num), CultureInfo.InvariantCulture);
		if (encodedOp != null)
		{
			filter.Operator = (FilterOperator)int.Parse(encodedOp, CultureInfo.InvariantCulture);
		}
		return filter;
	}

	internal static string EncodeNamePrefix(FilterType type)
	{
		int num = (int)type;
		return num.ToString(CultureInfo.InvariantCulture) + "_";
	}

	internal static string EncodeOperator(FilterOperator op)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		return ((int)op).ToString(CultureInfo.InvariantCulture);
	}
}
