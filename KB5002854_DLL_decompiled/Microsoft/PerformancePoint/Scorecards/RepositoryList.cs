using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public class RepositoryList : IEquatable<RepositoryList>, IComparable<RepositoryList>
{
	public ListLocation Location { get; set; }

	public FCOContentType SupportedTypes { get; set; }

	public string Title { get; set; }

	public string DisplayFullText => string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[2] { Title, Location.ListUrl });

	public Guid ListId { get; set; }

	public RepositoryList()
	{
		Location = new ListLocation();
		SupportedTypes = FCOContentType.None;
	}

	public string GetFormattedDisplayString(string serverHostUrl)
	{
		if (string.IsNullOrEmpty(serverHostUrl))
		{
			return string.Empty;
		}
		if (!serverHostUrl.EndsWith("/", StringComparison.Ordinal))
		{
			serverHostUrl.Trim('/');
		}
		return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("RepositoryListWorkspaceFormatString"), new object[3] { Title, serverHostUrl, Location.ListUrl });
	}

	public void CopyFrom(RepositoryList source)
	{
		if (source != null)
		{
			Location = new ListLocation(source.Location.SiteUrl, source.Location.ListUrl);
			ListId = source.ListId;
			SupportedTypes = source.SupportedTypes;
			Title = source.Title;
		}
	}

	public override int GetHashCode()
	{
		return Title.GetHashCode() ^ ListId.GetHashCode() ^ SupportedTypes.GetHashCode() ^ Location.GetHashCode();
	}

	public bool Equals(RepositoryList other)
	{
		if (other != null)
		{
			if (Location.Equals(other.Location) && Title.Equals(other.Title, StringComparison.OrdinalIgnoreCase) && ListId == other.ListId)
			{
				return SupportedTypes == other.SupportedTypes;
			}
			return false;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as RepositoryList);
	}

	public int CompareTo(RepositoryList other)
	{
		if (other == null)
		{
			return 1;
		}
		if (Title != null)
		{
			int num = string.Compare(Title, other.Title, StringComparison.CurrentCulture);
			if (num == 0 && Location != null && other.Location != null)
			{
				return string.Compare(Location.ListUrl, other.Location.ListUrl, StringComparison.CurrentCultureIgnoreCase);
			}
			return num;
		}
		if (other.Title == null)
		{
			return 0;
		}
		return -1;
	}

	public RepositoryList Clone()
	{
		RepositoryList repositoryList = new RepositoryList();
		repositoryList.CopyFrom(this);
		return repositoryList;
	}
}
