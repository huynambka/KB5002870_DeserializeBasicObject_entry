using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class MacroProvider
{
	protected class LocalizedStringProvider : MacroProvider
	{
		private CultureInfo cultureInfo;

		public LocalizedStringProvider(CultureInfo culture)
		{
			cultureInfo = culture;
		}

		public override string GetReplacementString(string name)
		{
			if (cultureInfo == null)
			{
				return PSResourceManager.PSI.GetString(name);
			}
			return PSResourceManager.PSI.GetString(name, cultureInfo);
		}
	}

	protected class StaticFieldValueProvider : MacroProvider
	{
		private Type _classType;

		public StaticFieldValueProvider(Type typeForProvider)
		{
			_classType = typeForProvider;
		}

		public override string GetReplacementString(string name)
		{
			FieldInfo field = _classType.GetField(name);
			if (null == field || !field.IsStatic)
			{
				throw new ArgumentException(name + " is not a public static field of " + _classType.ToString());
			}
			object value = field.GetValue(null);
			return value.ToString();
		}
	}

	protected class IntFromEnumValueProvider : MacroProvider
	{
		private Type _enumType;

		public IntFromEnumValueProvider(Type typeForEnum)
		{
			_enumType = typeForEnum;
		}

		public override string GetReplacementString(string name)
		{
			foreach (object value in Enum.GetValues(_enumType))
			{
				if (name == value.ToString())
				{
					return System.Convert.ToInt32(value).ToString();
				}
			}
			throw new ArgumentException(name + " is not a valid enumeration value");
		}
	}

	public abstract string GetReplacementString(string name);

	public static MacroProvider GetInstance(string provider, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(provider))
		{
			return new LocalizedStringProvider(culture);
		}
		return provider.ToUpperInvariant() switch
		{
			"STAGE" => new StaticFieldValueProvider(typeof(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.Stages)), 
			"PHASE" => new StaticFieldValueProvider(typeof(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.Phases)), 
			"CF" => new StaticFieldValueProvider(typeof(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.CustomFields)), 
			"CFTYPE" => new IntFromEnumValueProvider(typeof(CustomField.Type)), 
			"CFMAXVALS" => new IntFromEnumValueProvider(typeof(CustomField.AcceptableMaxValues)), 
			"WFCFLOOKUPTBL" => new StaticFieldValueProvider(typeof(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables)), 
			_ => throw new ArgumentException("Unknown provider (" + provider + ") specified"), 
		};
	}
}
