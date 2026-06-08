using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPrefixCollection : SPBaseCollection, IEnumerable<SPPrefix>, IEnumerable
{
	private class SPPrefixComparer : IComparer<string>
	{
		public int Compare(string a, string b)
		{
			if (b.Length > a.Length)
			{
				return 1;
			}
			return -1;
		}

		public bool Equals(string a, string b)
		{
			return false;
		}

		public int GetHashCode(string s)
		{
			return s.Length;
		}
	}

	[Persisted]
	private List<SPPrefix> m_Prefixes;

	[Persisted]
	private bool m_HostHeaderPrefixCollection;

	private SPPrefix[] m_SortedPrefixes;

	private Dictionary<string, SPPrefixType> m_PrefixHash;

	public SPPrefix this[int i] => m_Prefixes[i];

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Prefixes.Count;
		}
	}

	internal override bool IsDirty => false;

	private SPPrefix[] SortedPrefixes
	{
		get
		{
			if (m_SortedPrefixes == null)
			{
				int count = m_Prefixes.Count;
				SortedList<string, SPPrefix> sortedList = new SortedList<string, SPPrefix>(count, new SPPrefixComparer());
				SPPrefix[] array = new SPPrefix[count];
				foreach (SPPrefix prefix in m_Prefixes)
				{
					sortedList.Add(prefix.Name, prefix);
				}
				sortedList.Values.CopyTo(array, 0);
				m_SortedPrefixes = array;
			}
			return m_SortedPrefixes;
		}
	}

	private Dictionary<string, SPPrefixType> PrefixHash
	{
		get
		{
			Dictionary<string, SPPrefixType> dictionary = m_PrefixHash;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, SPPrefixType>(StringComparer.InvariantCultureIgnoreCase);
				foreach (SPPrefix prefix in m_Prefixes)
				{
					dictionary[prefix.Name] = prefix.PrefixType;
				}
				m_PrefixHash = dictionary;
			}
			return dictionary;
		}
	}

	public SPPrefixCollection()
	{
	}

	internal SPPrefixCollection(SPWebApplication containingObject)
	{
		m_ContainingObject = containingObject;
		m_Prefixes = new List<SPPrefix>();
		AddInternal("", SPPrefixType.ExplicitInclusion);
		AddInternal(SPResource.GetString("DefaultInclusionName"), SPPrefixType.WildcardInclusion);
		if (containingObject.Farm.InitializationSettings.IsEnabled)
		{
			string[] array = containingObject.Farm.InitializationSettings.GetValueOrDefault("DefaultWebApplicationManagedPaths", string.Empty).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			int num;
			for (num = 0; num < array.Length; num++)
			{
				AddInternal(array[num], (SPPrefixType)Enum.Parse(typeof(SPPrefixType), array[++num]));
			}
		}
		if (!SPFarm.IsSPO && containingObject.SelfServiceCreationManagedPath == null)
		{
			containingObject.SelfServiceCreationManagedPath = SPResource.GetString("DefaultInclusionName");
		}
	}

	internal SPPrefixCollection(SPWebService containingObject)
	{
		m_ContainingObject = containingObject;
		m_Prefixes = new List<SPPrefix>(2);
		AddInternal("", SPPrefixType.ExplicitInclusion);
		AddInternal(SPResource.GetString("DefaultInclusionName"), SPPrefixType.WildcardInclusion);
		m_HostHeaderPrefixCollection = true;
		if (containingObject.Farm.InitializationSettings.IsEnabled)
		{
			string[] array = containingObject.Farm.InitializationSettings.GetValueOrDefault("DefaultContentServiceManagedPaths", string.Empty).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			int num;
			for (num = 0; num < array.Length; num++)
			{
				AddInternal(array[num], (SPPrefixType)Enum.Parse(typeof(SPPrefixType), array[++num]));
			}
		}
		if (SPFarm.IsSPO)
		{
			return;
		}
		foreach (SPWebApplication webApplication in containingObject.WebApplications)
		{
			if (webApplication.SelfServiceCreationManagedPath == null)
			{
				webApplication.SelfServiceCreationManagedPath = SPResource.GetString("DefaultInclusionName");
			}
		}
	}

	public SPPrefix Add(string strPrefix, SPPrefixType type)
	{
		SPPrefix result = AddInternal(strPrefix, type);
		if (type != SPPrefixType.Exclusion)
		{
			UpdateParent();
		}
		return result;
	}

	public bool Contains(string strPrefix)
	{
		if (strPrefix == null)
		{
			return false;
		}
		strPrefix = NormalizePrefixName(strPrefix);
		return PrefixHash.ContainsKey(strPrefix);
	}

	public SPPrefix Lookup(string strPrefix)
	{
		string key = NormalizePrefixName(strPrefix);
		try
		{
			SPPrefixType type = PrefixHash[key];
			return new SPPrefix(strPrefix, type);
		}
		catch
		{
		}
		return null;
	}

	public void Delete(string strPrefix)
	{
		bool flag = false;
		strPrefix = NormalizePrefixName(strPrefix);
		if (m_HostHeaderPrefixCollection && string.Compare(strPrefix, string.Empty, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("CantRemoveRootFromHostHeaderPrefixes"));
		}
		for (int i = 0; i < m_Prefixes.Count; i++)
		{
			SPPrefix sPPrefix = m_Prefixes[i];
			if (string.Compare(sPPrefix.Name, strPrefix, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
				ULS.SendTraceTag(929445752u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing the {0} site prefix with the path {1} from the {2}.", sPPrefix.PrefixType.ToString(), strPrefix, (sPWebApplication != null) ? ("web application " + sPWebApplication.Name) : "global host header prefix collection");
				m_Prefixes.RemoveAt(i);
				UpdateParent();
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public void Delete(string[] strPrefixes)
	{
		for (int i = 0; i < strPrefixes.Length; i++)
		{
			strPrefixes[i] = NormalizePrefixName(strPrefixes[i]);
			if (m_HostHeaderPrefixCollection && string.Compare(strPrefixes[i], string.Empty, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("CantRemoveRootFromHostHeaderPrefixes"));
			}
		}
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(strPrefixes);
		List<SPPrefix> list = new List<SPPrefix>();
		foreach (SPPrefix prefix in m_Prefixes)
		{
			if (!stringCollection.Contains(prefix.Name))
			{
				list.Add(prefix);
			}
		}
		m_Prefixes = list;
		UpdateParent();
	}

	internal SPPrefixType GetPrefixType(string prefix)
	{
		if (!Contains(prefix))
		{
			throw new ArgumentOutOfRangeException();
		}
		return PrefixHash[prefix];
	}

	internal SPPrefix AddInternal(string strPrefix, SPPrefixType type)
	{
		SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
		ULS.SendTraceTag(929445753u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding a new {0} site prefix with the path {1} to the {2}.", type.ToString(), strPrefix, (sPWebApplication != null) ? ("web application " + sPWebApplication.Name) : "global host header prefix collection");
		string text = strPrefix;
		int num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(strPrefix, allowPoundPercent: false);
		if (num >= 0)
		{
			throw new ArgumentException(SPResource.GetString("PrefixContainsIllegalChar", text, strPrefix[num]));
		}
		strPrefix = NormalizePrefixName(strPrefix);
		if (strPrefix.Length > 55)
		{
			throw new ArgumentException(SPResource.GetString("PrefixLengthTooLong", text));
		}
		if (type == SPPrefixType.WildcardInclusion && SPGlobal.ContainReservedWebNames(strPrefix, bCreate: true))
		{
			throw new ArgumentException(SPResource.GetString("ContainsReservedName", text));
		}
		if (Contains(strPrefix))
		{
			throw new ArgumentException(SPResource.GetString("CantAddDuplicatedPrefix", text));
		}
		SPPrefix sPPrefix = new SPPrefix(strPrefix, type);
		if (type != SPPrefixType.Exclusion)
		{
			m_Prefixes.Add(sPPrefix);
			m_PrefixHash[strPrefix] = type;
		}
		return sPPrefix;
	}

	private string NormalizePrefixName(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		return str.ToLower(CultureInfo.InvariantCulture).Trim(' ', '*', '/');
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	protected internal override void UpdateParent()
	{
		base.UpdateParent();
		m_SortedPrefixes = null;
		m_PrefixHash = null;
	}

	internal bool ContainsWildCardInclusion(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		string text = NormalizePrefixName(url);
		SPPrefix[] sortedPrefixes = SortedPrefixes;
		foreach (SPPrefix sPPrefix in sortedPrefixes)
		{
			if (sPPrefix.PrefixType == SPPrefixType.WildcardInclusion && text.Equals(sPPrefix.Name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	internal string FindSiteRoot(string serverRelativeRequestPath)
	{
		SPPrefix matchedPrefix = null;
		return FindSiteRoot(serverRelativeRequestPath, out matchedPrefix);
	}

	public string FindSiteRoot(string serverRelativeRequestPath, out SPPrefix matchedPrefix)
	{
		matchedPrefix = null;
		string text = null;
		string text2 = serverRelativeRequestPath.TrimStart('/');
		SPPrefix[] sortedPrefixes = SortedPrefixes;
		SPPrefix[] array = sortedPrefixes;
		foreach (SPPrefix sPPrefix in array)
		{
			if (!SPUtilityInternal.StsStartsWith(text2, sPPrefix.Name))
			{
				continue;
			}
			int length = sPPrefix.Name.Length;
			int num = length + 1;
			switch (sPPrefix.PrefixType)
			{
			case SPPrefixType.ExplicitInclusion:
				if ((serverRelativeRequestPath.Length < num + 1 || serverRelativeRequestPath[num] != '/') && length != 0)
				{
					text2 = text2.TrimEnd('/');
					if (!string.Equals(text2, sPPrefix.Name, StringComparison.CurrentCultureIgnoreCase))
					{
						break;
					}
				}
				if (serverRelativeRequestPath.Length > length)
				{
					text = serverRelativeRequestPath.Substring(0, length + 1);
					text = text.Trim();
					if (text.Length > 1)
					{
						text = text.TrimEnd('/');
					}
				}
				matchedPrefix = sPPrefix;
				return text;
			case SPPrefixType.WildcardInclusion:
				if ((serverRelativeRequestPath.Length > num + 1 && serverRelativeRequestPath[num] == '/') || (string.IsNullOrEmpty(sPPrefix.Name) && serverRelativeRequestPath.Length != 1))
				{
					int num2 = serverRelativeRequestPath.IndexOf('/', num + 1);
					text = ((num2 >= 0) ? serverRelativeRequestPath.Substring(0, num2) : serverRelativeRequestPath);
					matchedPrefix = sPPrefix;
					return text;
				}
				break;
			}
		}
		return null;
	}

	internal string ToXmlString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.CurrentCulture));
		StringBuilder stringBuilder2 = new StringBuilder();
		XmlTextWriter xmlTextWriter2 = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.CurrentCulture));
		xmlTextWriter.WriteStartElement("inclusions");
		xmlTextWriter2.WriteStartElement("exclusions");
		foreach (SPPrefix prefix in m_Prefixes)
		{
			switch (prefix.PrefixType)
			{
			case SPPrefixType.Exclusion:
				xmlTextWriter2.WriteElementString("exclusion", "/" + prefix.Name);
				break;
			case SPPrefixType.ExplicitInclusion:
				xmlTextWriter.WriteElementString("inclusion", "/" + prefix.Name);
				break;
			case SPPrefixType.WildcardInclusion:
			{
				string value = ((!string.IsNullOrEmpty(prefix.Name)) ? ("/" + prefix.Name + "/*") : "/*");
				xmlTextWriter.WriteElementString("inclusion", value);
				break;
			}
			}
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter2.WriteEndElement();
		xmlTextWriter.Close();
		xmlTextWriter2.Close();
		return "<filter>" + stringBuilder.ToString() + stringBuilder2.ToString() + "</filter>";
	}

	IEnumerator<SPPrefix> IEnumerable<SPPrefix>.GetEnumerator()
	{
		return GetTypedEnumerator<SPPrefix>();
	}
}
