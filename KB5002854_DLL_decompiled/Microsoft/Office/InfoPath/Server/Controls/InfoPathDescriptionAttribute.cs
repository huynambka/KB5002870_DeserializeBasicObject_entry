using System.ComponentModel;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InfoPathDescriptionAttribute : DescriptionAttribute
{
	internal InfoPathDescriptionAttribute(InfoPathResourceManager.Ids categoryId)
		: base(InfoPathResourceManager.GetString(categoryId, InfoPathResourceManager.Conversion.None))
	{
	}
}
