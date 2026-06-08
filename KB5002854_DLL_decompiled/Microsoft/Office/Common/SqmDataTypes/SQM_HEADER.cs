using System;

namespace Microsoft.Office.Common.SqmDataTypes;

internal struct SQM_HEADER
{
	public uint dwSignature;

	public uint cbHeader;

	public uint dwFlags;

	public uint dwChecksum;

	public uint cSections;

	public uint cbData;

	public uint dwAppId;

	public uint dwAppVersionHigh;

	public uint dwAppVersionLow;

	public uint dwManifestVersion;

	public long ftClientUploadUTC;

	public long ftServerUploadUTC;

	public long ftClientSessionStartUTC;

	public long ftClientSessionEndUTC;

	public Guid guidMachine;

	public Guid guidUser;

	public uint dwStudyId;

	public uint dwInternalFlags;

	public uint cbRawData;

	public uint dwRawChecksum;
}
