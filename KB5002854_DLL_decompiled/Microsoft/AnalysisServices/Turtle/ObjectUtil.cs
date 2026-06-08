using System;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public static class ObjectUtil
{
	private enum ParseResult
	{
		Error,
		ObjectNotFound,
		Success
	}

	public static int AllObjectCount = 40;

	public static int LogicalObjectCount = 27;

	public static MetadataObject ParseObjectReference(string objectRef, Model model)
	{
		if (string.IsNullOrEmpty(objectRef))
		{
			throw new OopsException("Empty object reference");
		}
		MetadataObject obj;
		return TryParseObjectReference(objectRef, model, out obj) switch
		{
			ParseResult.Error => throw new OopsException("Invalid object reference '{0}'", objectRef), 
			ParseResult.ObjectNotFound => throw new OopsException("Could not find the object by its reference '{0}'", objectRef), 
			ParseResult.Success => obj, 
			_ => throw new OopsException(), 
		};
	}

	private static ParseResult TryParseObjectReference(string objectRef, Model model, out MetadataObject obj)
	{
		obj = null;
		XDocument xDocument = XDocument.Parse(objectRef);
		XElement root = xDocument.Root;
		if (root.Name != "Object")
		{
			return ParseResult.Error;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		string text7 = null;
		bool flag = false;
		foreach (XElement item in root.Elements())
		{
			switch (item.Name.LocalName)
			{
			case "Database":
				if (text != null)
				{
					return ParseResult.Error;
				}
				text = item.Value;
				if (string.IsNullOrEmpty(text))
				{
					return ParseResult.Error;
				}
				break;
			case "Model":
				if (text2 != null)
				{
					return ParseResult.Error;
				}
				text2 = item.Value;
				if (string.IsNullOrEmpty(text2))
				{
					return ParseResult.Error;
				}
				break;
			case "Table":
				if (text3 != null)
				{
					return ParseResult.Error;
				}
				text3 = item.Value;
				if (string.IsNullOrEmpty(text3))
				{
					return ParseResult.Error;
				}
				break;
			case "Partition":
				if (text5 != null)
				{
					return ParseResult.Error;
				}
				text5 = item.Value;
				if (string.IsNullOrEmpty(text5))
				{
					return ParseResult.Error;
				}
				break;
			case "Hierarchy":
				if (text7 != null)
				{
					return ParseResult.Error;
				}
				text7 = item.Value;
				if (string.IsNullOrEmpty(text7))
				{
					return ParseResult.Error;
				}
				break;
			case "Column":
				if (text6 != null)
				{
					return ParseResult.Error;
				}
				text6 = item.Value;
				if (string.IsNullOrEmpty(text6))
				{
					return ParseResult.Error;
				}
				break;
			case "Relationship":
				if (text4 != null)
				{
					return ParseResult.Error;
				}
				text4 = item.Value;
				if (string.IsNullOrEmpty(text4))
				{
					return ParseResult.Error;
				}
				break;
			case "AttributeHierarchy":
				if (flag || !string.IsNullOrEmpty(item.Value))
				{
					return ParseResult.Error;
				}
				flag = true;
				break;
			default:
				return ParseResult.Error;
			}
		}
		StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
		if (!invariantCultureIgnoreCase.Equals(text, model.Database.Name))
		{
			return ParseResult.ObjectNotFound;
		}
		if (text2 != null && !invariantCultureIgnoreCase.Equals(text2, model.Name))
		{
			return ParseResult.ObjectNotFound;
		}
		if (flag)
		{
			if (text6 == null || text3 == null)
			{
				return ParseResult.Error;
			}
			if (text5 != null || text4 != null || text7 != null)
			{
				return ParseResult.Error;
			}
			Table table = model.Tables.Find(text3);
			if (table == null)
			{
				return ParseResult.ObjectNotFound;
			}
			Column column = table.Columns.Find(text6);
			if (column == null)
			{
				return ParseResult.ObjectNotFound;
			}
			if (column.AttributeHierarchy == null)
			{
				return ParseResult.ObjectNotFound;
			}
			obj = column.AttributeHierarchy;
			return ParseResult.Success;
		}
		if (text6 != null)
		{
			if (text3 == null)
			{
				return ParseResult.Error;
			}
			if (text5 != null || text4 != null || text7 != null)
			{
				return ParseResult.Error;
			}
			Table table2 = model.Tables.Find(text3);
			if (table2 == null)
			{
				return ParseResult.ObjectNotFound;
			}
			Column column2 = table2.Columns.Find(text6);
			if (column2 == null)
			{
				return ParseResult.ObjectNotFound;
			}
			obj = column2;
			return ParseResult.Success;
		}
		if (text5 != null)
		{
			if (text3 == null)
			{
				return ParseResult.Error;
			}
			if (text4 != null || text7 != null)
			{
				return ParseResult.Error;
			}
			Table table3 = model.Tables.Find(text3);
			if (table3 == null)
			{
				return ParseResult.ObjectNotFound;
			}
			Partition partition = table3.Partitions.Find(text5);
			if (partition == null)
			{
				return ParseResult.ObjectNotFound;
			}
			obj = partition;
			return ParseResult.Success;
		}
		if (text7 != null)
		{
			if (text3 == null)
			{
				return ParseResult.Error;
			}
			if (text4 != null)
			{
				return ParseResult.Error;
			}
			Table table4 = model.Tables.Find(text3);
			if (table4 == null)
			{
				return ParseResult.ObjectNotFound;
			}
			Hierarchy hierarchy = table4.Hierarchies.Find(text7);
			if (hierarchy == null)
			{
				return ParseResult.ObjectNotFound;
			}
			obj = hierarchy;
			return ParseResult.Success;
		}
		if (text4 != null)
		{
			if (text3 != null)
			{
				return ParseResult.Error;
			}
			Relationship relationship = model.Relationships.Find(text4);
			if (relationship == null)
			{
				return ParseResult.ObjectNotFound;
			}
			obj = relationship;
			return ParseResult.Success;
		}
		if (text2 != null)
		{
			if (text3 != null)
			{
				return ParseResult.Error;
			}
			obj = model;
			return ParseResult.Success;
		}
		return ParseResult.Success;
	}
}
