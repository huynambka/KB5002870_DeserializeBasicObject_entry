using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataSourceWebList : DataSourceBase
{
	private const string itemEnumerationOrderByBdcIdentity = "<OrderBy Override='TRUE'><FieldRef Name='BdcIdentity' /></OrderBy>";

	private const string itemEnumerationOrderById = "<OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";

	private string listTitle = "";

	private string listUrl = "";

	private string dataProviderPageUrl = "";

	private string siteName = "";

	[XmlAttribute]
	public string ListTitle
	{
		get
		{
			return listTitle;
		}
		set
		{
			listTitle = value;
		}
	}

	[XmlAttribute]
	public string ListUrl
	{
		get
		{
			return listUrl;
		}
		set
		{
			listUrl = value;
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
	public string SiteName
	{
		get
		{
			return siteName;
		}
		set
		{
			siteName = value;
		}
	}

	[XmlIgnore]
	public override IEnumerable Data
	{
		get
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected O, but got Unknown
			SPSite site = SPContext.Current.Site;
			SPWeb val = site.OpenWeb(ListUrl);
			try
			{
				SPList list = val.GetList(ListUrl);
				if (list == null)
				{
					return null;
				}
				DataTable table = GetDataTable(list.Fields);
				SPQuery val2 = new SPQuery();
				if (list.HasExternalDataSource)
				{
					val2.Query = list.DefaultView.Query;
				}
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessListItems(list, val2, delegate(SPListItem item)
				{
					//IL_002a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Expected O, but got Unknown
					//IL_0058: Unknown result type (might be due to invalid IL or missing references)
					//IL_005f: Invalid comparison between Unknown and I4
					//IL_0065: Unknown result type (might be due to invalid IL or missing references)
					//IL_006c: Expected O, but got Unknown
					//IL_007b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0080: Unknown result type (might be due to invalid IL or missing references)
					//IL_0082: Unknown result type (might be due to invalid IL or missing references)
					//IL_0085: Invalid comparison between Unknown and I4
					//IL_0087: Unknown result type (might be due to invalid IL or missing references)
					//IL_008b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0099: Expected I4, but got Unknown
					DataRow dataRow = table.NewRow();
					foreach (SPField item in (SPBaseCollection)list.Fields)
					{
						SPField val3 = item;
						try
						{
							if (!IsImproperField(val3))
							{
								string internalName = val3.InternalName;
								object obj = ((SPItem)item)[val3.InternalName];
								if (obj != null)
								{
									try
									{
										if ((int)val3.Type == 17)
										{
											SPFieldCalculated val4 = (SPFieldCalculated)val3;
											string text = ParseCalculatedValue(obj.ToString());
											SPFieldType outputType = val4.OutputType;
											if ((int)outputType != 4)
											{
												switch (outputType - 9)
												{
												case 0:
												case 1:
													dataRow[internalName] = double.Parse(text, CultureInfo.InvariantCulture);
													break;
												default:
													dataRow[internalName] = ChartDataBindingHelper.TruncateStringData(base.TruncateFields, internalName, text);
													break;
												}
											}
											else
											{
												dataRow[internalName] = DateTime.Parse(text, CultureInfo.InvariantCulture);
											}
										}
										else if (val3.FieldValueType.IsValueType)
										{
											dataRow[internalName] = obj;
										}
										else
										{
											SPFieldDecimal val5 = (SPFieldDecimal)(object)((val3 is SPFieldDecimal) ? val3 : null);
											if (val5 != null)
											{
												dataRow[internalName] = obj;
											}
											else if (IsLookupFieldCountRelated(val3))
											{
												dataRow[internalName] = Convert.ToDouble(obj);
											}
											else
											{
												dataRow[internalName] = ChartDataBindingHelper.TruncateStringData(base.TruncateFields, internalName, obj.ToString());
											}
										}
									}
									catch
									{
										dataRow[internalName] = DBNull.Value;
									}
								}
							}
						}
						catch (ArgumentException)
						{
						}
					}
					table.Rows.Add(dataRow);
				}, (SPListItem item, Exception e) => false);
				if (base.Parameters.Count > 0)
				{
					DataView dataView = new DataView(table);
					dataView.RowFilter = base.Filter;
					return dataView;
				}
				return table.DefaultView;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[XmlIgnore]
	public override DataTable MetaData
	{
		get
		{
			SPSite site = SPContext.Current.Site;
			SPWeb val = site.OpenWeb(ListUrl);
			try
			{
				SPList list = val.GetList(ListUrl);
				return (list != null) ? GetDataTable(list.Fields) : null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private DataTable GetDataTable(SPFieldCollection fields)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected I4, but got Unknown
		DataTable dataTable = new DataTable();
		dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (IsImproperField(val))
			{
				continue;
			}
			string internalName = val.InternalName;
			if (base.ColumnMapping.ContainsKey(internalName))
			{
				base.ColumnMapping[internalName] = val.Title;
			}
			else
			{
				base.ColumnMapping.Add(internalName, val.Title);
			}
			if ((int)val.Type == 17)
			{
				SPFieldCalculated val2 = (SPFieldCalculated)val;
				SPFieldType outputType = val2.OutputType;
				if ((int)outputType != 4)
				{
					switch (outputType - 9)
					{
					case 0:
					case 1:
						dataTable.Columns.Add(internalName, typeof(double));
						break;
					default:
						dataTable.Columns.Add(internalName, typeof(string));
						break;
					}
				}
				else
				{
					dataTable.Columns.Add(internalName, typeof(DateTime));
				}
			}
			else if (val.FieldValueType.IsValueType)
			{
				dataTable.Columns.Add(internalName, val.FieldValueType);
			}
			else
			{
				SPFieldDecimal val3 = (SPFieldDecimal)(object)((val is SPFieldDecimal) ? val : null);
				if (val3 != null)
				{
					dataTable.Columns.Add(internalName, typeof(decimal));
				}
				else if (IsLookupFieldCountRelated(val))
				{
					dataTable.Columns.Add(internalName, typeof(double));
				}
				else
				{
					dataTable.Columns.Add(internalName, typeof(string));
				}
			}
		}
		return dataTable;
	}

	private static bool IsImproperField(SPField field)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (field.FromBaseType && field.InternalName != "Title")
		{
			return true;
		}
		if (field.FieldValueType == null && (int)field.Type != 17)
		{
			return true;
		}
		if (string.IsNullOrEmpty(field.Title))
		{
			return true;
		}
		return false;
	}

	private static string ParseCalculatedValue(string item)
	{
		int num = item.IndexOf('#');
		return item.Substring(checked(num + 1));
	}

	private static bool IsLookupFieldCountRelated(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			SPFieldLookup val = (SPFieldLookup)field;
			return val.CountRelated;
		}
		catch
		{
			return false;
		}
	}
}
