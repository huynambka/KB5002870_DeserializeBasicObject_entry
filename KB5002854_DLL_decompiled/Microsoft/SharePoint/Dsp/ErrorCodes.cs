namespace Microsoft.SharePoint.Dsp;

internal class ErrorCodes
{
	internal const string SYNTAX = "Client.Dsp.Syntax";

	internal const string FIELD = "Client.Dsp.Syntax.InvalidField";

	internal const string LOCALHOST = "Client.Dsp.Syntax.DataRoot.Localhost";

	internal const string AUTH = "Client.Dsp.Authentication";

	internal const string SECURITY = "Client.Dsp.Security.CrossDomainDataAccess";

	internal const string VERSION = "Client.Dsp.Version";

	internal const string PARAM = "Client.Dsp.ParametersRequired";

	internal const string INVALIDSITE = "Client.Dsp.InvalidSite";

	internal const string EXEC = "Server.Dsp.QueryExecution";

	internal const string INVALIDOBJ = "Server.Dsp.QueryExecution.InvalidObject";

	internal const string INTERNAL = "Server.Dsp.InternalError";

	internal const string CONFIG = "Server.Dsp.Configuration";

	internal const string DISABLED = "Server.Dsp.Configuration.Disabled";

	internal const string PROVIDER = "Server.Dsp.Configuration.OleDbProviderDisabled";

	internal const string UPDATEDISABLED = "Server.Dsp.Configuration.UpdateDisabled";

	internal const string CONNECT = "Server.Dsp.Connect";

	private ErrorCodes()
	{
	}
}
