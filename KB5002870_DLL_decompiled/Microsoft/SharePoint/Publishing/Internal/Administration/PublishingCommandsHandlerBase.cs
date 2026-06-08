using System.Collections.Specialized;
using Microsoft.SharePoint.StsAdmin;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal abstract class PublishingCommandsHandlerBase : ISPStsadmCommand
{
	internal const string YesString = "yes";

	internal const string NoString = "no";

	private CommandLineOperationCollection publishingOperations = new CommandLineOperationCollection();

	protected CommandLineOperationCollection PublishingOperations => publishingOperations;

	public PublishingCommandsHandlerBase()
	{
	}

	internal void AddCommand(CommandLineOperation operation)
	{
		PublishingOperations.Add(operation.CommandName, operation);
	}

	public int Run(string command, StringDictionary keyValues, out string output)
	{
		CommandLineOperation commandLineOperation = PublishingOperations[command];
		commandLineOperation.Initialize(keyValues);
		return commandLineOperation.Run(out output);
	}

	public string GetHelpMessage(string command)
	{
		CommandLineOperation commandLineOperation = PublishingOperations[command];
		return commandLineOperation.HelpMessage;
	}
}
