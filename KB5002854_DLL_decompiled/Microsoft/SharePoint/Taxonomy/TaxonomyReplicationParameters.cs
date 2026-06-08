using System;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[DataContract]
internal sealed class TaxonomyReplicationParameters
{
	private enum SectionIndexer
	{
		TaxonomyReplication,
		ContentTypeReplication,
		Length
	}

	private enum ParameterIndexer
	{
		IsReplicateAllGroups,
		ReplicatedGroupGuids,
		LastSuccessfulReplicationTimeUtc,
		LastFullReplicationTimeUtc,
		LastGetChangesTimeUtcForRemoteDatabase,
		LastRunTimeUtc,
		Length
	}

	private enum ContentTypeParameterIndexer
	{
		RemoteHubUrl,
		IsReplicateAllPackages,
		ReplicatedPackagesIdAndMd5,
		ContentTypeLastSuccessfulReplicationTimeUtc,
		ContentTypeLastFullReplicationTimeUtc,
		ContentTypeLastUpdateTimeUtc,
		ContentTypeLastRunTimeUtc,
		Length
	}

	private static readonly char[] SectionSeparator = new char[1] { ';' };

	private static readonly char[] ParameterSeparator = new char[1] { '|' };

	private static readonly char[] GuidSeparator = new char[1] { ',' };

	public static readonly char[] PackageMd5Separator = new char[1] { ':' };

	[DataMember]
	public bool IsReplicateAllGroups { get; set; }

	[DataMember]
	public Guid[] ReplicatedGroupGuids { get; set; }

	[DataMember]
	public DateTime LastSuccessfulReplicationTimeUtc { get; set; }

	[DataMember]
	public DateTime LastFullReplicationTimeUtc { get; set; }

	[DataMember]
	public DateTime LastGetChangesTimeUtcForRemoteDatabase { get; set; }

	[DataMember]
	public DateTime LastRunTimeUtc { get; set; }

	[DataMember]
	public string RemoteHubUrl { get; set; }

	[DataMember]
	public bool IsReplicateAllPackages { get; set; }

	[DataMember]
	public string[] ReplicatedPackagesIdAndMd5 { get; set; }

	[DataMember]
	public DateTime ContentTypeLastSuccessfulReplicationTimeUtc { get; set; }

	[DataMember]
	public DateTime ContentTypeLastFullReplicationTimeUtc { get; set; }

	[DataMember]
	public DateTime ContentTypeLastUpdateTimeUtc { get; set; }

	[DataMember]
	public DateTime ContentTypeLastRunTimeUtc { get; set; }

	public TaxonomyReplicationParameters()
	{
		ReplicatedGroupGuids = new Guid[0];
		IsReplicateAllGroups = true;
		LastSuccessfulReplicationTimeUtc = DateTime.MinValue.ToUniversalTime();
		LastFullReplicationTimeUtc = DateTime.MinValue.ToUniversalTime();
		LastGetChangesTimeUtcForRemoteDatabase = DateTime.MinValue.ToUniversalTime();
		LastRunTimeUtc = DateTime.MinValue.ToUniversalTime();
		RemoteHubUrl = string.Empty;
		IsReplicateAllPackages = true;
		ReplicatedPackagesIdAndMd5 = new string[0];
		ContentTypeLastSuccessfulReplicationTimeUtc = DateTime.MinValue.ToUniversalTime();
		ContentTypeLastFullReplicationTimeUtc = DateTime.MinValue.ToUniversalTime();
		ContentTypeLastUpdateTimeUtc = DateTime.MinValue.ToUniversalTime();
		ContentTypeLastRunTimeUtc = DateTime.MinValue.ToUniversalTime();
	}

	public void CopyValueFrom(TaxonomyReplicationParameters parameters, bool copyTaxonomyParameters, bool copyContentTypeParameters)
	{
		if (copyTaxonomyParameters)
		{
			ReplicatedGroupGuids = parameters.ReplicatedGroupGuids;
			IsReplicateAllGroups = parameters.IsReplicateAllGroups;
			LastSuccessfulReplicationTimeUtc = parameters.LastSuccessfulReplicationTimeUtc;
			LastFullReplicationTimeUtc = parameters.LastFullReplicationTimeUtc;
			LastGetChangesTimeUtcForRemoteDatabase = parameters.LastGetChangesTimeUtcForRemoteDatabase;
			LastRunTimeUtc = parameters.LastRunTimeUtc;
		}
		if (copyContentTypeParameters)
		{
			RemoteHubUrl = parameters.RemoteHubUrl;
			IsReplicateAllPackages = parameters.IsReplicateAllPackages;
			ReplicatedPackagesIdAndMd5 = parameters.ReplicatedPackagesIdAndMd5;
			ContentTypeLastSuccessfulReplicationTimeUtc = parameters.ContentTypeLastSuccessfulReplicationTimeUtc;
			ContentTypeLastFullReplicationTimeUtc = parameters.ContentTypeLastFullReplicationTimeUtc;
			ContentTypeLastUpdateTimeUtc = parameters.ContentTypeLastUpdateTimeUtc;
			ContentTypeLastRunTimeUtc = parameters.ContentTypeLastRunTimeUtc;
		}
	}

