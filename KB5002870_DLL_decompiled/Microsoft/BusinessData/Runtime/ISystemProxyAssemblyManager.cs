using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public interface ISystemProxyAssemblyManager
{
	byte[] RetreiveAssemblyBytes(byte[] storedBytes, out IList<byte[]> dependentAssemblies);
}
