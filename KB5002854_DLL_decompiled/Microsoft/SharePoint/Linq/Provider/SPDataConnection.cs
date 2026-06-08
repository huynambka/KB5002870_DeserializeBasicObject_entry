using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq.Provider;

internal abstract class SPDataConnection : IDisposable
{
	public abstract string DefaultWebUrl { get; }

	public abstract string DefaultWebName { get; }

	public abstract SPDataList GetList(string url, string listName);

	public abstract SPDataList GetList(string url, string newListName, string oldListName);

	public abstract DataFile GetAttachment(string listName, int itemId, string name);

	public abstract IEnumerable<SPDataList> GetLists();

	public abstract IEnumerable<SPDataField> GetFields();

	public abstract IEnumerable<SPDataContentType> GetContentTypes();

	public abstract void Dispose(bool disposing);

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	~SPDataConnection()
	{
		Dispose(disposing: false);
	}
}
