using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Variable : AstNode
{
	private string localname;

	private string prefix;

	public override AstType Type => AstType.Variable;

	public override XPathResultType ReturnType => XPathResultType.Any;

	public string Localname => localname;

	public string Prefix
	{
		get
		{
			return prefix;
		}
		set
		{
			prefix = value;
		}
	}

	public Variable(string name, string prefix)
	{
		localname = name;
		this.prefix = prefix;
	}

	internal override AstNode Clone()
	{
		return new Variable(localname, prefix);
	}
}
