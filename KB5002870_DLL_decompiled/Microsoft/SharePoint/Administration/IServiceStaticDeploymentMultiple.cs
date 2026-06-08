using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

public interface IServiceStaticDeploymentMultiple : IServiceAdministration
{
	IList<SPServiceApplication> CreateStaticApplications();
}
