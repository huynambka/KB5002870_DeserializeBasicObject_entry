using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPScriptSafeCollection : SPBaseCollection, IEnumerable<string>, IEnumerable
{
	protected readonly SPSite m_site;

	private readonly ScriptSafeRecordTypes m_type;

	private List<string> m_values;

	public string this[int index]
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureValuesLoaded();
			return m_values[index];
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureValuesLoaded();
			return m_values.Count;
		}
	}

	internal override bool IsDirty => false;

	internal SPSite Site => m_site;

	internal SPScriptSafeCollection(SPSite site, ScriptSafeRecordTypes type)
	{
		m_site = site;
		m_type = type;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		EnsureValuesLoaded();
		return m_values[iIndex];
	}

	internal override void Undirty()
	{
	}

	protected internal abstract string ValidateAndNormalizeValue(string item);

	protected internal void InternalAdd(string item)
	{
		if (string.IsNullOrEmpty(item))
		{
			throw new ArgumentNullException("item");
		}
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin || !m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
		{
			throw new UnauthorizedAccessException();
		}
		item = ValidateAndNormalizeValue(item);
		if (item.IndexOf(";", StringComparison.OrdinalIgnoreCase) != -1)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidValue"), "item");
		}
		EnsureValuesLoaded();
		if (!m_values.Where((string v) => v.Equals(item, StringComparison.Ordinal)).Any())
		{
			List<string> values = m_values;
			m_values = null;
			values.Add(item);
			ScriptSafeLoader.UpdateItems(m_site, values, m_type);
		}
	}

	protected internal void InternalRemove(string item)
	{
		if (string.IsNullOrEmpty(item))
		{
			throw new ArgumentNullException("item");
		}
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		item = ValidateAndNormalizeValue(item);
		EnsureValuesLoaded();
		if (m_values.Where((string v) => v.Equals(item, StringComparison.Ordinal)).Any())
		{
			List<string> values = m_values;
			m_values = null;
			values.Remove(item);
			ScriptSafeLoader.UpdateItems(m_site, values, m_type);
		}
	}

	public void CopyTo(string[] array, int arrayIndex)
	{
		EnsureValuesLoaded();
		m_values.CopyTo(array, arrayIndex);
	}

	private void EnsureValuesLoaded()
	{
		if (m_values == null)
		{
			ULS.SendTraceTag(70922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScriptSafeCollection of type {0} for site {1} is being loaded", m_type, m_site);
			m_values = ScriptSafeLoader.LoadValues(m_site, m_type);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<string> IEnumerable<string>.GetEnumerator()
	{
		return GetTypedEnumerator<string>();
	}
}
