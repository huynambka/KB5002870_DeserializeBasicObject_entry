using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.Workflow;

public static class TypeAuthorizer
{
	private const string versionString = "v4.0";

	private static IList<AuthorizedType> authorizedTypes = null;

	private static readonly object lockObj = new object();

	public static IList<AuthorizedType> AuthorizedTypes
	{
		get
		{
			if (authorizedTypes == null)
			{
				lock (lockObj)
				{
					if (authorizedTypes == null)
					{
						IDictionary<string, IList<AuthorizedType>> dictionary = ConfigurationManager.GetSection("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes") as IDictionary<string, IList<AuthorizedType>>;
						if (dictionary.TryGetValue("v4.0", out var value))
						{
							authorizedTypes = new ReadOnlyCollection<AuthorizedType>(value);
						}
					}
				}
			}
			return authorizedTypes;
		}
	}

	public static bool IsTypeAuthorized(Type typeToAuthorize)
	{
		if (typeToAuthorize == null)
		{
			throw new ArgumentNullException("typeToAuthorize");
		}
		bool flag = false;
		if (AuthorizedTypes != null)
		{
			foreach (AuthorizedType authorizedType in AuthorizedTypes)
			{
				if (authorizedType.RegularExpression.IsMatch(typeToAuthorize.AssemblyQualifiedName))
				{
					flag = string.Equals(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase);
					if (!flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}
}
