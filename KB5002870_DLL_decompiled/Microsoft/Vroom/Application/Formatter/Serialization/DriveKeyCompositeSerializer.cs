using System;
using System.Text.RegularExpressions;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[ServiceImplementation(typeof(IStringSerializer<DriveKey>), Name = "Composite")]
[SingletonLifetime]
internal class DriveKeyCompositeSerializer : IStringSerializer<DriveKey>
{
	internal const string SelmaKey = "Composite";

	private const int SizeOfGuid = 16;

	private const string CompositeDriveKeyPrefix = "b!";

	private static readonly Regex CompositeDriveKeyPattern = new Regex("b![a-zA-Z0-9\\-_]{64}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex CompositeDriveKeyPatternKilled = new Regex("b![a-zA-Z0-9\\-_]{64}", RegexOptions.Compiled);

	public string Serialize(DriveKey instance)
	{
		byte[] array = new byte[48];
		Buffer.BlockCopy(instance.SiteKey.SiteId.ToByteArray(), 0, array, 0, 16);
		Buffer.BlockCopy(instance.SiteKey.WebId.ToByteArray(), 0, array, 16, 16);
		Buffer.BlockCopy(instance.ListKey.ListId.ToByteArray(), 0, array, 32, 16);
		return "b!" + SPHttpUtility.Base64UrlEncode(array);
	}

	public DriveKey Deserialize(string serialized)
	{
		if (!Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", CompositeDriveKeyPattern, CompositeDriveKeyPatternKilled).IsMatch(serialized))
		{
			return null;
		}
		string text = serialized.Substring("b!".Length);
		byte[] src = SPHttpUtility.FromBase64UrlEncodeString(text);
		byte[] array = new byte[16];
		Buffer.BlockCopy(src, 0, array, 0, 16);
		Guid siteId = new Guid(array);
		Buffer.BlockCopy(src, 16, array, 0, 16);
		Guid webId = new Guid(array);
		Buffer.BlockCopy(src, 32, array, 0, 16);
		Guid listId = new Guid(array);
		return new DriveKey(siteId, webId, listId);
	}
}
