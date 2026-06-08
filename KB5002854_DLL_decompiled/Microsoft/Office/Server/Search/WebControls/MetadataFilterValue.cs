using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

public class MetadataFilterValue
{
	private string name;

	public List<MetadataInfo> TermInfoList = new List<MetadataInfo>();

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public int Count
	{
		get
		{
			long num = 0L;
			foreach (MetadataInfo termInfo in TermInfoList)
			{
				num += termInfo.Count;
			}
			if (num <= int.MaxValue)
			{
				return (int)num;
			}
			return int.MaxValue;
		}
	}

	public MetadataFilterValue()
	{
	}

	public MetadataFilterValue(string name)
	{
		Name = name;
	}
}
