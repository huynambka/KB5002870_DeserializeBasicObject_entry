using System;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public class PlugInStatusMessage : StatusMessage
{
	public NamedPlugIn Reporter { get; private set; }

	public string InvolvedProperty { get; private set; }

	protected internal PlugInStatusMessage(NamedPlugIn plugIn, string message, Severity severity, string involvedProperty)
		: base(message, severity)
	{
		Reporter = plugIn;
		InvolvedProperty = involvedProperty;
	}

	public static PlugInStatusMessage Warning(NamedPlugIn plugIn, string message, string involvedProperty)
	{
		return new PlugInStatusMessage(plugIn, message, Severity.Warning, involvedProperty);
	}

	public static PlugInStatusMessage Error(NamedPlugIn plugIn, string message, string involvedProperty)
	{
		return new PlugInStatusMessage(plugIn, message, Severity.Error, involvedProperty);
	}

	public override string ToString()
	{
		return string.Concat(base.Severity, ": ", base.Message);
	}
}
