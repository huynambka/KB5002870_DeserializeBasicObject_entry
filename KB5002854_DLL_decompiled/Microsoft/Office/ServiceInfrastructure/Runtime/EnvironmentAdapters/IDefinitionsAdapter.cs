using System.IO;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IDefinitionsAdapter
{
	OsiDefinitions GetOsiDefinitions();

	OsiDefinitions GetOsiDefinitions(OfficeServiceType agentType);

	OsiDefinitions GetOsiDefinitions(DirectoryInfo directory);
}
