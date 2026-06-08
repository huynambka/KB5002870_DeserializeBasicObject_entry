using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public interface IOsiUlsCategoriesDefinition
{
	IEnumerable<OsiUlsCategory> DefinedUlsCategories { get; }
}
