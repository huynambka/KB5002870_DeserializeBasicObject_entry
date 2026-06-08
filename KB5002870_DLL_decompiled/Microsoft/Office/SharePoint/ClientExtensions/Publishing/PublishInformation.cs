using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal class PublishInformation
{
	private string solutionVersionFolderName;

	private string version;

	private DateTime publishTime;

	private string eTagOfDeploymentManifestFile;

	private string lobSystemHash;

	private string deploymentUrl;

	private bool selfSigned;

	public string SolutionVersionFolderName => solutionVersionFolderName;

	public string Version => version;

	public DateTime PublishTime => publishTime;

	public string eTag => eTagOfDeploymentManifestFile;

	public string LobSystemHash => lobSystemHash;

	public string DeploymentUrl => deploymentUrl;

	public bool SelfSigned => selfSigned;

	public PublishInformation(string versionFolderName, string versionString, DateTime newPublishTime, string eTagValue, string lobSystemHashValue, string deployUrl, bool selfSigned)
	{
		solutionVersionFolderName = versionFolderName;
		version = versionString;
		publishTime = newPublishTime;
		eTagOfDeploymentManifestFile = eTagValue;
		lobSystemHash = lobSystemHashValue;
		deploymentUrl = deployUrl;
		this.selfSigned = selfSigned;
	}
}
