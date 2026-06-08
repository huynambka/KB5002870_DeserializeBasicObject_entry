using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCopyDestinationCollection : SPBaseCollection
{
	private const string URL = "Url";

	private const string ID = "Id";

	private const string TYPE = "Type";

	private const string COMMENT = "Comment";

	private const string CREATED_BY = "CreatedBy";

	private const string MODIFIED_BY = "ModifiedBy";

	private const string COPY_DESTINATION = "CopyDestination";

	private const string COPY_DESTINATIONS = "CopyDestinations";

	private const string UPDATE = "Update";

	private const string NO_UPDATE = "NoUpdate";

	private const string IGNORE = "Ignore";

	private SPListItem m_item;

	private SPFile m_file;

	private bool m_dirty;

	private uint m_version;

	private ArrayList m_locs;

	public SPCopyDestination this[int index]
	{
		get
		{
			if (index >= m_locs.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (SPCopyDestination)m_locs[index];
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_locs.Count;
		}
	}

	internal uint CountUpdateDests
	{
		get
		{
			uint num = 0u;
			foreach (SPCopyDestination loc in m_locs)
			{
				if (loc.Type == SPCopyDestinationType.Update)
				{
					num++;
				}
			}
			return num;
		}
	}

	internal override bool IsDirty => m_dirty;

	internal SPListItem ParentListItem => m_item;

	internal SPCopyDestinationCollection(SPListItem item)
	{
		Init(item);
	}

	private void Init(SPListItem item)
	{
		m_file = item.File;
		if (m_file == null || !m_file.Exists)
		{
			throw new ArgumentException();
		}
		m_item = item;
		m_dirty = false;
		m_locs = new ArrayList();
		SPWeb parentWeb = m_item.ListItems.List.ParentWeb;
		SPRequest request = parentWeb.Request;
		string versionIndependentProp = request.GetVersionIndependentProp(parentWeb.Url, m_item.ListItems.List.InternalName, m_file.ServerRelativeUrl, "vti_copydestinations", out m_version);
		UnpackDests(versionIndependentProp);
	}

	internal uint Update()
	{
		SPWeb parentWeb = m_item.ListItems.List.ParentWeb;
		SPRequest request = parentWeb.Request;
		if (IsDirty)
		{
			string[] array = new string[2];
			string[] array2 = new string[2];
			array[0] = "vti_copydestinations";
			array2[0] = PackDests();
			array[1] = "vti_HasCopyDests";
			array2[1] = ((CountUpdateDests == 0) ? "0" : "1");
			object pvarPropNames = array;
			object pvarPropValues = array2;
			request.SetVersionIndependentPropsAdditive(parentWeb.Url, m_item.ListItems.List.InternalName, m_file.ServerRelativeUrl, m_item.ID, ref pvarPropNames, ref pvarPropValues, ref m_version);
		}
		m_dirty = false;
		return m_version;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPCopyDestination Add(string url, SPCopyDestinationType type, string comment)
	{
		SPWeb web = m_item.ParentList.Lists.Web;
		SPCopyDestination sPCopyDestination = new SPCopyDestination(this, url, Guid.NewGuid(), type, comment, web.CurrentUser.ID, web.CurrentUser.ID);
		AddInternal(sPCopyDestination);
		return sPCopyDestination;
	}

	internal void AddInternal(SPCopyDestination dest)
	{
		m_locs.Add(dest);
		MakeDirty();
	}

	public void Remove(int index)
	{
		m_locs.RemoveAt(index);
		MakeDirty();
	}

	public void Remove(Guid id)
	{
		SPCopyDestination sPCopyDestination = null;
		foreach (SPCopyDestination loc in m_locs)
		{
			if (loc.Id == id)
			{
				sPCopyDestination = loc;
				break;
			}
		}
		if (sPCopyDestination != null)
		{
			m_locs.Remove(sPCopyDestination);
			MakeDirty();
		}
	}

	internal override void Undirty()
	{
		m_dirty = false;
	}

	internal void MakeDirty()
	{
		m_dirty = true;
	}

	internal string PackDests()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "CopyDestinations", "");
		xmlDocument.AppendChild(xmlNode);
		foreach (SPCopyDestination loc in m_locs)
		{
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "CopyDestination", "");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Url");
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Id");
			XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("Type");
			XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("Comment");
			XmlAttribute xmlAttribute5 = xmlDocument.CreateAttribute("CreatedBy");
			XmlAttribute xmlAttribute6 = xmlDocument.CreateAttribute("ModifiedBy");
			xmlAttribute.Value = loc.Url;
			xmlAttribute2.Value = loc.Id.ToString();
			string value = ((loc.Type != SPCopyDestinationType.Update) ? ((loc.Type != SPCopyDestinationType.NoUpdate) ? "Ignore" : "NoUpdate") : "Update");
			xmlAttribute3.Value = value;
			xmlAttribute4.Value = loc.Comment;
			xmlAttribute5.Value = loc.CreatedBy.ToString(CultureInfo.InvariantCulture);
			xmlAttribute6.Value = loc.ModifiedBy.ToString(CultureInfo.InvariantCulture);
			xmlNode2.Attributes.Append(xmlAttribute);
			xmlNode2.Attributes.Append(xmlAttribute2);
			xmlNode2.Attributes.Append(xmlAttribute3);
			xmlNode2.Attributes.Append(xmlAttribute4);
			xmlNode2.Attributes.Append(xmlAttribute5);
			xmlNode2.Attributes.Append(xmlAttribute6);
			xmlNode.AppendChild(xmlNode2);
		}
		return xmlDocument.OuterXml;
	}

	private void UnpackDests(string xml)
	{
		if (xml.Length == 0)
		{
			return;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			try
			{
				XmlNode xmlNode = xmlDocument["CopyDestinations"];
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					string value = childNode.Attributes["Url"].Value;
					Guid id = new Guid(childNode.Attributes["Id"].Value);
					string value2 = childNode.Attributes["Type"].Value;
					SPCopyDestinationType t = ((value2 == "Update") ? SPCopyDestinationType.Update : ((!(value2 == "NoUpdate")) ? SPCopyDestinationType.Ignore : SPCopyDestinationType.NoUpdate));
					string value3 = childNode.Attributes["Comment"].Value;
					int cb = Convert.ToInt32(childNode.Attributes["CreatedBy"].Value, CultureInfo.InvariantCulture);
					int mb = Convert.ToInt32(childNode.Attributes["ModifiedBy"].Value, CultureInfo.InvariantCulture);
					AddInternal(new SPCopyDestination(this, value, id, t, value3, cb, mb));
				}
			}
			catch (Exception)
			{
				throw new SPException(SPResource.GetString("CopyDestinationPropertyCorrupted"));
			}
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("CopyDestinationPropertyCorrupted"));
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPCopyDestination[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}
}
