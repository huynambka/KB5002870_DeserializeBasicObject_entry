using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class SearchObjectFilter
{
	internal static class Members
	{
		public static readonly List<MemberDescription<SearchObjectFilter>> List = new List<MemberDescription<SearchObjectFilter>>
		{
			new MemberDescription<SearchObjectFilter>("IncludeHigherLevel", SqlDbType.Bit, nullable: false, (SearchObjectFilter filter) => filter.IncludeHigherLevel, delegate(SearchObjectFilter filter, object value)
			{
				filter.IncludeHigherLevel = (bool)value;
			}),
			new MemberDescription<SearchObjectFilter>("Offset", SqlDbType.Int, nullable: false, (SearchObjectFilter filter) => filter.Offset, delegate(SearchObjectFilter filter, object value)
			{
				filter.Offset = (int)value;
			}),
			new MemberDescription<SearchObjectFilter>("MaximumNumberOfObjectsToReturn", SqlDbType.Int, nullable: false, (SearchObjectFilter filter) => filter.MaximumNumberOfObjectsToReturn, delegate(SearchObjectFilter filter, object value)
			{
				filter.MaximumNumberOfObjectsToReturn = (int)value;
			}),
			new MemberDescription<SearchObjectFilter>("IncludeLowerLevels", SqlDbType.Bit, nullable: false, (SearchObjectFilter filter) => filter.IncludeLowerLevels, delegate(SearchObjectFilter filter, object value)
			{
				filter.IncludeLowerLevels = (bool)value;
			})
		};

		public static readonly MemberDescription<SearchObjectFilter> IncludeHigherLevel = List[0];

		public static readonly MemberDescription<SearchObjectFilter> Offset = List[1];

		public static readonly MemberDescription<SearchObjectFilter> MaximumNumberOfObjectsToReturn = List[2];

		public static readonly MemberDescription<SearchObjectFilter> IncludeLowerLevels = List[3];
	}

	private int _offset;

	private int _maximumNumberOfObjectsToReturn;

	[DataMember]
	public bool IncludeHigherLevel { get; set; }

	[DataMember]
	public bool IncludeLowerLevels { get; set; }

	[DataMember]
	public int Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_offset = value;
		}
	}

	[DataMember]
	public int MaximumNumberOfObjectsToReturn
	{
		get
		{
			return _maximumNumberOfObjectsToReturn;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maximumNumberOfObjectsToReturn = value;
		}
	}

	[DataMember]
	internal SearchObjectOwner Owner { get; private set; }

	public SearchObjectLevel Level => Owner.Level;

	public SearchObjectFilter(SearchObjectOwner owner)
	{
		Init(owner);
	}

	public SearchObjectFilter(SearchObjectLevel level)
	{
		Init(new SearchObjectOwner(level));
	}

	private void Init(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		Owner = owner;
		SetDefaults();
	}

	public static explicit operator SearchObjectFilter(SearchObjectOwner owner)
	{
		return new SearchObjectFilter(owner);
	}

	internal static SearchObjectFilter CreateMock(SearchObjectLevel level)
	{
		return new SearchObjectFilter(SearchObjectOwner.CreateMock(level));
	}

	private void SetDefaults()
	{
		IncludeHigherLevel = true;
		Offset = 0;
		MaximumNumberOfObjectsToReturn = 0;
	}

	public void AddToCommand(SqlCommand command)
	{
		foreach (MemberDescription<SearchObjectFilter> item in Members.List)
		{
			item.AddAsInput(command, this);
		}
	}
}
