using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.Web.CommandUI;

public abstract class CUIDataSource
{
	private XmlDocument _document;

	private RibbonDocument _resultDocument;

	private UIQuery _currentQuery;

	private XmlNamespaceManager _nsm;

	protected XmlDocument Document
	{
		get
		{
			return _document;
		}
		set
		{
			_document = value;
		}
	}

	protected RibbonDocument ResultDocument
	{
		get
		{
			return _resultDocument;
		}
		set
		{
			_resultDocument = value;
		}
	}

	protected virtual UIQuery CurrentQuery => _currentQuery;

	protected internal abstract string XmlNamespace { get; }

	protected internal XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (_nsm == null)
			{
				_nsm = new XmlNamespaceManager(Document.NameTable);
				_nsm.AddNamespace("spui", XmlNamespace);
			}
			return _nsm;
		}
	}

	public void RunQuery(UIQuery query)
	{
		_currentQuery = query;
		Init();
		EnsureDocument();
		ResultDocument = new RibbonDocument();
		ApplyExtensions();
		AddNeededTemplates();
	}

	public void WriteResult(TextWriter writer)
	{
		WriteResultDocument(writer);
	}

	public RibbonDocument GetResultDocument()
	{
		return ResultDocument;
	}

	protected abstract void Init();

	protected abstract void EnsureDocument();

	protected virtual void ApplyExtensions()
	{
	}

	protected virtual void WriteResultDocument(TextWriter writer)
	{
		if (CurrentQuery != null && ResultDocument != null)
		{
			if (CurrentQuery.ResultFormat == UIQueryResultFormat.JSON)
			{
				XMLToJSONConverter.WriteNode(ResultDocument.DocumentElement, writer);
			}
			else
			{
				ResultDocument.Save(writer);
			}
		}
	}

	protected void HandleRibbonTabQuery(string id, bool includeTabSiblings)
	{
		ResultDocument = new RibbonDocument();
		new Hashtable();
		DataNode dataNode = new DataNode(Document.SelectSingleNode("/spui:CommandUI", NamespaceManager));
		DataNode dataNode2 = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Ribbon", NamespaceManager));
		DataNode ribbonNode = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Templates", NamespaceManager));
		DataNode dataNode3 = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:Tabs", NamespaceManager));
		DataNode dataNode4 = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs", NamespaceManager));
		dataNode.AppendChild(dataNode2, bClone: false);
		dataNode2.AppendChild(dataNode3, bClone: false);
		dataNode2.AppendChild(dataNode4, bClone: false);
		dataNode.AppendChild(ribbonNode, bClone: false);
		RibbonNodeList ribbonNodeList = ((!includeTabSiblings && id != null) ? RibbonNodeList.CreateList(Document.SelectNodes("/spui:CommandUI/spui:Ribbon/spui:Tabs/spui:Tab[@Id='" + id + "']", NamespaceManager)) : RibbonNodeList.CreateList(Document.SelectNodes("/spui:CommandUI/spui:Ribbon/spui:Tabs/*", NamespaceManager)));
		RibbonNodeList ribbonNodeList2 = null;
		if (includeTabSiblings || id == null || ribbonNodeList.Count == 0)
		{
			ribbonNodeList2 = RibbonNodeList.CreateList(Document.SelectNodes("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs/*", NamespaceManager));
		}
		foreach (DataNode item in ribbonNodeList)
		{
			string value = item.Attributes["Id"].Value;
			bool bClone = value == id;
			dataNode3.AppendChild(item, bClone);
		}
		if (ribbonNodeList2 != null)
		{
			foreach (DataNode item2 in ribbonNodeList2)
			{
				DataNode dataNode5 = null;
				foreach (DataNode childNode in item2.ChildNodes)
				{
					string value2 = childNode.Attributes["Id"].Value;
					bool flag = id != null && value2 == id;
					if (includeTabSiblings || flag)
					{
						DataNode ribbonNode2 = childNode;
						if (dataNode5 == null)
						{
							dataNode5 = item2;
						}
						dataNode5.AppendChild(ribbonNode2, flag);
					}
				}
				if (dataNode5 != null)
				{
					dataNode4.AppendChild(dataNode5, bClone: true);
				}
			}
		}
		ResultDocument.AppendChild(dataNode, bClone: true);
	}

	protected void AddNeededTemplates()
	{
		Hashtable hashtable = new Hashtable();
		DataNode dataNode = ResultDocument.SelectSingleNode("/spui:CommandUI/spui:Templates");
		if (dataNode == null || dataNode.Node == null)
		{
			return;
		}
		DataNode dataNode2 = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Templates/spui:RibbonTemplates", NamespaceManager));
		dataNode.AppendChild(dataNode2, bClone: false);
		GetTemplatesUsedByTabGroups(hashtable, ResultDocument.SelectNodes("/spui:CommandUI/spui:Ribbon/spui:Tabs/spui:Tab[@Id='" + CurrentQuery.Id + "']/spui:Groups/spui:Group"));
		GetTemplatesUsedByTabGroups(hashtable, ResultDocument.SelectNodes("/spui:CommandUI/spui:Ribbon/spui:ContextualTabs/spui:ContextualGroup/spui:Tab[@Id='" + CurrentQuery.Id + "']/spui:Groups/spui:Group"));
		if (_currentQuery.ForcedTemplateIncludes != null)
		{
			foreach (string forcedTemplateInclude in _currentQuery.ForcedTemplateIncludes)
			{
				hashtable[forcedTemplateInclude] = forcedTemplateInclude;
			}
		}
		foreach (string key in hashtable.Keys)
		{
			DataNode dataNode3 = new DataNode(Document.SelectSingleNode("/spui:CommandUI/spui:Templates/spui:RibbonTemplates/spui:GroupTemplate[@Id='" + key + "']", NamespaceManager));
			if (dataNode3 == null || dataNode3.Node == null)
			{
				dataNode3 = GetTemplateExtension(key);
			}
			if (dataNode3 != null && dataNode3.Node != null)
			{
				dataNode2.AppendChild(dataNode3, bClone: true);
			}
		}
	}

	protected virtual DataNode GetTemplateExtension(string templateId)
	{
		return null;
	}

	protected void GetTemplatesUsedByTabGroups(Hashtable templates, RibbonNodeList xnlGroups)
	{
		if (xnlGroups == null)
		{
			return;
		}
		foreach (DataNode xnlGroup in xnlGroups)
		{
			XmlAttribute xmlAttribute = xnlGroup.Attributes["Template"];
			if (xmlAttribute != null)
			{
				templates[xmlAttribute.Value] = xmlAttribute.Value;
			}
		}
	}

	protected void HandleRootQuery(string id)
	{
		ResultDocument = new RibbonDocument();
		DataNode ribbonNode = new DataNode(Document.SelectSingleNode("/spui:CommandUI/*[@Id='" + id + "']", NamespaceManager));
		ResultDocument.AppendChild(ribbonNode, bClone: true);
	}

	protected void HandleAllQuery()
	{
		ResultDocument = new RibbonDocument();
		ResultDocument.AppendChild(new DataNode(Document.DocumentElement), bClone: true);
	}

	internal static DataNode ApplyDataNodeExtensions(DataNode xn, RibbonDocument resultDocument, Hashtable extensions, IComparer comparer)
	{
		string text = null;
		if (xn.Attributes != null && xn.Attributes["Id"] != null)
		{
			text = xn.Attributes["Id"].Value;
		}
		XmlNode xmlNode = null;
		if (text != null && extensions.ContainsKey(text))
		{
			ArrayList arrayList = (ArrayList)extensions[text];
			if (arrayList != null)
			{
				int num = int.MaxValue;
				foreach (XmlNode item in arrayList)
				{
					if (item == null)
					{
						return null;
					}
					XmlAttribute xmlAttribute = item.Attributes["Sequence"];
					if (xmlAttribute == null)
					{
						continue;
					}
					string value = xmlAttribute.Value;
					if (value == null || !int.TryParse(value, out var result))
					{
						if (xmlNode == null)
						{
							xmlNode = item;
						}
					}
					else if (result < num)
					{
						xmlNode = item;
						num = result;
					}
				}
				if (xmlNode != null)
				{
					xn = new DataNode(xmlNode);
				}
			}
		}
		ArrayList arrayList2 = null;
		if (text != null)
		{
			arrayList2 = (ArrayList)extensions[text + "._children"];
		}
		ArrayList arrayList3 = new ArrayList();
		foreach (DataNode childNode in xn.ChildNodes)
		{
			arrayList3.Add(childNode);
		}
		if (arrayList2 != null)
		{
			foreach (XmlNode item2 in arrayList2)
			{
				arrayList3.Add(new DataNode(item2, bClone: true));
			}
		}
		bool flag = false;
		ArrayList arrayList4 = new ArrayList();
		foreach (DataNode item3 in arrayList3)
		{
			DataNode dataNode2 = ApplyDataNodeExtensions(item3, resultDocument, extensions, comparer);
			if (dataNode2 != item3)
			{
				flag = true;
			}
			if (dataNode2 != null && dataNode2.Node != null)
			{
				arrayList4.Add(dataNode2);
			}
		}
		DataNode dataNode3 = xn;
		if (arrayList2 != null || flag)
		{
			RemoveChildNodes(dataNode3);
			arrayList4.Sort(comparer);
			foreach (DataNode item4 in arrayList4)
			{
				dataNode3.AppendChild(item4, bClone: true);
			}
		}
		return dataNode3;
	}

	private static void RemoveChildNodes(DataNode xn)
	{
		ArrayList arrayList = new ArrayList();
		foreach (DataNode childNode in xn.ChildNodes)
		{
			arrayList.Add(childNode);
		}
		foreach (DataNode item in arrayList)
		{
			xn.RemoveChild(item);
		}
	}
}
