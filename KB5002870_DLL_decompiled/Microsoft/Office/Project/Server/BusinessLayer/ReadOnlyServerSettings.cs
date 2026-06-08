using System;
using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ReadOnlyServerSettings
{
	private readonly WebAdminDataSet webAdminDataSet;

	public ReadOnlyServerSettings(WebAdminDataSet webAdminDataSet)
	{
		this.webAdminDataSet = webAdminDataSet;
	}

	public bool HasData()
	{
		if (webAdminDataSet != null && webAdminDataSet.WebAdmin != null)
		{
			return webAdminDataSet.WebAdmin.Rows.Count > 0;
		}
		return false;
	}

	public bool IsNull(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name shouldn't be null or empty", "name");
		}
		if (!HasData())
		{
			return true;
		}
		return webAdminDataSet.WebAdmin[0].IsNull(name);
	}

	public T GetValue<T>(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name shouldn't be null or empty", "name");
		}
		if (!HasData())
		{
			throw new InvalidOperationException("Empty settings, cannot read '" + name + "'");
		}
		return webAdminDataSet.WebAdmin[0].Field<T>(name);
	}
}