	public override string ToString()
	{
		string text = string.Join(value: new string[6]
		{
			IsReplicateAllGroups.ToString(),
			string.Join(GuidSeparator[0].ToString(), ReplicatedGroupGuids.Select((Guid guid) => guid.ToString("D"))),
			DateTimeToUtcString(LastSuccessfulReplicationTimeUtc),
			DateTimeToUtcString(LastFullReplicationTimeUtc),
			DateTimeToUtcString(LastGetChangesTimeUtcForRemoteDatabase),
			DateTimeToUtcString(LastRunTimeUtc)
		}, separator: ParameterSeparator[0].ToString());
		string text2 = string.Join(value: new string[7]
		{
			RemoteHubUrl,
			IsReplicateAllPackages.ToString(),
			string.Join(GuidSeparator[0].ToString(), ReplicatedPackagesIdAndMd5),
			DateTimeToUtcString(ContentTypeLastSuccessfulReplicationTimeUtc),
			DateTimeToUtcString(ContentTypeLastFullReplicationTimeUtc),
			DateTimeToUtcString(ContentTypeLastUpdateTimeUtc),
			DateTimeToUtcString(ContentTypeLastRunTimeUtc)
		}, separator: ParameterSeparator[0].ToString());
		return string.Join(value: new string[2] { text, text2 }, separator: SectionSeparator[0].ToString());
	}

	public static TaxonomyReplicationParameters FromString(string replicationParameters)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(replicationParameters, "replicationParameters");
		string[] array = replicationParameters.Split(SectionSeparator, StringSplitOptions.None);
		if (array.Length < 1)
		{
			throw new ArgumentOutOfRangeException("replicationParameters");
		}
		string[] array2 = array[0].Split(ParameterSeparator, StringSplitOptions.None);
		if (array2.Length != 6)
		{
			throw new ArgumentOutOfRangeException("replicationParameters");
		}
		TaxonomyReplicationParameters taxonomyReplicationParameters = new TaxonomyReplicationParameters();
		taxonomyReplicationParameters.IsReplicateAllGroups = bool.Parse(array2[0]);
		taxonomyReplicationParameters.ReplicatedGroupGuids = array2[1].Split(GuidSeparator, StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToArray();
		taxonomyReplicationParameters.LastSuccessfulReplicationTimeUtc = ParseUtcDateTime(array2[2]);
		taxonomyReplicationParameters.LastFullReplicationTimeUtc = ParseUtcDateTime(array2[3]);
		taxonomyReplicationParameters.LastGetChangesTimeUtcForRemoteDatabase = ParseUtcDateTime(array2[4]);
		taxonomyReplicationParameters.LastRunTimeUtc = ParseUtcDateTime(array2[5]);
		TaxonomyReplicationParameters taxonomyReplicationParameters2 = taxonomyReplicationParameters;
		if (array.Length > 1)
		{
			string[] array3 = array[1].Split(ParameterSeparator, StringSplitOptions.None);
			if (array3.Length != 7)
			{
				throw new ArgumentOutOfRangeException("replicationParameters");
			}
			taxonomyReplicationParameters2.RemoteHubUrl = array3[0];
			taxonomyReplicationParameters2.IsReplicateAllPackages = bool.Parse(array3[1]);
			taxonomyReplicationParameters2.ReplicatedPackagesIdAndMd5 = array3[2].Split(GuidSeparator, StringSplitOptions.RemoveEmptyEntries);
			taxonomyReplicationParameters2.ContentTypeLastSuccessfulReplicationTimeUtc = ParseUtcDateTime(array3[3]);
			taxonomyReplicationParameters2.ContentTypeLastFullReplicationTimeUtc = ParseUtcDateTime(array3[4]);
			taxonomyReplicationParameters2.ContentTypeLastUpdateTimeUtc = ParseUtcDateTime(array3[5]);
			taxonomyReplicationParameters2.ContentTypeLastRunTimeUtc = ParseUtcDateTime(array3[6]);
		}
		if (array.Length > 2)
		{
			throw new ArgumentOutOfRangeException("replicationParameters");
		}
		return taxonomyReplicationParameters2;
	}

	private static string DateTimeToUtcString(DateTime dateTime)
	{
		return dateTime.ToString("u", CultureInfo.InvariantCulture);
	}

	private static DateTime ParseUtcDateTime(string dateTime)
	{
		return DateTime.Parse(dateTime, CultureInfo.InvariantCulture).ToUniversalTime();
	}
}
