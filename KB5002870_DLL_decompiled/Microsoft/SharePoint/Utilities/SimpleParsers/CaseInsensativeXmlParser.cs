using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Utilities.SimpleParsers;

internal class CaseInsensativeXmlParser : IDisposable
{
	protected Dictionary<string, string> attributes;

	protected XmlTextReader xmlReader;

	protected string name;

	protected string fileName;

	internal string Location => "File:" + fileName + ",Line:" + xmlReader.LineNumber + ",Column:" + xmlReader.LinePosition;

	internal string Name => name;

	internal string this[string index]
	{
		get
		{
			string key = index.ToLower();
			if (attributes.ContainsKey(key))
			{
				return attributes[key];
			}
			throw new IndexOutOfRangeException("XmlParser does not have an attribute:" + index);
		}
		set
		{
			attributes[index.ToLower()] = value;
		}
	}

	internal CaseInsensativeXmlParser()
	{
		attributes = new Dictionary<string, string>();
		name = "";
	}

	public void Dispose()
	{
		if (xmlReader != null)
		{
			xmlReader.Close();
			xmlReader = null;
		}
		GC.SuppressFinalize(this);
	}

	internal void Init(string templateFileName)
	{
		fileName = templateFileName;
		xmlReader = new XmlTextReader(templateFileName);
		xmlReader.DtdProcessing = DtdProcessing.Prohibit;
	}

	internal bool LoadNextNode()
	{
		return LoadNextNode("");
	}

	internal bool LoadNextNode(string nodeName)
	{
		if (xmlReader == null)
		{
			throw new Exception("CaseInsensativeXmlParser not Initialized");
		}
		bool flag = false;
		while (!flag)
		{
			xmlReader.Read();
			if (xmlReader.EOF)
			{
				return false;
			}
			XmlNodeType nodeType = xmlReader.NodeType;
			if (nodeType != XmlNodeType.Element || (!(nodeName == "") && !(xmlReader.Name.ToLower() == nodeName.ToLower())))
			{
				continue;
			}
			name = xmlReader.Name.ToLower();
			attributes.Clear();
			if (xmlReader.HasAttributes)
			{
				for (int i = 0; i < xmlReader.AttributeCount; i++)
				{
					xmlReader.MoveToAttribute(i);
					attributes[xmlReader.Name.ToLower()] = xmlReader.Value;
				}
			}
			flag = true;
		}
		return flag;
	}

	internal void Clear()
	{
		attributes.Clear();
		xmlReader = null;
		name = "";
	}
}
