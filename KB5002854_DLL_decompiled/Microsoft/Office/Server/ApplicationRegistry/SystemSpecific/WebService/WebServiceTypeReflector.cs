using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class WebServiceTypeReflector : DotNetTypeReflector
{
	public override Type GetDotNetType(TypeDescriptor typeDescriptor)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		try
		{
			return ResolveDotNetType(typeDescriptor.TypeName);
		}
		catch (ArgumentException inner)
		{
			throw new InvalidMetadataObjectException(null, inner, typeDescriptor, "TypeName");
		}
		catch (TypeLoadException inner2)
		{
			throw new InvalidMetadataObjectException(null, inner2, typeDescriptor, "TypeName");
		}
		catch (FileNotFoundException inner3)
		{
			throw new InvalidMetadataObjectException(null, inner3, typeDescriptor, "TypeName");
		}
		catch (FileLoadException inner4)
		{
			throw new InvalidMetadataObjectException(null, inner4, typeDescriptor, "TypeName");
		}
	}

	public override Type ResolveDotNetType(string abstractTypeName)
	{
		if (string.IsNullOrEmpty(abstractTypeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8837), "abstractTypeName");
		}
		Type type = null;
		IList<string> list = Util.Split(',', abstractTypeName);
		if (list.Count == 2)
		{
			bool flag = false;
			string text = list[1].Trim().Replace(",,", ",");
			string text2 = list[0].Trim();
			string typeName = "";
			if (abstractTypeName.StartsWith("System.Nullable", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				string[] array = text2.Split(new char[1] { '[' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2)
				{
					typeName = array[0].Trim();
					text2 = array[1].Trim();
				}
				int num = text.LastIndexOf(']');
				if (num > 0)
				{
					text = text.Remove(num);
				}
				num = text.LastIndexOf(']');
				if (num > 0)
				{
					text = text.Remove(num);
				}
			}
			text = text.Replace("]]", "]");
			try
			{
				if (!flag)
				{
					return ProxyAssemblyCache.Value.GetProxyAssembly(text).GetType(text2, throwOnError: true);
				}
				return Type.GetType(typeName, throwOnError: true).MakeGenericType(ProxyAssemblyCache.Value.GetProxyAssembly(text).GetType(text2, throwOnError: true));
			}
			catch (MetadataObjectNotFoundException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988450u, ULSCat.msoulscat_SPS_BusinessData, "Caught MetadataObjectNotFoundException in WebServiceTypeReflector ...");
					PortalLog.LogStringTag(925988451u, ULSCat.msoulscat_SPS_BusinessData, ex.ToString());
				}
				if (ex.MetadataObjectType.Equals(typeof(LobSystem)))
				{
					throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8838), new object[1] { abstractTypeName }), ex);
				}
				throw;
			}
		}
		return base.ResolveDotNetType(abstractTypeName);
	}

	protected override object InstantiateType(Type type, TypeDescriptor typeDescriptor)
	{
		if (type.Equals(typeof(DataRow)))
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			return dataTable.NewRow();
		}
		return base.InstantiateType(type, typeDescriptor);
	}

	protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, TypeDescriptor typeDescriptor)
	{
		if (instance is DataRow { Table: var table } dataRow)
		{
			DataColumn dataColumn = null;
			if (!table.Columns.Contains(typeDescriptor.Name))
			{
				dataColumn = new DataColumn(typeDescriptor.Name, GetDotNetType(typeDescriptor));
				table.Columns.Add(dataColumn);
			}
			dataColumn = table.Columns[typeDescriptor.Name];
			dataRow[dataColumn] = value;
		}
		else
		{
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}
	}
}
