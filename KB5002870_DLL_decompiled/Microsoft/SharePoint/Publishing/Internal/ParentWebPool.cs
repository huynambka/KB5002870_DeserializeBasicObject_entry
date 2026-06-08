using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class ParentWebPool : IDisposable
{
	private Dictionary<Guid, SPWeb> parentWebs;

	public void Close()
	{
		if (parentWebs != null)
		{
			foreach (SPWeb value in parentWebs.Values)
			{
				if (value != null && (SPContext.Current == null || SPContext.Current.Web != value))
				{
					value.Dispose();
				}
			}
		}
		parentWebs = null;
	}

	public SPWeb GetParentWeb(SPWeb web)
	{
		if (parentWebs == null)
		{
			parentWebs = new Dictionary<Guid, SPWeb>();
		}
		SPWeb val;
		if (parentWebs.ContainsKey(web.ID))
		{
			val = parentWebs[web.ID];
		}
		else
		{
			val = web.ParentWeb;
			parentWebs[web.ID] = val;
		}
		return val;
	}

	public void Dispose()
	{
		Close();
	}
}
