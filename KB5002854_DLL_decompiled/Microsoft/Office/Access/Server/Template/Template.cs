using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.Access.Server.Template;

internal sealed class Template
{
	private CultureInfo m_dataCulture;

	private CultureInfo m_collationCulture;

	private Dictionary<string, Table> m_tables;

	private Dictionary<Table, HashSet<Table>> m_lookupDependencies;

	private LinkedList<TextDatabaseObject> m_forms;

	private LinkedList<TextDatabaseObject> m_queries;

	private LinkedList<TextDatabaseObject> m_reports;

	private LinkedList<TextDatabaseObject> m_macros;

	private LinkedList<TextDatabaseObject> m_textObjects;

	private LinkedList<BinaryDatabaseObject> m_binaryObjects;

	private AccessServicesVersion m_accessServicesVersion;

	internal CultureInfo DataCulture
	{
		get
		{
			return m_dataCulture;
		}
		set
		{
			m_dataCulture = value;
		}
	}

	internal CultureInfo CollationCulture
	{
		get
		{
			return m_collationCulture;
		}
		set
		{
			m_collationCulture = value;
		}
	}

	internal Dictionary<string, Table> Tables => m_tables;

	internal IEnumerable<DatabaseObject> DatabaseObjects
	{
		get
		{
			foreach (TextDatabaseObject query in m_queries)
			{
				yield return query;
			}
			foreach (TextDatabaseObject form in m_forms)
			{
				yield return form;
			}
			foreach (TextDatabaseObject report in m_reports)
			{
				yield return report;
			}
			foreach (TextDatabaseObject macro in m_macros)
			{
				yield return macro;
			}
			foreach (TextDatabaseObject textObject in m_textObjects)
			{
				yield return textObject;
			}
			foreach (BinaryDatabaseObject binaryObject in m_binaryObjects)
			{
				yield return binaryObject;
			}
		}
	}

	internal AccessServicesVersion AccessServicesVersion
	{
		get
		{
			return m_accessServicesVersion;
		}
		set
		{
			m_accessServicesVersion = value;
		}
	}

	private Template()
	{
		m_tables = new Dictionary<string, Table>();
		m_lookupDependencies = new Dictionary<Table, HashSet<Table>>();
		m_forms = new LinkedList<TextDatabaseObject>();
		m_queries = new LinkedList<TextDatabaseObject>();
		m_reports = new LinkedList<TextDatabaseObject>();
		m_macros = new LinkedList<TextDatabaseObject>();
		m_textObjects = new LinkedList<TextDatabaseObject>();
		m_binaryObjects = new LinkedList<BinaryDatabaseObject>();
	}

	internal static Template ReadTemplate(Stream stream, string fileName, int maxBytesToRead)
	{
		Template template = new Template();
		TemplateFileReader templateFileReader = new TemplateFileReader(stream, fileName, template, maxBytesToRead);
		templateFileReader.Read();
		return template;
	}

	internal void AddTable(Table table)
	{
		m_tables.Add(table.Name, table);
	}

	internal void AddLookupDependency(Table child, Table parent)
	{
		if (!m_lookupDependencies.TryGetValue(child, out var value))
		{
			value = new HashSet<Table>();
			m_lookupDependencies.Add(child, value);
		}
		parent.HasChildTables = true;
		value.Add(parent);
	}

	internal void AddBinaryObject(BinaryDatabaseObject resource)
	{
		m_binaryObjects.AddLast(resource);
	}

	internal void AddServerObject(string name, AccessServerObjectType type, string content)
	{
		AddTextDatabaseObject(name, type, content, isServerObject: true);
	}

	internal void AddClientObject(string name, AccessServerObjectType type, string content)
	{
		AddTextDatabaseObject(name, type, content, isServerObject: false);
	}

	internal void AddTextDatabaseObject(string name, AccessServerObjectType type, string content, bool isServerObject)
	{
		TextDatabaseObject textDatabaseObject = new TextDatabaseObject(name, type, content, isServerObject);
		if (isServerObject)
		{
			switch (textDatabaseObject.Type)
			{
			case AccessServerObjectType.Query:
				m_queries.AddLast(textDatabaseObject);
				break;
			case AccessServerObjectType.Form:
				m_forms.AddLast(textDatabaseObject);
				break;
			case AccessServerObjectType.Report:
				m_reports.AddLast(textDatabaseObject);
				break;
			case AccessServerObjectType.Macro:
				m_macros.AddLast(textDatabaseObject);
				break;
			case AccessServerObjectType.DBProps:
				m_textObjects.AddLast(textDatabaseObject);
				break;
			}
		}
		else
		{
			m_textObjects.AddLast(textDatabaseObject);
		}
	}

	internal bool TryGetTableOrderingForSampleData(out IEnumerable<Table> ordering)
	{
		HashSet<Table> beingVisited = new HashSet<Table>();
		List<Table> list = new List<Table>();
		foreach (Table value in m_tables.Values)
		{
			if (!m_lookupDependencies.ContainsKey(value))
			{
				m_lookupDependencies.Add(value, null);
			}
		}
		foreach (KeyValuePair<Table, HashSet<Table>> lookupDependency in m_lookupDependencies)
		{
			if (!TryProcessLookupDependency(lookupDependency.Key, lookupDependency.Value, beingVisited, list))
			{
				ordering = null;
				return false;
			}
		}
		ordering = list;
		return true;
	}

	private bool TryProcessLookupDependency(Table node, HashSet<Table> dependencies, HashSet<Table> beingVisited, List<Table> sorted)
	{
		if (sorted.Contains(node))
		{
			return true;
		}
		if (!beingVisited.Add(node))
		{
			return false;
		}
		if (dependencies != null)
		{
			foreach (Table dependency in dependencies)
			{
				if (!TryProcessLookupDependency(dependency, m_lookupDependencies[dependency], beingVisited, sorted))
				{
					return false;
				}
			}
		}
		beingVisited.Remove(node);
		sorted.Add(node);
		return true;
	}
}
