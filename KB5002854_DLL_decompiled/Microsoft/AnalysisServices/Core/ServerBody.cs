namespace Microsoft.AnalysisServices.Core;

internal class ServerBody : MajorObjectBody
{
	public string version;

	public ServerEdition edition;

	public long editionID = -1L;

	public string productLevel;

	public ServerPropertyCollection properties;

	public string productName;

	public ServerMode serverMode = ServerMode.Default;

	public int defaultCompatibilityLevel;

	public ServerLocation serverLocation;

	public ServerBody(Server parent)
		: base(parent)
	{
		properties = new ServerPropertyCollection();
	}
}
