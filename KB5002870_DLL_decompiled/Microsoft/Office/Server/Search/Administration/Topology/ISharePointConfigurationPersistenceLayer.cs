using System.IO;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface ISharePointConfigurationPersistenceLayer
{
	long GetHighestVersionNumber(string nodeName, string configurationName);

	void PersistConfigurationToDatabase(string nodeName, long version, string configurationName, XmlDocument configuration);

	void PersistConfigurationToDatabase(string nodeName, long version, string configurationName, string configuration);

	void PersistConfigurationToDatabase(string nodeName, long version, string configurationName, Stream configuration);

	string RetrieveConfigurationFromDatabaseAsString(string nodeName, long version, string configurationName);

	Stream RetrieveConfigurationFromDatabaseAsStream(string nodeName, long version, string configurationName);

	void PurgeOldConfigurations(string nodeName, long maxVersionToPurge);
}
