using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal class WebServiceTypeReflector : DotNetTypeReflector
{
	private static object sync = new object();

	private static WebServiceTypeReflector instance;

	public new static ITypeReflector Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new WebServiceTypeReflector();
					}
				}
			}
			return (ITypeReflector)(object)instance;
		}
	}

	protected WebServiceTypeReflector()
	{
	}

	protected override object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
	{
		if (type.Equals(typeof(DataRow)))
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			return dataTable.NewRow();
		}
		return base.InstantiateType(type, typeDescriptor);
	}

	protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
	{
		if (instance is DataRow { Table: var table } dataRow)
		{
			DataColumn dataColumn = null;
			if (!table.Columns.Contains(((IMetadataStruct)typeDescriptor).Name))
			{
				dataColumn = new DataColumn(((IMetadataStruct)typeDescriptor).Name, GetDotNetType(typeDescriptor));
				table.Columns.Add(dataColumn);
			}
			dataColumn = table.Columns[((IMetadataStruct)typeDescriptor).Name];
			dataRow[dataColumn] = value;
		}
		else
		{
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}
	}
}
