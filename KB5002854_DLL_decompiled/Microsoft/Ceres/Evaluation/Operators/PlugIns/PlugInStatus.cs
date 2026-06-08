using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public class PlugInStatus
{
	private readonly IList<PlugInStatusMessage> statusMessages = new List<PlugInStatusMessage>(1);

	private readonly NamedPlugIn owner;

	public ValidationStatus Status { get; set; }

	public IList<PlugInStatusMessage> StatusMessages => statusMessages;

	internal PlugInStatus(NamedPlugIn owner)
	{
		this.owner = owner;
		Status = ValidationStatus.NotValidated;
	}

	public void AddWarning(string message)
	{
		AddWarning(message, null);
	}

	public void AddWarning(string message, string involvedProperty)
	{
		statusMessages.Add(PlugInStatusMessage.Warning(owner, message, involvedProperty));
	}

	public void AddError(string message)
	{
		AddError(message, null);
		Status = ValidationStatus.Error;
	}

	public void AddError(string message, string involvedProperty)
	{
		statusMessages.Add(PlugInStatusMessage.Error(owner, message, involvedProperty));
		Status = ValidationStatus.Error;
	}

	internal virtual void Clear()
	{
		Status = ValidationStatus.NotValidated;
		statusMessages.Clear();
	}
}
