using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Synonym
{
	[DataMember]
	internal string term;

	internal Keyword parentSpecialTerm;

	public string Term
	{
		get
		{
			return term;
		}
		set
		{
			DataVerification.ThrowIfInvalidString(value, "Synonym", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTerm);
			if (value != term)
			{
				term = value;
			}
		}
	}

	public void Delete()
	{
		parentSpecialTerm.parent.searchAdminProxy.DropSynonym(this, parentSpecialTerm);
		parentSpecialTerm.Synonyms.Remove(this);
	}

	internal Synonym(string term, Keyword parentSpecialTerm)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		this.parentSpecialTerm = parentSpecialTerm;
		Term = term;
	}
}
