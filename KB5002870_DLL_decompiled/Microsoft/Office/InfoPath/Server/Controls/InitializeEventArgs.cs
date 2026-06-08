using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Controls;

public sealed class InitializeEventArgs : EventArgs
{
	private Dictionary<string, string> _inputParameters;

	public Dictionary<string, string> InputParameters => _inputParameters;

	private InitializeEventArgs()
	{
	}

	internal InitializeEventArgs(Dictionary<string, string> inputParameters)
	{
		_inputParameters = inputParameters;
	}
}
