using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class AdapterSubmitToHost : DataAdapter
{
	private string _name;

	private bool _submitAllowed;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal AdapterSubmitToHost()
	{
	}

	internal AdapterSubmitToHost(Solution solution, EnhancedBinaryReader reader)
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.Write(_submitAllowed);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_submitAllowed = reader.ReadBoolean();
	}

	internal sealed override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		string attribute = dataAdapterNode.GetAttribute("submitAllowed", string.Empty);
		_submitAllowed = (attribute.Equals("yes") ? true : false);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.AdapterSubmitToHost(this, document);
	}
}
