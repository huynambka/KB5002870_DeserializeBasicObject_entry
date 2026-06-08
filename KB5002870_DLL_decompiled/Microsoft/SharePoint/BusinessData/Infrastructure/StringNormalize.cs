using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StringNormalize : InterpretedRule
{
	public enum Mode
	{
		NoChange,
		NormalizeToEmptyString,
		NormalizeToNull
	}

	private int forward;

	private int backward;

	public Mode FromLob => (Mode)forward;

	public Mode ToLob => (Mode)backward;

	internal override char TypeCode => 'S';

	internal override string RuleName => "NormalizeString";

	public StringNormalize(Mode fromLob, Mode toLob)
	{
		forward = (int)fromLob;
		backward = (int)toLob;
	}

	internal StringNormalize(bool bdcnull, bool backendNull)
	{
		forward = ((!bdcnull) ? 1 : 2);
		backward = ((!backendNull) ? 1 : 2);
	}

	private StringNormalize()
	{
	}

	internal StringNormalize(IDictionary<string, string> configuration)
	{
		forward = -1;
		backward = -1;
		for (int i = 0; i < 3; i++)
		{
			if (configuration["FromLOB"] == ((Mode)i).ToString())
			{
				forward = i;
			}
			if (configuration["ToLOB"] == ((Mode)i).ToString())
			{
				backward = i;
			}
		}
		if (forward == -1 || backward == -1)
		{
			throw new ArgumentException();
		}
	}

	internal override IDictionary<string, string> GetConfiguration()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("FromLOB", ((Mode)forward).ToString());
		dictionary.Add("ToLOB", ((Mode)backward).ToString());
		return dictionary;
	}

	internal override void Apply(ref object value)
	{
		if (forward == 1 && value == null)
		{
			value = string.Empty;
		}
		else if (forward == 2 && string.Empty.Equals(value))
		{
			value = null;
		}
	}

	internal override void ReverseApply(ref object value)
	{
		if (backward == 1 && value == null)
		{
			value = string.Empty;
		}
		else if (backward == 2 && string.Empty.Equals(value))
		{
			value = null;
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
		return type == typeof(string);
	}

	internal static InterpretedRule SpecificDeserialization(string serialized)
	{
		int num = serialized[0] - 65;
		StringNormalize stringNormalize = new StringNormalize();
		stringNormalize.forward = num / 10;
		stringNormalize.backward = num % 10;
		return stringNormalize;
	}

	internal override string SpecificSerialization()
	{
		return ((char)(65 + forward * 10 + backward)).ToString();
	}
}
