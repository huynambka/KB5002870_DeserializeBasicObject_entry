using System.Text.RegularExpressions;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

internal class ThumbnailDescriptor
{
	private const string HeightGroupName = "height";

	private const string OptionGroupName = "option";

	private const string WidthGroupName = "width";

	private static readonly Regex CustomThumbnailRegex = new Regex(string.Format("c(?<{0}>[0-9]+)x(?<{1}>[0-9]+)(_(?<{2}>[^_]+))*", "width", "height", "option"), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex CustomThumbnailRegexKilled = new Regex(string.Format("c(?<{0}>[0-9]+)x(?<{1}>[0-9]+)(_(?<{2}>[^_]+))*", "width", "height", "option"), RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public int Height { get; set; }

	public string Name { get; set; }

	public int Width { get; set; }

	public static ThumbnailDescriptor Parse(string descriptor)
	{
		if (descriptor == null)
		{
			string message = "A thumbnail descriptor was expected to be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		Match match = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", CustomThumbnailRegex, CustomThumbnailRegexKilled).Match(descriptor);
		if (match.Success)
		{
			Group obj = match.Groups["height"];
			Group obj2 = match.Groups["option"];
			Group obj3 = match.Groups["width"];
			if (obj3.Success && obj.Success)
			{
				ThumbnailDescriptor thumbnailDescriptor = new ThumbnailDescriptor();
				thumbnailDescriptor.Height = int.Parse(obj.Value);
				thumbnailDescriptor.Name = descriptor;
				thumbnailDescriptor.Width = int.Parse(obj3.Value);
				ThumbnailDescriptor result = thumbnailDescriptor;
				if (obj2.Success)
				{
					ULS.SendTraceTag(19171520u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The custom thumbnail size had option specified. The provided value is {0}", new object[1] { descriptor });
					string message2 = "Unsupported options were provided in the thumbnail descriptor.";
					throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
				}
				return result;
			}
		}
		ULS.SendTraceTag(19171521u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The custom thumbnail size is not valid. the provided value is {0}", new object[1] { descriptor });
		string message3 = "The provided thumbnail descriptor is malformed.";
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
	}
}
