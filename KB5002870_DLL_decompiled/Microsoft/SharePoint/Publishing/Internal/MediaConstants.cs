using System.Globalization;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class MediaConstants
{
	public const string VideoSetProgId = "Sharepoint.VideoSet";

	public static readonly Unit DefaultMediaWebPartWidth = new Unit("640px", CultureInfo.InvariantCulture);

	public static readonly Unit DefaultMediaWebPartHeight = new Unit("360px", CultureInfo.InvariantCulture);

	public static readonly SPContentTypeId VideoSetContentTypeId = new SPContentTypeId("0x0120D520A808");
}
