using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Base;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ProjectNamespaces
{
	public static string guidsCollectionNamespace = "http://tempuri.org/GuidsCollection.xsd";
}
