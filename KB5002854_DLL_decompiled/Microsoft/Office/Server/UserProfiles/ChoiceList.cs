using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("Use CoreProperty TermSet to load the taxonomy for a Profile property.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ChoiceList
{
	internal CoreProperty m_Property;

	public ChoiceList(Property property)
	{
	}

	internal ChoiceList(CoreProperty coreProperty)
	{
	}

	public string[] GetAllTerms(bool refresh)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string[] FindTerms(string search, ChoiceListSearchOption option)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Add(string newTerm)
	{
	}

	public void Rename(string oldTerm, string newTerm)
	{
	}

	public void Remove(string oldTerm)
	{
	}
}
