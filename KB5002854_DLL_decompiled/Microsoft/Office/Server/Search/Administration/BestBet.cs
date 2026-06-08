using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BestBet
{
	[DataMember]
	internal int id;

	[DataMember]
	internal string title;

	[DataMember]
	internal Uri url;

	[DataMember]
	internal string description;

	internal KeywordCollection parentSpecialTerms;

	private Keywords parent;

	private bool isChanged;

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			DataVerification.ThrowIfInvalidString(value, "Title", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTitle);
			if (value != title)
			{
				isChanged = true;
				title = value;
			}
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			DataVerification.ThrowIfInvalidString(value, "Description", StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInDescription);
			if (value != description)
			{
				isChanged = true;
				description = value;
			}
		}
	}

	public Uri Url
	{
		get
		{
			return url;
		}
		set
		{
			if (null == value)
			{
				throw new ArgumentNullException("value");
			}
			if (value != url || value.Fragment != url.Fragment)
			{
				isChanged = true;
				url = value;
			}
		}
	}

	public KeywordCollection ParentKeywords => parentSpecialTerms;

	internal Keywords Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	public void Update()
	{
		if (isChanged)
		{
			parent.searchAdminProxy.SetBestBetInfo(this, Parent.SiteID.ToString());
			isChanged = false;
		}
	}

	internal BestBet(string title, string description, Uri url, Keyword parentSpecialTerm, Keywords parent)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		this.parent = parent;
		Title = title;
		Description = description;
		Url = url;
		parentSpecialTerms = new KeywordCollection(this);
		if (parentSpecialTerm != null)
		{
			parentSpecialTerms.specialTerms.Add(parentSpecialTerm.Term, parentSpecialTerm);
		}
	}
}
