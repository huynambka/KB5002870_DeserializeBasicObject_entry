using System.Collections.Specialized;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal abstract class CommandLineOperation
{
	internal const int SuccessStatus = 0;

	private StringDictionary keyValues;

	private CommandLineParameterCollection parameters = new CommandLineParameterCollection();

	private StringDictionary KeyValues => keyValues;

	protected CommandLineParameterCollection Parameters => parameters;

	internal abstract string CommandName { get; }

	internal abstract string HelpMessage { get; }

	internal CommandLineOperation()
	{
	}

	internal void Initialize(StringDictionary keyValues)
	{
		this.keyValues = keyValues;
		foreach (CommandLineParameter value in Parameters.Values)
		{
			value.Initialize(this.keyValues);
		}
	}

	protected virtual void Validate()
	{
		string text = null;
		foreach (string key in keyValues.Keys)
		{
			if (key != "o" && !Parameters.ContainsKey(key))
			{
				text = text + Resources.GetFormattedString("ErrorCommandLineUnknownArgument", key) + "\n";
			}
		}
		if (text != null)
		{
			throw new CommandLineSyntaxException(text);
		}
		text = null;
		foreach (CommandLineParameter value in Parameters.Values)
		{
			if (value.IsRequired && !value.UserTypedIn)
			{
				text = text + Resources.GetFormattedString("ErrorCommandLineMissingRequiredArgument", value.Name) + "\n";
			}
			if (value.UserTypedIn && !value.Validate())
			{
				text += Resources.GetFormattedString("ErrorCommandLineInvalidArgument", value.Name);
				if (!string.IsNullOrEmpty(value.HelpMessage))
				{
					text = text + "\n\t" + value.HelpMessage;
				}
				text += "\n";
			}
		}
		if (text != null)
		{
			throw new CommandLineSyntaxException(text);
		}
	}

	internal abstract void CreateParameters();

	internal abstract int Run(out string output);
}
