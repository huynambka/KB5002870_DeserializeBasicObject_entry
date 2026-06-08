using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Administration;

internal class SPPersistedObjectMetadata : IComparable<SPPersistedObjectMetadata>
{
	public Guid Id;

	public Guid Parent;

	public string Type;

	public string Name;

	public List<SPPersistedObjectMetadata> Dependants = new List<SPPersistedObjectMetadata>();

	public List<SPPersistedObjectMetadata> Dependencies = new List<SPPersistedObjectMetadata>();

	public FileInfo ConfigFile;

	public XmlDocument Config;

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Id.Equals((obj as SPPersistedObjectMetadata).Id);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} - {1} ({2})", new object[3] { Type, Name, Id });
	}

	int IComparable<SPPersistedObjectMetadata>.CompareTo(SPPersistedObjectMetadata node)
	{
		return Id.CompareTo(node.Id);
	}
}
