using System.Threading;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class ResponseCacheItem
{
	private readonly string key;

	private readonly long pageId;

	private readonly RasterPageTag entityTag;

	private readonly Bundle bundle;

	private CommentManager commentManager;

	private int pageItemCount;

	public string Key => key;

	public long PageId => pageId;

	public RasterPageTag EntityTag => entityTag;

	public Bundle Bundle => bundle;

	public CommentManager CommentManager
	{
		get
		{
			return commentManager;
		}
		set
		{
			commentManager = value;
		}
	}

	public ResponseCacheItem(string key, long pageId, RasterPageTag entityTag, Bundle bundle, CommentManager commentManager)
	{
		this.key = key;
		this.pageId = pageId;
		this.entityTag = entityTag;
		this.bundle = bundle;
		this.commentManager = commentManager;
		pageItemCount = checked(((bundle != null) ? 5 : 0) + 1);
	}

	public void ReleasePageItem()
	{
		int num = Interlocked.Decrement(ref pageItemCount);
		if (num <= 0)
		{
			ResponseCache.Remove(key);
		}
	}
}
