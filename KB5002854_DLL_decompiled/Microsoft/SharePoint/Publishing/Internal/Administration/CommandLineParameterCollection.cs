using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class CommandLineParameterCollection : Dictionary<string, CommandLineParameter>
{
	internal void Add(CommandLineParameter parameter)
	{
		Add(parameter.Name, parameter);
	}
}
