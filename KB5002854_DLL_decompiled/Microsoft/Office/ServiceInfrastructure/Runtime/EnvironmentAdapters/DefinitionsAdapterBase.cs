using System;
using System.IO;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class DefinitionsAdapterBase : IDefinitionsAdapter
{
	public virtual OsiDefinitions GetOsiDefinitions()
	{
		throw new NotImplementedException();
	}

	public virtual OsiDefinitions GetOsiDefinitions(OfficeServiceType agentType)
	{
		throw new NotImplementedException();
	}

	public virtual OsiDefinitions GetOsiDefinitions(DirectoryInfo directory)
	{
		throw new NotImplementedException();
	}
}
