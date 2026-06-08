using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class UserProfileADImportPropertyMappingCollection : IEnumerable
{
	internal string ConnectionName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMapping this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMapping this[string profileProperty]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserProfileADImportPropertyMappingCollection(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, string connectionName)
	{
	}

	public IEnumerator<Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMapping> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(string dcAttribute, string profileProperty, Guid partitionId)
	{
	}

	internal void AddConstantMapping(string constantValue, string profileProperty, Guid partitionId)
	{
	}

	internal void Remove(string profileProperty)
	{
	}

	internal void Remove(string profileProperty, Guid partitionId)
	{
	}
}
