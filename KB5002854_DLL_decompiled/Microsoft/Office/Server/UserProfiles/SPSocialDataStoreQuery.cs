using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal sealed class SPSocialDataStoreQuery
{
	internal IEnumerable<string> Fields
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal IEnumerable<string> OrderBy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string QueryString
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool RecursiveAll
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int? RowLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string ViewFields
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ViewFieldsOnly
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SPSocialDataStoreQuery(SPList list)
	{
	}

	internal void Reset()
	{
	}

	internal void AddOrderBy(string field, bool ascending)
	{
	}

	internal void AddToQuery(string contentType, string[] fields)
	{
	}

	internal void AddToQuery(string contentType, string[] fields, string filterFmt, params object[] filterArgs)
	{
	}

	internal SPListItemCollection GetItems()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPListItem GetSingleResult()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
