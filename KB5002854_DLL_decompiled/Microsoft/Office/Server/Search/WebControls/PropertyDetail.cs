using System;

namespace Microsoft.Office.Server.Search.WebControls;

internal class PropertyDetail
{
	private string mName;

	private string mDataType;

	private string mDisplayName;

	private int mID;

	public int ID
	{
		get
		{
			return mID;
		}
		set
		{
			mID = value;
		}
	}

	public string Name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
		}
	}

	public string DataType
	{
		get
		{
			return mDataType;
		}
		set
		{
			if (AdvancedSearchCommon.IsAllowedDataType(value))
			{
				mDataType = value;
				return;
			}
			throw new ArgumentOutOfRangeException("DataType");
		}
	}

	public string DisplayName
	{
		get
		{
			return mDisplayName;
		}
		set
		{
			mDisplayName = value;
		}
	}

	public PropertyDetail()
	{
	}

	public PropertyDetail(string Name, string DisplayName, string DataType, int ID)
	{
		this.Name = Name;
		this.DisplayName = DisplayName;
		this.DataType = DataType;
		this.ID = ID;
	}
}
