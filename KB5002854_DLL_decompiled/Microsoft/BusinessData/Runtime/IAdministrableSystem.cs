using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public interface IAdministrableSystem
{
	IList<AdministrableProperty> AdministrableLobSystemProperties { get; }

	IList<AdministrableProperty> AdministrableLobSystemInstanceProperties { get; }
}
