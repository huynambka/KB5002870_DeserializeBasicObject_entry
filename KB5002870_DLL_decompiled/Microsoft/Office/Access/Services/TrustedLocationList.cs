using Microsoft.Office.Access.Services.Administration;

namespace Microsoft.Office.Access.Services;

internal sealed class TrustedLocationList : ListSetting<TrustedLocation>
{
	internal static readonly TrustedLocation[] DefaultTrustedLocations = new TrustedLocation[1]
	{
		new TrustedLocation("http://", LocationType.SharePoint, includeChildren: true, AllowExternalData.DclAndEmbedded, allowUdfs: true, string.Empty)
	};

	internal TrustedLocationList()
	{
	}

	internal override void SetDefaultValue()
	{
		TrustedLocation[] defaultTrustedLocations = DefaultTrustedLocations;
		foreach (TrustedLocation item in defaultTrustedLocations)
		{
			base.InnerList.Add(item);
		}
	}
}
