namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal class FaultMapEntry
{
	private string action;

	private ExceptionMap[] mappedExceptions;

	internal string Action => action;

	internal ExceptionMap[] MappedExceptions => mappedExceptions;

	internal FaultMapEntry(string action, ExceptionMap[] mappedExceptions)
	{
		this.action = action;
		this.mappedExceptions = mappedExceptions;
	}
}
