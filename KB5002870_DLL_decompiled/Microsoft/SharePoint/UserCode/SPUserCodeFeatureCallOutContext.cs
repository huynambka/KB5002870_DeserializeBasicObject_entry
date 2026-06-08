using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeFeatureCallOutContext : SPUserCodeRemoteExecutionContext
{
	private SPFeatureCallOutOperation operation;

	private Guid siteId;

	private Guid webId;

	private SPFeatureScope featureScope;

	private Guid featureId;

	private string customActionName;

	private string[][] parameters;

	public SPFeatureCallOutOperation Operation
	{
		get
		{
			return operation;
		}
		set
		{
			operation = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	public SPFeatureScope FeatureScope
	{
		get
		{
			return featureScope;
		}
		set
		{
			featureScope = value;
		}
	}

	public Guid FeatureId
	{
		get
		{
			return featureId;
		}
		set
		{
			featureId = value;
		}
	}

	public string CustomActionName
	{
		get
		{
			return customActionName;
		}
		set
		{
			customActionName = value;
		}
	}

	public IDictionary<string, string> GetParameters()
	{
		if (parameters == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(parameters.Length);
		string[][] array = parameters;
		foreach (string[] array2 in array)
		{
			dictionary.Add(array2[0], array2[1]);
		}
		return dictionary;
	}

	public void SetParameters(IDictionary<string, string> parametersDictionary)
	{
		if (parametersDictionary == null)
		{
			parameters = null;
			return;
		}
		parameters = new string[parametersDictionary.Count][];
		int num = 0;
		foreach (string key in parametersDictionary.Keys)
		{
			parameters[num] = new string[2]
			{
				key,
				parametersDictionary[key]
			};
			num++;
		}
	}
}
