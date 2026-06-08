using System.Text;
using System.Threading;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Help.WebControls;

public class ClusteredHelpImage : ClusteredImage
{
	public override string ImageUrl
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append(SPUtility.GetLayoutsFolder(SPContext.Current.Site));
			stringBuilder.Append("/");
			stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
			stringBuilder.Append("/images/sphelp.png");
			return stringBuilder.ToString();
		}
	}
}
