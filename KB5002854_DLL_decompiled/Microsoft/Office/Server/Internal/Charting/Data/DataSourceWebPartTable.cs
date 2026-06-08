using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataSourceWebPartTable : DataSourceBase
{
	private IWebPartTable provider;

	private ICollection collection;

	private string dataProviderPageUrl = "";

	private string dataProviderId = "";

	[XmlIgnore]
	public IWebPartTable Provider
	{
		get
		{
			return provider;
		}
		set
		{
			provider = value;
		}
	}

	[XmlIgnore]
	public ICollection Collection
	{
		get
		{
			return collection;
		}
		set
		{
			collection = value;
		}
	}

	[XmlAttribute]
	public string DataProviderPageUrl
	{
		get
		{
			return dataProviderPageUrl;
		}
		set
		{
			dataProviderPageUrl = value;
		}
	}

	[XmlAttribute]
	public string DataProviderId
	{
		get
		{
			return dataProviderId;
		}
		set
		{
			dataProviderId = value;
		}
	}

	[XmlIgnore]
	public override IEnumerable Data
	{
		get
		{
			if (provider == null)
			{
				return null;
			}
			if (Collection == null)
			{
				return null;
			}
			if (Collection is DataView)
			{
				if (base.TruncateFields != null && base.TruncateFields.Count != 0)
				{
					return TruncateData((DataView)Collection);
				}
				return Collection;
			}
			if (Collection is DataRowCollection)
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
				PropertyDescriptorCollection schema = provider.Schema;
				if (schema != null && schema.Count > 0)
				{
					foreach (PropertyDescriptor item in schema)
					{
						dataTable.Columns.Add(item.Name, item.PropertyType);
					}
					foreach (DataRow item2 in Collection)
					{
						dataTable.ImportRow(item2);
					}
				}
				if (dataTable.DefaultView != null)
				{
					return dataTable.DefaultView;
				}
			}
			return null;
		}
	}

	[XmlIgnore]
	public override DataTable MetaData
	{
		get
		{
			if (provider == null)
			{
				return null;
			}
			DataTable dataTable = new DataTable();
			dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
			PropertyDescriptorCollection schema = provider.Schema;
			if (schema != null && schema.Count > 0)
			{
				foreach (PropertyDescriptor item in schema)
				{
					dataTable.Columns.Add(item.Name, item.PropertyType);
				}
			}
			return dataTable;
		}
	}

	private DataView TruncateData(DataView view)
	{
		if (view == null)
		{
			return view;
		}
		DataTable table = view.Table;
		if (table == null)
		{
			return view;
		}
		foreach (DataRow row in table.Rows)
		{
			for (int i = 0; i < table.Columns.Count; i = checked(i + 1))
			{
				if (table.Columns[i].DataType == typeof(string))
				{
					row[i] = ChartDataBindingHelper.TruncateStringData(base.TruncateFields, table.Columns[i].ColumnName, row[i].ToString());
				}
			}
		}
		return new DataView(table);
	}
}
