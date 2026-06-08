using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[XmlInclude(typeof(DataSourceBdc))]
[XmlInclude(typeof(DataSourceExcelService))]
[XmlInclude(typeof(DataSourceWebList))]
[XmlInclude(typeof(DataSourceWebPartTable))]
public abstract class DataSourceBase
{
	private DataParameterCollection parameters = new DataParameterCollection();

	private IDictionary<string, string> dictColumnMapping = new Dictionary<string, string>();

	[XmlIgnore]
	public IDictionary<string, string> TruncateFields { get; set; }

	[XmlIgnore]
	public IDictionary<string, string> ColumnMapping
	{
		get
		{
			return dictColumnMapping;
		}
		set
		{
			dictColumnMapping = value;
		}
	}

	[XmlArray("ParameterList")]
	[XmlArrayItem("Parameter")]
	public DataParameterCollection Parameters
	{
		get
		{
			return parameters;
		}
		set
		{
			parameters = value;
		}
	}

	[XmlIgnore]
	public abstract IEnumerable Data { get; }

	[XmlIgnore]
	public abstract DataTable MetaData { get; }

	public string Filter
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			int num = 0;
			checked
			{
				for (; i < Parameters.Count; i++)
				{
					DataParameter dataParameter = Parameters[i];
					if (dataParameter == null || dataParameter.ValueOrDefaultValue == null)
					{
						continue;
					}
					object valueOrDefaultValue = dataParameter.ValueOrDefaultValue;
					if (valueOrDefaultValue != null && string.Compare(valueOrDefaultValue.ToString(), "null", StringComparison.OrdinalIgnoreCase) != 0)
					{
						if (dataParameter.Name.Length > 2 && dataParameter.Name.StartsWith("[", StringComparison.OrdinalIgnoreCase) && dataParameter.Name.Trim().EndsWith("]", StringComparison.OrdinalIgnoreCase))
						{
							dataParameter.Name = dataParameter.Name.Substring(1, dataParameter.Name.Length - 2);
						}
						dataParameter.Name = dataParameter.Name.Replace("\\", "\\\\");
						dataParameter.Name = dataParameter.Name.Replace("]", "\\]");
						if (num > 0)
						{
							stringBuilder.Append(" AND ");
						}
						string text = dataParameter.ValueOrDefaultValue as string;
						if (!string.IsNullOrEmpty(text))
						{
							stringBuilder.AppendFormat("[{0}] = '{1}'", dataParameter.Name, text.Replace("'", "''"));
						}
						else
						{
							stringBuilder.AppendFormat("[{0}] = '{1}'", dataParameter.Name, dataParameter.ValueOrDefaultValue);
						}
						num++;
					}
				}
				return stringBuilder.ToString();
			}
		}
	}
}
