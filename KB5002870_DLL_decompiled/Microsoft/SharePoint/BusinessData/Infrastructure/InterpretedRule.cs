using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class InterpretedRule : MarshalByRefObject
{
	internal abstract char TypeCode { get; }

	internal abstract string RuleName { get; }

	internal abstract void Apply(ref object value);

	internal abstract void ReverseApply(ref object value);

	internal abstract void ApplyToType(ref Type type);

	internal abstract void ApplyToTypeName(ref string typeName);

	internal abstract bool CanApplyToType(Type type);

	internal string Serialize()
	{
		string text = SpecificSerialization();
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { TypeCode, text });
	}

	internal static InterpretedRule DeSerialize(string serialized)
	{
		string serialized2 = serialized.Substring(1);
		return serialized[0] switch
		{
			'T' => TypeConversion.SpecificDeserialization(serialized2), 
			'S' => StringNormalize.SpecificDeserialization(serialized2), 
			'D' => DateTimeNormalize.SpecificDeserialization(serialized2), 
			_ => null, 
		};
	}

	internal virtual void Initialize(ILobSystemStruct lobSystemStruct)
	{
	}

	internal static InterpretedRule Create(string name, IDictionary<string, string> configuration)
	{
		return name switch
		{
			"ConvertType" => new TypeConversion(configuration), 
			"NormalizeString" => new StringNormalize(configuration), 
			"NormalizeDateTime" => new DateTimeNormalize(configuration), 
			_ => throw new InvalidProgramException("You've forgot to add the new rule type to create!"), 
		};
	}

	internal abstract string SpecificSerialization();

	internal abstract IDictionary<string, string> GetConfiguration();

	internal static string SerializeAll(IList<InterpretedRule> rules)
	{
		if (rules == null || rules.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (InterpretedRule rule in rules)
		{
			string value = rule.Serialize();
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('\0');
			}
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	internal static InterpretedRule[] DeserializeAll(string serialized)
	{
		if (string.IsNullOrEmpty(serialized))
		{
			return null;
		}
		char[] separator = new char[1];
		string[] array = serialized.Split(separator);
		InterpretedRule[] array2 = new InterpretedRule[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = DeSerialize(array[i]);
		}
		return array2;
	}
}
