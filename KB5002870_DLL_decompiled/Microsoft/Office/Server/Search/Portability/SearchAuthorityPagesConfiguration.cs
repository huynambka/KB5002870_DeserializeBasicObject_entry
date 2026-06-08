using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
internal sealed class SearchAuthorityPagesConfiguration : ISearchConfiguration
{
	private sealed class AuthorityPagesComparer : IEqualityComparer<AuthorityPage>
	{
		public bool Equals(AuthorityPage x, AuthorityPage y)
		{
			if (x.Url == y.Url && x.Level.Equals(y.Level))
			{
				return x.Status == y.Status;
			}
			return false;
		}

		public int GetHashCode(AuthorityPage obj)
		{
			return obj.Url.GetHashCode();
		}
	}

	private sealed class DemotedSitesComparer : IEqualityComparer<DemotedSite>
	{
		public bool Equals(DemotedSite x, DemotedSite y)
		{
			return x.Url == y.Url;
		}

		public int GetHashCode(DemotedSite obj)
		{
			return obj.Url.GetHashCode();
		}
	}

	private const int LevelMultiplier = 100;

	[DataMember]
	private List<AuthorityPage> AuthorityPages { get; set; }

	[DataMember]
	private List<DemotedSite> DemotedSites { get; set; }

	public SearchAuthorityPagesConfiguration(List<AuthorityPage> authorityPages, List<DemotedSite> demotedSites)
	{
		AuthorityPages = authorityPages;
		DemotedSites = demotedSites;
	}

	void ISearchConfiguration.Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		foreach (AuthorityPage authorityPage in AuthorityPages)
		{
			try
			{
				searchConfigurationPortabilityContext.SearchSiteAdministrationServiceApplication.AddAuthorityPage(configurationOwner, authorityPage.Url.ToString(), (int)authorityPage.Level * 100);
			}
			catch (ArgumentException exception)
			{
				if (!IsDuplicateAuthorityPageException(authorityPage, exception))
				{
					throw;
				}
			}
			catch (FaultException exception2)
			{
				if (!IsDuplicateAuthorityPageException(authorityPage, exception2))
				{
					throw;
				}
			}
		}
		foreach (DemotedSite demotedSite in DemotedSites)
		{
			try
			{
				searchConfigurationPortabilityContext.SearchSiteAdministrationServiceApplication.AddDemotedSite(configurationOwner, demotedSite.Url.ToString());
			}
			catch (ArgumentException exception3)
			{
				if (!IsDuplicateDemotedSiteException(demotedSite, exception3))
				{
					throw;
				}
			}
			catch (FaultException exception4)
			{
				if (!IsDuplicateDemotedSiteException(demotedSite, exception4))
				{
					throw;
				}
			}
		}
	}

	private static bool IsDuplicateAuthorityPageException(AuthorityPage authorityPage, Exception exception)
	{
		string urlNormalized = UrlNormalizationUtils.NormalizeUrl(authorityPage.Url.ToString());
		string value = Ranking.CreateDuplicateAuthorityPageExceptionMessage(urlNormalized);
		return exception.ToString().Contains(value);
	}

	private static bool IsDuplicateDemotedSiteException(DemotedSite demotedSite, Exception exception)
	{
		string urlNormalized = UrlNormalizationUtils.NormalizeUrl(demotedSite.Url.ToString());
		string value = Ranking.CreateDuplicateDemotedSiteExceptionMessage(urlNormalized);
		return exception.ToString().Contains(value);
	}

	public bool IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is SearchAuthorityPagesConfiguration searchAuthorityPagesConfiguration && !AuthorityPages.Except(searchAuthorityPagesConfiguration.AuthorityPages, new AuthorityPagesComparer()).Any())
		{
			return !DemotedSites.Except(searchAuthorityPagesConfiguration.DemotedSites, new DemotedSitesComparer()).Any();
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return AuthorityPages.Aggregate(0, (int current, AuthorityPage authorityPage) => current ^ authorityPage.Url.GetHashCode()) ^ DemotedSites.Aggregate(0, (int current, DemotedSite demotedSite) => current ^ demotedSite.Url.GetHashCode());
	}
}
