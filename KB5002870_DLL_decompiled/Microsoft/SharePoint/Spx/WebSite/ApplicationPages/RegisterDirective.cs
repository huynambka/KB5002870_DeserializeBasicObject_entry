namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class RegisterDirective
{
	private string tagPrefix;

	private string typeNamespace;

	private string assembly;

	public string TagPrefix => tagPrefix;

	public string Namespace => typeNamespace;

	public string Assembly => assembly;

	public string Html => "<%@ Register TagPrefix=\"" + tagPrefix + "\" Namespace=\"" + typeNamespace + "\" Assembly=\"" + assembly + "\" %>";

	public RegisterDirective(string tagPrefix, string typeNamespace, string assembly)
	{
		this.tagPrefix = tagPrefix;
		this.typeNamespace = typeNamespace;
		this.assembly = assembly;
	}

	protected RegisterDirective()
	{
	}

	public string ConstructTypeName(string className)
	{
		return typeNamespace + "." + className + "," + assembly;
	}
}
