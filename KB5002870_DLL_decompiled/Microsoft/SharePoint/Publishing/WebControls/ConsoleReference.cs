using System.Reflection;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ConsoleReference
{
	private Assembly assembly;

	private string assemblyNamespace;

	public Assembly Assembly => assembly;

	public string Namespace => assemblyNamespace;

	public ConsoleReference(string nspace, Assembly asm)
	{
		assemblyNamespace = nspace;
		assembly = asm;
	}
}
