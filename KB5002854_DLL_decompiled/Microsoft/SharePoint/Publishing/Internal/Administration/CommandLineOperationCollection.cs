using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class CommandLineOperationCollection : Dictionary<string, CommandLineOperation>
{
	internal void Add(CommandLineOperation operation)
	{
		Add(operation.CommandName, operation);
	}
}
