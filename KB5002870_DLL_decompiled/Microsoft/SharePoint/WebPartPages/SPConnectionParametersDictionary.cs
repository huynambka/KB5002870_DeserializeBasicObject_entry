using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPConnectionParametersDictionary : HybridDictionary
{
	private HybridDictionary m_valueAttributes = new HybridDictionary();

	public IDictionary ValueAttributes => m_valueAttributes;

	public SPConnectionParametersDictionary(IDictionary dict)
		: base(dict?.Count ?? 0)
	{
		if (dict == null || dict.Keys == null)
		{
			return;
		}
		foreach (object key in dict.Keys)
		{
			Add(key, dict[key]);
		}
	}
}
