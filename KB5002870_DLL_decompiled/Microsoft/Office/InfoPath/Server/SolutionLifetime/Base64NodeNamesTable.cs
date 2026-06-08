using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class Base64NodeNamesTable : IBinarySerializable
{
	private class CollectBase64FieldsInformationVisitor : ControlTreeVisitor
	{
		internal Dictionary<string, string> _nodeNames;

		internal CollectBase64FieldsInformationVisitor(Dictionary<string, string> nodeNames)
		{
			_nodeNames = nodeNames;
		}

		internal override void VisitLeafControl(LeafControl control)
		{
			base.VisitLeafControl(control);
			if (!control.HasBase64Data())
			{
				return;
			}
			ParsedXPath absoluteXPath = control.SnippetElement.GetAbsoluteXPath();
			if (absoluteXPath != null)
			{
				List<AstNode> xPathSteps = absoluteXPath.GetXPathSteps();
				string namespaceUri = absoluteXPath.NamespaceManager.LookupNamespace(((Axis)xPathSteps[0]).Prefix);
				string name = ((Axis)xPathSteps[0]).Name;
				string text = ConstructName(namespaceUri, name);
				if (!_nodeNames.ContainsKey(text))
				{
					_nodeNames.Add(text, text);
				}
			}
		}
	}

	private Dictionary<string, string> _base64NodeNames;

	internal bool HasEntries => _base64NodeNames.Count > 0;

	internal bool Contains(string localName, string namespeaceUri)
	{
		string key = ConstructName(namespeaceUri, localName);
		return _base64NodeNames.ContainsKey(key);
	}

	internal Base64NodeNamesTable()
	{
		_base64NodeNames = new Dictionary<string, string>(StringComparer.Ordinal);
		string text = ConstructName("http://schemas.microsoft.com/office/infopath/2003/SignatureProperties", "ScreenDumpPNG");
		if (!_base64NodeNames.ContainsKey(text))
		{
			_base64NodeNames.Add(text, text);
		}
	}

	internal void AddNodesFromView(Solution solution, View view)
	{
		ULS.SendTraceTag(1831941750u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Entering CollectBase64FieldsInformation visitor. FormTemplate: {0}. View={1}", (solution.Information != null) ? solution.Information.Name.ToString() : string.Empty, view.Name);
		try
		{
			CollectBase64FieldsInformationVisitor collectBase64FieldsInformationVisitor = new CollectBase64FieldsInformationVisitor(_base64NodeNames);
			collectBase64FieldsInformationVisitor.VisitControl(view.ViewControl);
		}
		finally
		{
			ULS.SendTraceTag(1831941751u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Leaving CollectBase64FieldsInformation visitor. FormTemplate: {0}. View={1}", (solution.Information != null) ? solution.Information.Name.ToString() : string.Empty, view.Name);
		}
	}

	internal Base64NodeNamesTable(EnhancedBinaryReader reader)
	{
		List<string> list = new List<string>();
		reader.ReadList(list);
		_base64NodeNames = new Dictionary<string, string>(StringComparer.Ordinal);
		Action<string> action = delegate(string name)
		{
			_base64NodeNames.Add(name, name);
		};
		list.ForEach(action);
	}

	private static string ConstructName(string namespaceUri, string localName)
	{
		return "{" + namespaceUri + "}" + localName;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		List<string> list = new List<string>(_base64NodeNames.Values);
		writer.WriteList(list);
	}
}
