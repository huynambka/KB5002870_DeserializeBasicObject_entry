using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.Internal;

public class DocIdUiSettings : IComparable
{
	internal const string PropSavedSettings = "docid_settings_ui";

	public string Prefix;

	public bool AssignmentEnabled;

	public DocIdUiSettings()
	{
	}

	public DocIdUiSettings(bool assignmentEnabled, string prefix)
	{
		AssignmentEnabled = assignmentEnabled;
		Prefix = prefix ?? string.Empty;
	}

	public static string Serialize(DocIdUiSettings uiSettings)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdUiSettings));
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		xmlSerializer.Serialize(stringWriter, uiSettings);
		return stringWriter.ToString();
	}

	public static DocIdUiSettings Deserialize(string s)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdUiSettings));
		using StringReader textReader = new StringReader(s);
		return (DocIdUiSettings)xmlSerializer.Deserialize(textReader);
	}

	internal void Save(SPSite site)
	{
		((StringDictionary)(object)site.RootWeb.Properties)["docid_settings_ui"] = Serialize(this);
		site.RootWeb.Properties.Update();
	}

	internal static DocIdUiSettings Load(SPSite site)
	{
		string text = site.RootWeb.AllProperties["docid_settings_ui"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Deserialize(text);
	}

	int IComparable.CompareTo(object obj)
	{
		return CompareTo(obj as DocIdUiSettings);
	}

	public int CompareTo(DocIdUiSettings other)
	{
		if ((object)other == null)
		{
			return -1;
		}
		return Math.Sign(Math.Sign(AssignmentEnabled.CompareTo(other.AssignmentEnabled)) * 2 + Math.Sign(string.Compare(Prefix, other.Prefix, StringComparison.Ordinal)));
	}

	public override bool Equals(object obj)
	{
		return CompareTo((DocIdUiSettings)obj) == 0;
	}

	public static bool operator ==(DocIdUiSettings s1, DocIdUiSettings s2)
	{
		return s1?.Equals(s2) ?? ((object)s2 == null);
	}

	public static bool operator !=(DocIdUiSettings s1, DocIdUiSettings s2)
	{
		if ((object)s1 == null)
		{
			return (object)s2 != null;
		}
		return !s1.Equals(s2);
	}

	public override int GetHashCode()
	{
		return Prefix.GetHashCode() ^ AssignmentEnabled.GetHashCode();
	}
}
