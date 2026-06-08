using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IServiceKnownTypes
{
	IEnumerable<Type> GetKnownTypes();
}
