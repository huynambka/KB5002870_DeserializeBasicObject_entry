using System;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class AccessControlListMaterializer : IAccessControlListMaterializer
{
	private static readonly AccessControlListMaterializer instance = new AccessControlListMaterializer();

	private uint cacheInvalidateStamp;

	public static IAccessControlListMaterializer Value => instance;

	public uint CacheInvalidationStamp => cacheInvalidateStamp;

	protected AccessControlListMaterializer()
	{
	}

	public void InvalidateCache()
	{
		checked
		{
			if (cacheInvalidateStamp < uint.MaxValue)
			{
				cacheInvalidateStamp++;
			}
			else
			{
				cacheInvalidateStamp = 0u;
			}
		}
	}

	public IAccessControlList GetAccessControlListForObject(uint metadataObjectId, Type metadataObjectType)
	{
		return new BdcAccessControlList(metadataObjectId, SqlSessionProvider.Instance().GetSqlSession());
	}
}
