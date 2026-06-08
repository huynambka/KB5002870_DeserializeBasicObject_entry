using System.Security.Permissions;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Generic;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class TaxonomyNavPropertyBagAccessor : PropertyBagAccessor
{
	private readonly TermSetItem termOrTermSet;

	protected TaxonomyNavPropertyBagAccessor(TermSetItem termOrTermSet)
	{
		this.termOrTermSet = termOrTermSet;
	}

	public static TaxonomyNavPropertyBagAccessor Create(TermSetItem termOrTermSet)
	{
		if (termOrTermSet == null)
		{
			return null;
		}
		return new TaxonomyNavPropertyBagAccessor(termOrTermSet);
	}

	protected override string GetStringCore(string propertyNamec)
	{
		ReadOnlyDictionary<string, string> readOnlyDictionary = ((termOrTermSet is Term term) ? term.LocalCustomProperties : termOrTermSet.CustomProperties);
		if (readOnlyDictionary.TryGetValue(propertyNamec, out var value))
		{
			return value;
		}
		return null;
	}

	protected override bool SetStringCore(string propertyNamec, string value)
	{
		Term term = termOrTermSet as Term;
		if (value == null)
		{
			if (term != null)
			{
				if (term.LocalCustomProperties.ContainsKey(propertyNamec))
				{
					term.DeleteLocalCustomProperty(propertyNamec);
				}
			}
			else if (termOrTermSet.CustomProperties.ContainsKey(propertyNamec))
			{
				termOrTermSet.DeleteCustomProperty(propertyNamec);
			}
			return true;
		}
		string text = GetString(propertyNamec);
		if (text == value)
		{
			return false;
		}
		if (term != null)
		{
			term.SetLocalCustomProperty(propertyNamec, value);
		}
		else
		{
			termOrTermSet.SetCustomProperty(propertyNamec, value);
		}
		return true;
	}
}
