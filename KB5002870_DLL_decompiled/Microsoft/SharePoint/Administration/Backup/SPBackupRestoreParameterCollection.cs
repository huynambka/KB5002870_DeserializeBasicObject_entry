using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreParameterCollection : IEnumerable<SPBackupRestoreParameter>, IEnumerable
{
	private SortedDictionary<string, SPBackupRestoreParameter> m_parameters;

	private IEnumerable<SPBackupRestoreParameter> Values => m_parameters.Values;

	public SPBackupRestoreParameter this[string key]
	{
		get
		{
			if (!Contains(key))
			{
				return null;
			}
			return m_parameters[key];
		}
		set
		{
			ValidateKey(key);
			m_parameters[key] = value;
		}
	}

	internal SPBackupRestoreParameterCollection()
	{
		m_parameters = new SortedDictionary<string, SPBackupRestoreParameter>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_parameters.Values.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPBackupRestoreParameter> GetEnumerator()
	{
		return Values.GetEnumerator();
	}

	public bool Contains(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return m_parameters.ContainsKey(key);
	}

	public void SetParameter(string key, string value)
	{
		ValidateKey(key);
		if (m_parameters.ContainsKey(key))
		{
			this[key].Value = value;
		}
		else
		{
			m_parameters[key] = new SPBackupRestoreParameter(key, value);
		}
	}

	private static void ValidateKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
	}
}
