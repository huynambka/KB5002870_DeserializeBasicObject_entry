using System;
using System.Collections;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class NullSystemUtility : ISystemUtility
{
	public ITypeReflector DefaultTypeReflector
	{
		get
		{
			throw new InvalidProgramException();
		}
	}

	public IConnectionManager DefaultConnectionManager
	{
		get
		{
			throw new InvalidProgramException();
		}
	}

	public void ExecuteStatic(IMethodInstance mi, ILobSystemInstance si, object[] args, IExecutionContext context)
	{
		throw new InvalidProgramException();
	}

	public IEnumerator CreateEntityInstanceDataEnumerator(object rawStream, ISharedEntityState sharedEntityState)
	{
		throw new InvalidProgramException();
	}
}
