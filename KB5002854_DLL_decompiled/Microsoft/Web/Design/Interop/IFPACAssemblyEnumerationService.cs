using System.Collections;

namespace Microsoft.Web.Design.Interop;

public interface IFPACAssemblyEnumerationService
{
	IEnumerable GetAssemblyNames(string name);
}
