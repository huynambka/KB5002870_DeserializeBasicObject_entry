using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class SnippetTree : SnippetElement
{
	internal class XPathSnippetElementPair
	{
		private string _xPath;

		private SnippetElement _snippetElement;

		internal string XPath => _xPath;

		internal SnippetElement SnippetElement => _snippetElement;

		internal XPathSnippetElementPair(string xPath, SnippetElement snippetElement)
		{
			_xPath = xPath;
			_snippetElement = snippetElement;
		}
	}

	private List<SnippetElement> _serializedIdToSnippetMap;

	private StepSnippetTree _stepSnippetTree;

	private Dictionary<int, List<SnippetElement>> _multiplyBoundSnippetList;

	internal StepSnippetTree StepSnippetTree => _stepSnippetTree;

	internal SnippetTree()
	{
		_type = SnippetEntryType.DocumentRoot;
		_id = string.Empty;
	}

	internal void AssignSerializedIds()
	{
		_serializedIdToSnippetMap = new List<SnippetElement>();
		AssignSerializedIds(this);
	}

	internal void AssignSerializedId(SnippetElement snippetElement)
	{
		snippetElement.SerializedId = _serializedIdToSnippetMap.Count;
		_serializedIdToSnippetMap.Add(snippetElement);
	}

	private void AssignSerializedIds(SnippetElement snippetElement)
	{
		AssignSerializedId(snippetElement);
		foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
		{
			AssignSerializedIds(childSnippetElement);
		}
	}

	internal SnippetElement GetSnippetById(int serializedId)
	{
		return _serializedIdToSnippetMap[serializedId];
	}

	internal void CreateStepSnippetTree(Solution solution, View view)
	{
		SchemaNavigator schemaNavigator = (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator();
		_stepSnippetTree = new StepSnippetTree(solution, view, schemaNavigator);
		foreach (SnippetElement childSnippetElement in base.ChildSnippetElements)
		{
			_stepSnippetTree.AddSnippetElement(childSnippetElement, _stepSnippetTree.Root.MainDom, schemaNavigator);
		}
	}

	internal void AnnotateSnippetForInnerNodes(View view)
	{
		AnnotateSnippetForInnerNodes(view, this);
	}

	private void AnnotateSnippetForInnerNodes(View view, SnippetElement snippetElement)
	{
		if (snippetElement.SchemaType != null && snippetElement.SchemaType.SchemaObject != null && view.ConverterData.InnerNodeMap.TryGetValue(snippetElement.SchemaType.SchemaObject, out var value) && value.Second != View.ConversionData.InnerNodeType.None)
		{
			snippetElement.SetRoundtripModelToRequired(PostbackReason.InnerNodeExpression, snippetElement.GetAbsoluteXPath().ExpressionString);
		}
		foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
		{
			AnnotateSnippetForInnerNodes(view, childSnippetElement);
		}
	}

	internal void AnnotateSnippetForMultipleBinding()
	{
		if (_multiplyBoundSnippetList == null)
		{
			_multiplyBoundSnippetList = new Dictionary<int, List<SnippetElement>>();
		}
		else
		{
			_multiplyBoundSnippetList.Clear();
		}
		_stepSnippetTree.SetReadOnly();
		_stepSnippetTree.AnnotateSnippetForMultipleBinding(_stepSnippetTree.Root, null, null, processMultiplyBoundClasses: true, _multiplyBoundSnippetList);
	}

	private void EnsureMultiplyBoundSnippetList()
	{
		if (_multiplyBoundSnippetList == null)
		{
			_multiplyBoundSnippetList = new Dictionary<int, List<SnippetElement>>();
			_stepSnippetTree.AnnotateSnippetForMultipleBinding(_stepSnippetTree.Root, null, null, processMultiplyBoundClasses: false, _multiplyBoundSnippetList);
		}
	}

	internal List<SnippetElement> GetMultiplyBoundSnippet(int classId)
	{
		EnsureMultiplyBoundSnippetList();
		if (_multiplyBoundSnippetList.TryGetValue(classId, out var value))
		{
			return value;
		}
		return null;
	}

	internal SnippetNavigator CreateNavigator(XPathManager xPathManager)
	{
		return new SnippetNavigator(this, new NameTable(), xPathManager);
	}

	internal SnippetNavigator CreateNavigatorFromSnippetElement(XPathManager xPathManager, SnippetElement snippetElement)
	{
		SnippetNavigator snippetNavigator = new SnippetNavigator(this, new NameTable(), xPathManager);
		if (snippetNavigator.MoveToSnippetElement(snippetElement))
		{
			return snippetNavigator;
		}
		return null;
	}

	internal SnippetNavigator CreateNavigatorForDom(XPathManager xPathManager, string domName)
	{
		StepSnippetElement dom = _stepSnippetTree.Root.GetDom(domName);
		if (dom == null)
		{
			return null;
		}
		SnippetNavigator snippetNavigator = new SnippetNavigator(this, new NameTable(), xPathManager);
		snippetNavigator.MoveToDom(dom);
		return snippetNavigator;
	}

	public void SerializeSnippetMap(EnhancedBinaryWriter writer)
	{
		writer.Write(_serializedIdToSnippetMap.Count);
		for (int i = 0; i < _serializedIdToSnippetMap.Count; i++)
		{
			_serializedIdToSnippetMap[i].Serialize(writer);
		}
		writer.WriteObjectMap(_multiplyBoundSnippetList, EnhancedBinaryWriter.ItemWriterDelegateForInt, ItemWriterDelegateForSnippetReferenceList);
	}

	public static SnippetTree DeserializeSnippetMap(EnhancedBinaryReader reader, Solution solution, View view)
	{
		SnippetTree snippetTree = new SnippetTree();
		int num = reader.ReadInt32();
		snippetTree._serializedIdToSnippetMap = new List<SnippetElement>(num);
		snippetTree._serializedIdToSnippetMap.Add(snippetTree);
		snippetTree.Deserialize(reader, solution, snippetTree, view);
		for (int i = 1; i < num; i++)
		{
			snippetTree._serializedIdToSnippetMap.Add(new SnippetElement());
			snippetTree._serializedIdToSnippetMap[i].Deserialize(reader, solution, snippetTree, view);
		}
		snippetTree._multiplyBoundSnippetList = new Dictionary<int, List<SnippetElement>>();
		reader.ReadObjectMap(snippetTree._multiplyBoundSnippetList, EnhancedBinaryReader.ItemReaderDelegateForInt, snippetTree.ItemReaderDelegateForSnippetReferenceList);
		return snippetTree;
	}

	private static void ItemWriterDelegateForSnippetReferenceList(EnhancedBinaryWriter writer, List<SnippetElement> value)
	{
		List<int> list = new List<int>(value.Count);
		foreach (SnippetElement item in value)
		{
			list.Add(item.SerializedId);
		}
		writer.WriteList(list);
	}

	private void ItemReaderDelegateForSnippetReferenceList(EnhancedBinaryReader reader, out List<SnippetElement> value)
	{
		List<int> list = new List<int>();
		reader.ReadList(list);
		value = new List<SnippetElement>(list.Count);
		foreach (int item in list)
		{
			value.Add(GetSnippetById(item));
		}
	}
}
