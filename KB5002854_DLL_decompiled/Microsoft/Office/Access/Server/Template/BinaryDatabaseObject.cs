using System;

namespace Microsoft.Office.Access.Server.Template;

internal class BinaryDatabaseObject : DatabaseObject
{
	private string m_fileName;

	private byte[] m_content;

	internal BinaryDatabaseObject(string objectName, string fileName, AccessServerObjectType type, byte[] content)
		: base(objectName, type)
	{
		CheckObjectType(type);
		m_fileName = fileName;
		m_content = content;
	}

	internal override void Publish(MSysAso systemTable)
	{
		systemTable.AddItem(base.Name, m_fileName, base.Type, m_content);
	}

	private static void CheckObjectType(AccessServerObjectType type)
	{
		switch (type)
		{
		case AccessServerObjectType.Image:
		case AccessServerObjectType.Theme:
		case AccessServerObjectType.Cluster:
			return;
		}
		throw new ArgumentOutOfRangeException("type");
	}
}
