using System.Collections.Specialized;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class CommandLineParameter
{
	private string name;

	private bool isRequired;

	private string defaultValue;

	private CommandLineParameterValidator validator;

	private string helpMessage;

	private bool userTypedIn;

	private string value;

	internal string Name => name;

	internal bool IsRequired => isRequired;

	internal string DefaultValue => defaultValue;

	internal string HelpMessage => helpMessage;

	internal string Value => value;

	internal bool UserTypedIn => userTypedIn;

	internal CommandLineParameter(string name, bool isRequired, string defaultValue, CommandLineParameterValidator validator, string helpMessage)
	{
		this.name = name;
		this.isRequired = isRequired;
		this.defaultValue = defaultValue;
		this.validator = validator;
		if (!string.IsNullOrEmpty(helpMessage))
		{
			this.helpMessage = helpMessage;
		}
	}

	internal CommandLineParameter(string name, bool isRequired, string defaultValue)
		: this(name, isRequired, defaultValue, null, null)
	{
	}

	internal CommandLineParameter(string name, bool isRequired)
		: this(name, isRequired, null, null, null)
	{
	}

	internal void Initialize(StringDictionary keyValues)
	{
		value = keyValues[name];
		userTypedIn = value != null;
		if (!userTypedIn)
		{
			value = defaultValue;
		}
	}

	internal bool Validate()
	{
		if (validator != null && !validator.Validate(value))
		{
			return false;
		}
		return true;
	}
}
