using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Keyword
{
	[DataMember]
	internal int id = -1;

	[DataMember]
	internal string term;

	[DataMember]
	internal string contact;

	[DataMember]
	internal DateTime startDate;

	[DataMember]
	internal DateTime endDate;

	[DataMember]
	internal DateTime reviewDate;

	[DataMember]
	internal string definition;

	private BestBetCollection bestBets;

	private SynonymCollection synonyms;

	private bool isChanged;

	private bool isBacked;

	private bool bestBetsPopulated;

	private bool synonymsPopulated;

	internal Keywords parent;

	public string Term
	{
		get
		{
			ThrowIfNotBacked();
			return term;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			DataVerification.ThrowIfInvalidString(value, "Keyword", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTerm);
			if (value != term)
			{
				isChanged = true;
				term = value;
			}
		}
	}

	public string Definition
	{
		get
		{
			ThrowIfNotBacked();
			return definition;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			DataVerification.ThrowIfInvalidString(value, "Definition", StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInDescription);
			if (value != definition)
			{
				isChanged = true;
				definition = value;
			}
		}
	}

	public string Contact
	{
		get
		{
			ThrowIfNotBacked();
			return contact;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			DataVerification.ThrowIfInvalidString(value, "Contact", StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInSourceTitle);
			if (value != contact)
			{
				isChanged = true;
				contact = value;
			}
		}
	}

	public DateTime StartDate
	{
		get
		{
			ThrowIfNotBacked();
			return startDate;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			if (value != startDate)
			{
				ThrowIfNotBacked();
				isChanged = true;
				startDate = value;
			}
		}
	}

	public DateTime EndDate
	{
		get
		{
			ThrowIfNotBacked();
			return endDate;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			if (value != endDate)
			{
				isChanged = true;
				endDate = value;
			}
		}
	}

	public DateTime ReviewDate
	{
		get
		{
			ThrowIfNotBacked();
			return reviewDate;
		}
		set
		{
			SpecialTermsCommon.ThrowIfParentIsNull(parent);
			ThrowIfNotBacked();
			if (value != reviewDate)
			{
				isChanged = true;
				reviewDate = value;
			}
		}
	}

	public BestBetCollection BestBets
	{
		get
		{
			ThrowIfNotBacked();
			if (!bestBetsPopulated)
			{
				bestBets = new BestBetCollection(this);
				bestBetsPopulated = true;
			}
			return bestBets;
		}
		internal set
		{
			bestBets = value;
			bestBetsPopulated = true;
		}
	}

	public SynonymCollection Synonyms
	{
		get
		{
			ThrowIfNotBacked();
			if (!synonymsPopulated)
			{
				synonyms = new SynonymCollection(this);
				synonymsPopulated = true;
			}
			return synonyms;
		}
		internal set
		{
			synonyms = value;
			synonymsPopulated = true;
		}
	}

	public void Delete()
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		ThrowIfNotBacked();
		parent.searchAdminProxy.DropSpecialTerm(this);
		parent.AllKeywords.Remove(this);
		isBacked = false;
	}

	public void Update()
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		ThrowIfNotBacked();
		if (isChanged)
		{
			parent.searchAdminProxy.SetSpecialTermInfo(this, parent.SiteID.ToString());
			isChanged = false;
		}
	}

	internal Keyword(string term, DateTime startDate, Keywords parent)
	{
		Initialize(term, parent);
		isBacked = true;
		StartDate = startDate;
		EndDate = DateTime.MaxValue;
		ReviewDate = DateTime.MaxValue;
	}

	internal Keyword(int id, string term, string contact, DateTime startDate, DateTime endDate, DateTime reviewDate, string definition, Keywords parent, bool isChanged, bool isBacked)
	{
		Initialize(term, parent);
		this.id = id;
		this.contact = contact;
		StartDate = startDate;
		EndDate = endDate;
		ReviewDate = reviewDate;
		this.definition = definition;
		this.isChanged = isChanged;
		this.isBacked = isBacked;
	}

	internal Keyword Clone()
	{
		return new Keyword(id, term, contact, startDate, endDate, reviewDate, definition, parent, isChanged, isBacked);
	}

	private void ThrowIfNotBacked()
	{
		if (!isBacked)
		{
			ULS.SendTraceTag(1684878965u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}", StringResourceManager.GetString(LocStringId.SpecialTerm_NotFound));
		}
	}

	private void Initialize(string term, Keywords parent)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		this.parent = parent;
		Term = term;
		if (this.parent != null)
		{
			UserVerification.ThrowIfNotSiteAuditor(this.parent.OwningSite);
		}
	}
}
