using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ObjectLinkProviderDal : ObjectLinkProviderDalBase
{
	internal ObjectLinkProviderDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}
}
