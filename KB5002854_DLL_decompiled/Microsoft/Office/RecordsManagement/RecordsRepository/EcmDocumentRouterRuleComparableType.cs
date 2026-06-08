using System;
using System.Reflection;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal abstract class EcmDocumentRouterRuleComparableType
{
	internal static string[] EmptyOperators = new string[2] { "IsEmpty", "IsNotEmpty" };

	internal abstract SupportedOperators SupportedOperators { get; }

	internal AvailableOperators AvailableOperators
	{
		get
		{
			AvailableOperators availableOperators = AvailableOperators.EmptyMask;
			if (IsSupported(SupportedOperators, SupportedOperators.IsEqual))
			{
				availableOperators |= (AvailableOperators)3;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.GreaterThan))
			{
				availableOperators |= (AvailableOperators)36;
			}
			if (IsSupported(SupportedOperators, (SupportedOperators)3))
			{
				availableOperators |= (AvailableOperators)24;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.BeginsWith))
			{
				availableOperators |= (AvailableOperators)192;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.EndsWith))
			{
				availableOperators |= (AvailableOperators)768;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.Contains))
			{
				availableOperators |= (AvailableOperators)3072;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.EqualsOrIsAChildOf))
			{
				availableOperators |= (AvailableOperators)12288;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.IsEmpty))
			{
				availableOperators |= (AvailableOperators)49152;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.ContainsAny))
			{
				availableOperators |= AvailableOperators.ContainsAny;
			}
			if (IsSupported(SupportedOperators, SupportedOperators.ContainsAnyOrChildOf))
			{
				availableOperators |= (AvailableOperators)393216;
			}
			return availableOperators;
		}
	}

	public virtual bool? IsEqual(object columnValue, object specifiedValue)
	{
		return null;
	}

	public virtual bool? GreaterThan(object columnValue, object specifiedValue)
	{
		return null;
	}

	public virtual bool? ContainsAny(object columnValue, object specifiedValue)
	{
		return null;
	}

	public virtual bool? ContainsAnyOrChildOf(object columnValue, object specifiedValue)
	{
		return null;
	}

	public virtual bool? ContainsAllOrChildOf(object columnValue, object specifiedValue)
	{
		return null;
	}

	public virtual bool? IsEmpty(object columnValue)
	{
		return columnValue == null || string.IsNullOrEmpty(columnValue.ToString());
	}

	public bool? IsNotEqual(object columnValue, object specifiedValue)
	{
		bool? flag = IsEqual(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public bool? LessThanOrEqual(object columnValue, object specifiedValue)
	{
		bool? flag = GreaterThan(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public bool? IsNotEmpty(object columnValue)
	{
		bool? flag = IsEmpty(columnValue);
		return flag.HasValue && !flag.Value;
	}

	public bool? GreaterThanOrEqual(object columnValue, object specifiedValue)
	{
		bool? flag = IsEqual(columnValue, specifiedValue);
		bool? flag2 = GreaterThan(columnValue, specifiedValue);
		if (!flag2.HasValue || !flag.HasValue)
		{
			return null;
		}
		return flag2.Value || flag.Value;
	}

	public bool? LessThan(object columnValue, object specifiedValue)
	{
		bool? flag = GreaterThanOrEqual(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public virtual bool? BeginsWith(object columnValue, object specifiedValue)
	{
		return null;
	}

	public bool? NotBeginsWith(object columnValue, object specifiedValue)
	{
		bool? flag = BeginsWith(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public virtual bool? EndsWith(object columnValue, object specifiedValue)
	{
		return null;
	}

	public bool? NotEndsWith(object columnValue, object specifiedValue)
	{
		bool? flag = EndsWith(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public virtual bool? Contains(object columnValue, object specifiedValue)
	{
		return null;
	}

	public bool? NotContains(object columnValue, object specifiedValue)
	{
		bool? flag = Contains(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	public virtual bool? EqualsOrIsAChildOf(object columnValue, object specifiedValue)
	{
		return null;
	}

	public bool? NotEqualsOrIsAChildOf(object columnValue, object specifiedValue)
	{
		bool? flag = EqualsOrIsAChildOf(columnValue, specifiedValue);
		if (!flag.HasValue)
		{
			return null;
		}
		return !flag;
	}

	private static bool IsSupported(SupportedOperators allSupportedOps, SupportedOperators op)
	{
		return (allSupportedOps & op) == op;
	}

	internal EcmDocumentRouterOperatorTable GetMethodTable()
	{
		return new EcmDocumentRouterOperatorTable(GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public));
	}

	internal string[] GetSortedOperators()
	{
		object obj = AvailableOperators;
		if (obj == null)
		{
			return new string[0];
		}
		string text = Enum.Format(typeof(AvailableOperators), obj, "f");
		if (string.IsNullOrEmpty(text))
		{
			return new string[0];
		}
		return text.Split(new string[1] { ", " }, StringSplitOptions.None);
	}

	internal static bool IsAlternativeSupportedFullStringType(SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)fieldType == 0 || (int)fieldType == 18)
		{
			return true;
		}
		return false;
	}
}
