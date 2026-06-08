using System;
using System.Collections.Generic;
using Cobalt.Serialization;

namespace Cobalt.Base.Graphing;

public class DiagnosticGraphDump : ICobaltSerializable
{
	public List<DiagnosticGraphDumpNode> Nodes { get; set; }

	public DiagnosticGraphDump()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		writer.WriteBeginElement(1);
		if (Nodes != null)
		{
			foreach (DiagnosticGraphDumpNode node in Nodes)
			{
				node?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static DiagnosticGraphDump Deserialize(SerializationReader reader)
	{
		return new DiagnosticGraphDump(reader);
	}

	private DiagnosticGraphDump(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		Nodes = new List<DiagnosticGraphDumpNode>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			List<DiagnosticGraphDumpNode> list = new List<DiagnosticGraphDumpNode>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					DiagnosticGraphDumpNode item = DiagnosticGraphDumpNode.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			Nodes = list;
		}
	}

	public static DiagnosticGraphDump Get(Graph graph)
	{
		Dictionary<GraphNode, ulong> dictionary = new Dictionary<GraphNode, ulong>();
		ulong num = 1uL;
		foreach (GraphNode item2 in graph.GetGenericDepthFirstTraverser())
		{
			if (!dictionary.TryGetValue(item2, out var value))
			{
				value = checked(num++);
				dictionary.Add(item2, value);
			}
		}
		List<DiagnosticGraphDumpNode> list = new List<DiagnosticGraphDumpNode>();
		foreach (GraphNode item3 in graph.GetGenericDepthFirstTraverser())
		{
			if (!dictionary.TryGetValue(item3, out var value2))
			{
				throw new ShipAssertFailedException();
			}
			List<ulong> list2 = new List<ulong>();
			foreach (GraphNode genericChild in item3.GenericChildren)
			{
				if (genericChild != null)
				{
					if (!dictionary.TryGetValue(genericChild, out var value3))
					{
						throw new ShipAssertFailedException();
					}
					list2.Add(value3);
				}
			}
			DiagnosticGraphDumpNode diagnosticGraphDumpNode = new DiagnosticGraphDumpNode();
			diagnosticGraphDumpNode.Id = value2;
			diagnosticGraphDumpNode.Text = item3.ToString();
			diagnosticGraphDumpNode.Children = list2;
			DiagnosticGraphDumpNode item = diagnosticGraphDumpNode;
			list.Add(item);
		}
		DiagnosticGraphDump diagnosticGraphDump = new DiagnosticGraphDump();
		diagnosticGraphDump.Nodes = list;
		return diagnosticGraphDump;
	}
}
