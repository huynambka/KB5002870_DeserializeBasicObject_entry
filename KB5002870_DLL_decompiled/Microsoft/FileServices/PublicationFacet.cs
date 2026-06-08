using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "publicationFacet", RequiredRight = ResourceRight.None, ServerTypeId = "EB4CD1AB-6C5E-42B8-B967-DEE56E19240F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class PublicationFacet
{
	private const string MinorVersion = "minorversion";

	private const string MajorVersion = "majorversion";

	private static readonly Regex VersionRegex = new Regex(string.Format("(?<{0}>[0-9]+).(?<{1}>[0-9]+)", "majorversion", "minorversion"), RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex VersionRegexKilled = new Regex(string.Format("(?<{0}>[0-9]+).(?<{1}>[0-9]+)", "majorversion", "minorversion"), RegexOptions.Compiled);

	private string versionLabel;

	private int versionId;

	public int VersionId
	{
		get
		{
			if (versionId == int.MinValue && !string.IsNullOrEmpty(versionLabel))
			{
				Match match = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", VersionRegex, VersionRegexKilled).Match(versionLabel);
				if (match.Success)
				{
					int result = 0;
					int result2 = 0;
					Group obj = match.Groups["majorversion"];
					Group obj2 = match.Groups["minorversion"];
					if ((obj != null && obj.Success && int.TryParse(obj.Value, out result)) || (obj2 != null && obj2.Success && int.TryParse(obj2.Value, out result2)))
					{
						result *= SPListItem.MAX_MINORVERSION;
						result += result2;
						versionId = result;
					}
				}
			}
			return versionId;
		}
	}

	[ClientCallable(Name = "versionId", RequiredRight = ResourceRight.None)]
	public string VersionLabel
	{
		get
		{
			if (string.IsNullOrEmpty(versionLabel) && versionId != int.MinValue)
			{
				versionLabel = $"{(VersionId / SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture)}.{(VersionId % SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture)}";
			}
			return versionLabel;
		}
	}

	public SPFileLevel Level { get; internal set; }

	[ClientCallable(Name = "level", RequiredRight = ResourceRight.None)]
	public string LevelAsString => FileServiceHelper.ToLowerCamelCase(Enum.GetName(typeof(SPFileLevel), Level));

	internal PublicationFacet(ISPListItemVersionWrapper spListItemVersionWrapper)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		versionId = spListItemVersionWrapper.VersionId;
		Level = spListItemVersionWrapper.Level;
	}

	internal PublicationFacet(ISPListItemWrapper spListItemWrapper)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!(spListItemWrapper is RootFolderListItemWrapper))
		{
			if (spListItemWrapper.VersionId < 0)
			{
				throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Cannot pass a negative versionId.");
			}
			versionId = spListItemWrapper.VersionId;
			Level = spListItemWrapper.Level;
		}
	}

	internal PublicationFacet(string versionString, SPFileLevel level)
		: this(int.MinValue, level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		versionLabel = versionString;
	}

	internal PublicationFacet(int versionId, SPFileLevel level)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		this.versionId = versionId;
		Level = level;
		if (VersionId < 0)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Cannot pass a negative versionId.");
		}
	}
}
