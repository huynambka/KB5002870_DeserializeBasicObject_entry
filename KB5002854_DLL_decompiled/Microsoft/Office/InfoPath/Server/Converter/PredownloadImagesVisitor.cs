using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class PredownloadImagesVisitor : AspxDepthFirstWalkingVisitor
{
	private PredownloadImages _predownloadImages;

	internal PredownloadImagesVisitor(PredownloadImages predownloadImages)
	{
		_predownloadImages = predownloadImages;
		_predownloadImages.AddImage(ServerFile.ActivityImage);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		control.Control.RegisterPredownloadImages(_predownloadImages, control);
		base.VisitInfoPathControl(control);
	}
}
