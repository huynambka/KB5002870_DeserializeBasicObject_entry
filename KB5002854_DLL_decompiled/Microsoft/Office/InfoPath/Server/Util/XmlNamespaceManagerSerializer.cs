using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XmlNamespaceManagerSerializer : IBinarySerializable
{
	private const int SerializationVersion = 1;

	private XmlNamespaceManager _namespaceManager;

	internal XmlNamespaceManager NamespaceManager => _namespaceManager;

	internal XmlNamespaceManagerSerializer(XmlNamespaceManager namespaceManager)
	{
		_namespaceManager = namespaceManager;
	}

	internal XmlNamespaceManagerSerializer(EnhancedBinaryReader reader, bool isProcessorObject)
	{
		if (reader.VersionTable != null && reader.VersionTable[VersionTableEntryId.XmlNamespaceManagerSerializer] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.XmlNamespaceManagerSerializer);
		}
		while (reader.ReadBoolean())
		{
			if (_namespaceManager == null)
			{
				if (isProcessorObject)
				{
					_namespaceManager = new ProcessorObject(new NameTable());
				}
				else
				{
					_namespaceManager = new XmlNamespaceManager(new NameTable());
				}
			}
			else
			{
				_namespaceManager.PushScope();
			}
			for (int num = reader.ReadInt32(); num > 0; num--)
			{
				string prefix = reader.ReadString();
				string uri = reader.ReadString();
				_namespaceManager.AddNamespace(prefix, uri);
			}
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		if (writer.VersionTable != null)
		{
			writer.VersionTable[VersionTableEntryId.XmlNamespaceManagerSerializer] = 1;
		}
		if (_namespaceManager != null)
		{
			Stack<IDictionary<string, string>> stack = new Stack<IDictionary<string, string>>();
			do
			{
				stack.Push(_namespaceManager.GetNamespacesInScope(XmlNamespaceScope.Local));
			}
			while (_namespaceManager.PopScope());
			while (stack.Count > 0)
			{
				writer.Write(value: true);
				IDictionary<string, string> dictionary = stack.Pop();
				writer.Write(dictionary.Count);
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					writer.Write(item.Key);
					writer.Write(item.Value);
				}
			}
			while (_namespaceManager.PopScope())
			{
			}
		}
		writer.Write(value: false);
	}

	internal static void Serialize(XmlNamespaceManager namespaceManager, EnhancedBinaryWriter writer)
	{
		Stack<IDictionary<string, string>> stack = new Stack<IDictionary<string, string>>();
		do
		{
			stack.Push(namespaceManager.GetNamespacesInScope(XmlNamespaceScope.Local));
		}
		while (namespaceManager.PopScope());
		while (stack.Count > 0)
		{
			writer.Write(value: true);
			IDictionary<string, string> dictionary = stack.Pop();
			writer.Write(dictionary.Count);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				writer.Write(item.Key);
				writer.Write(item.Value);
			}
		}
		writer.Write(value: false);
	}

	internal static void Deserialize(XmlNamespaceManager namespaceManager, EnhancedBinaryReader reader)
	{
		int num = 0;
		while (reader.ReadBoolean())
		{
			if (num != 0)
			{
				namespaceManager.PushScope();
			}
			num++;
			for (int num2 = reader.ReadInt32(); num2 > 0; num2--)
			{
				string prefix = reader.ReadString();
				string uri = reader.ReadString();
				namespaceManager.AddNamespace(prefix, uri);
			}
		}
	}
}
