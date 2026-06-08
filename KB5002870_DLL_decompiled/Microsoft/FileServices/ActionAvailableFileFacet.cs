using System;
using System.Collections.Generic;
using Microsoft.FileServices.FileHandlerApi;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "availableOnFile", RequiredRight = ResourceRight.None, ServerTypeId = "ED2D6567-A378-4939-AB6D-982C12707B42", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class ActionAvailableFileFacet
{
	private string[] m_extensions;

	[ClientCallable(Name = "extensions", RequiredRight = ResourceRight.None)]
	public string[] Extensions
	{
		get
		{
			return m_extensions;
		}
		internal set
		{
			List<string> list = new List<string>();
			foreach (string text in value)
			{
				if (text.Equals("*", StringComparison.Ordinal) || text.Equals(".*", StringComparison.Ordinal))
				{
					list = null;
					break;
				}
				if (!text.StartsWith(".", StringComparison.Ordinal))
				{
					list.Add("." + text.Trim());
				}
				else
				{
					list.Add(text.Trim());
				}
			}
			m_extensions = list?.ToArray();
		}
	}

	internal ActionAvailableFileFacet()
	{
	}

	internal ActionAvailableFileFacet(Microsoft.FileServices.FileHandlerApi.FileFacet file)
	{
		if (file.Extensions != null)
		{
			Extensions = file.Extensions;
		}
	}
}
