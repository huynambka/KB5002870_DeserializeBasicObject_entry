using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPListItemVersionsWrapper : ISPListItemVersionsWrapper, IEnumerable<ISPListItemVersionWrapper>, IEnumerable
{
	private SPListItem m_spListItem;

	public int Count => ((SPBaseCollection)m_spListItem.Versions).Count;

	public SPListItemVersionsWrapper(SPListItem spListItem)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		m_spListItem = spListItem;
	}

	public ISPListItemVersionWrapper GetByLabel(string label)
	{
		return new SPListItemVersionWrapper(m_spListItem.Versions.GetVersionFromLabel(label), m_spListItem.Versions);
	}

	public ISPListItemVersionWrapper GetByVersionId(int id)
	{
		return new SPListItemVersionWrapper(m_spListItem.Versions.GetVersionFromID(id), m_spListItem.Versions);
	}

	public IEnumerator<ISPListItemVersionWrapper> GetEnumerator()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		List<ISPListItemVersionWrapper> list = new List<ISPListItemVersionWrapper>();
		foreach (SPListItemVersion item in (SPBaseCollection)m_spListItem.Versions)
		{
			SPListItemVersion spListItemVersion = item;
			list.Add(new SPListItemVersionWrapper(spListItemVersion, m_spListItem.Versions));
		}
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void RestoreByLabel(string label)
	{
		m_spListItem.Versions.RestoreByLabel(label);
	}

	public void RestoreById(int id)
	{
		m_spListItem.Versions.RestoreByID(id);
	}
}
