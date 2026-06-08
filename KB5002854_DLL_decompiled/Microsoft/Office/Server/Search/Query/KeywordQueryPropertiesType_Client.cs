using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "KeywordQueryProperties", ServerTypeId = "{8E0AB106-FBFE-43F1-9CB7-329130820F89}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class KeywordQueryPropertiesType_Client
{
	private KeywordQueryProperties keywordQueryProperties;

	public KeywordQueryPropertiesType_Client(KeywordQueryProperties properties)
	{
		keywordQueryProperties = properties;
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void SetQueryPropertyValue(string name, QueryPropertyValue val)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("Empty property name, the client did not do any sanity check?");
		}
		if (QueryUtility.GetQueryPropertyValueType(val) == QueryPropertyValueType.StringArrayType)
		{
			keywordQueryProperties[name] = new List<string>((string[])QueryUtility.QueryPropertyValueToObject(val));
		}
		else
		{
			keywordQueryProperties[name] = QueryUtility.QueryPropertyValueToObject(val);
		}
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public QueryPropertyValue GetQueryPropertyValue(string name)
	{
		object obj = keywordQueryProperties[name];
		if (obj == null)
		{
			return null;
		}
		if (obj.GetType() == typeof(List<string>))
		{
			return QueryUtility.Create(name, ((List<string>)obj).ToArray());
		}
		return QueryUtility.Create(name, obj);
	}
}
