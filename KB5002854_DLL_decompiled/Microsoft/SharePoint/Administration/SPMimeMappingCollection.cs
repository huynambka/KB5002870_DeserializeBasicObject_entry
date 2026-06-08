using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMimeMappingCollection : IEnumerable<SPMimeMapping>, IEnumerable
{
	private Dictionary<SPMimeMappingKey, string> m_dictionary;

	private bool m_readOnly;

	internal static Dictionary<SPMimeMappingKey, string> GetDefaultMimeMappings()
	{
		Dictionary<SPMimeMappingKey, string> dictionary = new Dictionary<SPMimeMappingKey, string>();
		SPMimeMappingCollection sPMimeMappingCollection = new SPMimeMappingCollection(dictionary, readOnly: false);
		sPMimeMappingCollection.Add("xml", "InfoPath.Document", "application/ms-infopath.xml");
		sPMimeMappingCollection.Add("xml", "InfoPath.Document.2", "application/ms-infopath.xml");
		sPMimeMappingCollection.Add("xml", "InfoPath.Document.3", "application/ms-infopath.xml");
		sPMimeMappingCollection.Add("xml", "InfoPath.Document.4", "application/ms-infopath.xml");
		return dictionary;
	}

	internal SPMimeMappingCollection(Dictionary<SPMimeMappingKey, string> dictionary, bool readOnly)
	{
		m_dictionary = dictionary;
		m_readOnly = readOnly;
	}

	public void Add(string extension, string progId, string mimeType)
	{
		if (extension == null)
		{
			throw SPUtility.GetStandardArgumentNullException("extension");
		}
		if (progId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("progId");
		}
		if (mimeType == null)
		{
			throw SPUtility.GetStandardArgumentNullException("mimeType");
		}
		if (string.IsNullOrEmpty(extension) || extension.IndexOf('.') >= 0)
		{
			throw SPUtility.GetStandardArgumentException("extension");
		}
		if (string.IsNullOrEmpty(progId))
		{
			throw SPUtility.GetStandardArgumentException("progId");
		}
		if (!SPMimeTypeSet.IsValidMimeType(mimeType))
		{
			throw SPUtility.GetStandardArgumentException("mimeType");
		}
		if (m_readOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPMimeMappingKey key = new SPMimeMappingKey(extension, progId);
		m_dictionary.Add(key, mimeType);
	}

	public bool Remove(string extension, string progId)
	{
		if (extension == null)
		{
			throw SPUtility.GetStandardArgumentNullException("extension");
		}
		if (progId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("progId");
		}
		if (m_readOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPMimeMappingKey key = new SPMimeMappingKey(extension, progId);
		return m_dictionary.Remove(key);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPMimeMapping> IEnumerable<SPMimeMapping>.GetEnumerator()
	{
		IEnumerable<SPMimeMapping> mimeMappingEnumerable = GetMimeMappingEnumerable();
		return mimeMappingEnumerable.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		IEnumerable<SPMimeMapping> mimeMappingEnumerable = GetMimeMappingEnumerable();
		return mimeMappingEnumerable.GetEnumerator();
	}

	internal string Lookup(string extension, string progId)
	{
		string value = null;
		SPMimeMappingKey key = new SPMimeMappingKey(extension, progId);
		if (m_dictionary.TryGetValue(key, out value))
		{
			return value;
		}
		return null;
	}

	private IEnumerable<SPMimeMapping> GetMimeMappingEnumerable()
	{
		foreach (KeyValuePair<SPMimeMappingKey, string> kvp in m_dictionary)
		{
			KeyValuePair<SPMimeMappingKey, string> keyValuePair = kvp;
			SPMimeMappingKey key = keyValuePair.Key;
			KeyValuePair<SPMimeMappingKey, string> keyValuePair2 = kvp;
			yield return new SPMimeMapping(key, keyValuePair2.Value);
		}
	}
}
