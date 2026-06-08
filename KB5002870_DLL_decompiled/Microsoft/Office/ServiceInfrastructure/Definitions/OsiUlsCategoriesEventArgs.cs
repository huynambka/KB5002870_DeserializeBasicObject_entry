using System;
using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiUlsCategoriesEventArgs : EventArgs
{
	public IEnumerable<OsiUlsCategory> Categories;
}
