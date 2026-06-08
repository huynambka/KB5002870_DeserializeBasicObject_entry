using System;

namespace Microsoft.Office.Access.Server.Template;

internal class TextDatabaseObject : DatabaseObject
{
	private string m_content;

	private bool m_isServerObject;

	internal TextDatabaseObject(string name, AccessServerObjectType type, string content, bool isServerObject)
		: base(name, type)
	{
		if (isServerObject)
		{
			CheckObjectType(type);
		}
		m_content = content;
		m_isServerObject = isServerObject;
	}

	internal override void Publish(MSysAso systemTable)
	{
		systemTable.AddItem(base.Name, base.Type, AccessServerObjectFlags.None, m_content, m_isServerObject);
	}

	private static void CheckObjectType(AccessServerObjectType type)
	{
		switch (type)
		{
		case AccessServerObjectType.Query:
		case AccessServerObjectType.Form:
		case AccessServerObjectType.Report:
		case AccessServerObjectType.Macro:
		case AccessServerObjectType.DBProps:
			return;
		}
		throw new ArgumentOutOfRangeException("type");
	}
}
