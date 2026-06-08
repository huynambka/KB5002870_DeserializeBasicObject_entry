using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.ActivityFeed;

public class MinimalPerson
{
	internal enum Index
	{
		AccountName = 3,
		ColleagueRecordId = 5,
		ColleagueRights = 7,
		Email = 1,
		ItemSecurity = 6,
		PictureUrl = 4,
		PreferredName = 2,
		RecordId = 0
	}

	public string AccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public long ColleagueRecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal int ColleagueRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Email
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public int ItemSecurity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Guid PartitionId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Uri PictureUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string PictureUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string PreferredName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public long RecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal MinimalPerson(Guid partitionId, long recordId, string email, string preferredName, string accountName, string pictureUrl)
	{
	}

	internal MinimalPerson(Guid partitionId, long recordId, string email, string preferredName, string accountName, string pictureUrl, long colleagueRecordId, int itemSecurity, int colleagueRights)
	{
	}

	public MinimalPerson(UserProfile user)
	{
	}

	internal MinimalPerson(Guid partitionId, long recordId)
	{
	}

	internal MinimalPerson(Guid partitionId, SqlDataReader sqlReader, bool colleagueInfoPresent)
	{
	}

	public Entity CreateEntity(ActivityManager objManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
