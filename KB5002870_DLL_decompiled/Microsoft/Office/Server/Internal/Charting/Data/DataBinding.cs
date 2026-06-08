using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[XmlInclude(typeof(ChartDataBinding))]
public class DataBinding
{
	private DataSourceBase dataSource;

	[XmlElement]
	public DataSourceBase DataSource
	{
		get
		{
			return dataSource;
		}
		set
		{
			dataSource = value;
		}
	}
}
