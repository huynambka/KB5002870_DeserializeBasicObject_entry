using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DateTimeNormalize : InterpretedRule
{
	private int backEndMode;

	public DateTimeKind LobDateTimeKind => backEndMode switch
	{
		2 => DateTimeKind.Local, 
		3 => DateTimeKind.Unspecified, 
		1 => DateTimeKind.Utc, 
		_ => DateTimeKind.Local, 
	};

	internal override char TypeCode => 'D';

	internal override string RuleName => "NormalizeDateTime";

	private DateTimeNormalize(int mode)
	{
		backEndMode = mode;
	}

	public DateTimeNormalize(DateTimeKind lobKind)
	{
		switch (lobKind)
		{
		case DateTimeKind.Local:
			backEndMode = 2;
			break;
		case DateTimeKind.Unspecified:
			backEndMode = 3;
			break;
		case DateTimeKind.Utc:
			backEndMode = 1;
			break;
		}
	}

	internal DateTimeNormalize(IDictionary<string, string> configuration)
	{
		switch (configuration["LobDateTimeMode"])
		{
		case "UTC":
			backEndMode = 1;
			break;
		case "Local":
			backEndMode = 2;
			break;
		case "Unspecified":
			backEndMode = 3;
			break;
		case "Fixed":
			backEndMode = 4;
			throw new NotImplementedException();
		default:
			throw new ArgumentException();
		}
	}

	internal override IDictionary<string, string> GetConfiguration()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		switch (backEndMode)
		{
		case 2:
			dictionary.Add("LobDateTimeMode", "Local");
			break;
		case 3:
			dictionary.Add("LobDateTimeMode", "Unspecified");
			break;
		case 1:
			dictionary.Add("LobDateTimeMode", "UTC");
			break;
		}
		return dictionary;
	}

	internal override void Apply(ref object value)
	{
		DateTime? dateTime = value as DateTime?;
		if (!dateTime.HasValue)
		{
			return;
		}
		bool flag = value.GetType() == typeof(DateTime?);
		DateTime value2 = dateTime.Value;
		switch (value2.Kind)
		{
		case DateTimeKind.Local:
			if (backEndMode == 1 || backEndMode == 2)
			{
				value = value2.ToUniversalTime();
			}
			else if (backEndMode == 3)
			{
				value = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
			}
			else if (backEndMode != 4)
			{
			}
			break;
		case DateTimeKind.Unspecified:
			if (backEndMode == 1 || backEndMode == 3)
			{
				value = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
			}
			else if (backEndMode == 2)
			{
				value = value2.ToUniversalTime();
			}
			else if (backEndMode != 4)
			{
			}
			break;
		case DateTimeKind.Utc:
			if (backEndMode == 2)
			{
				value = value2.ToUniversalTime();
				break;
			}
			_ = backEndMode;
			_ = 4;
			break;
		}
		if (flag)
		{
			value = (DateTime?)value;
		}
	}

	internal override void ReverseApply(ref object value)
	{
		DateTime? dateTime = value as DateTime?;
		if (!dateTime.HasValue)
		{
			return;
		}
		bool flag = value.GetType() == typeof(DateTime?);
		DateTime value2 = dateTime.Value;
		switch (value2.Kind)
		{
		case DateTimeKind.Local:
			if (backEndMode == 1)
			{
				value = value2.ToUniversalTime();
			}
			else if (backEndMode == 3)
			{
				value = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified);
			}
			else if (backEndMode != 4)
			{
			}
			break;
		case DateTimeKind.Unspecified:
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_DateTimeIsUnspecified"));
		case DateTimeKind.Utc:
			if (backEndMode == 2)
			{
				value = value2.ToLocalTime();
				break;
			}
			if (backEndMode == 3)
			{
				value = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified);
				break;
			}
			_ = backEndMode;
			_ = 4;
			break;
		}
		if (flag)
		{
			value = (DateTime?)value;
		}
	}

	internal override void ApplyToType(ref Type type)
	{
	}

	internal override void ApplyToTypeName(ref string typeName)
	{
	}

	internal override bool CanApplyToType(Type type)
	{
		if (!(type == typeof(DateTime)))
		{
			return type == typeof(DateTime?);
		}
		return true;
	}

	internal static InterpretedRule SpecificDeserialization(string serialized)
	{
		return new DateTimeNormalize(serialized[0] - 65);
	}

	internal override string SpecificSerialization()
	{
		return ((char)(65 + backEndMode)).ToString();
	}
}
