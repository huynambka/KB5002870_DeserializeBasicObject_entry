using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public abstract class HostEcosystem
{
	public virtual EcosystemInfo GetEcosystemInfo()
	{
		throw new NotImplementedException();
	}

	public virtual string GetFileQuerySignature(string hostNativeFileData)
	{
		throw new NotImplementedException();
	}

	public virtual object GetRootContainer()
	{
		throw new NotImplementedException();
	}

	public virtual void GetHostPublicKeyData()
	{
		throw new NotImplementedException();
	}
}
