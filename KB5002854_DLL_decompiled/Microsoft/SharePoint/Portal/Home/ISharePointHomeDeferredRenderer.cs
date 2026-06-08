using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Home;

internal interface ISharePointHomeDeferredRenderer : IDeferredRender
{
	Page Page { get; }
}
