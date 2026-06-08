using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378E RID: 14222
	internal static class ODataReaderEx
	{
		// Token: 0x06020F55 RID: 134997 RVA: 0x00B6A3D4 File Offset: 0x00B685D4
		internal static ODataItemEx GetODataItemEx(ODataReader reader)
		{
			ODataItemEx odataItemEx = null;
			Stack<ODataItemEx> stack = new Stack<ODataItemEx>();
			Stack<ODataNavigationLink> stack2 = new Stack<ODataNavigationLink>();
			int num = 0;
			while (reader.Read())
			{
				if (num > 2)
				{
					throw new RuntimeException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ODataSystemUtility_ResponseUnsupportedDepth"), new object[] { 2 }));
				}
				switch (reader.State)
				{
				case ODataReaderState.FeedStart:
				{
					ODataFeed odataFeed = (ODataFeed)reader.Item;
					odataItemEx = new ODataFeedEx(odataFeed);
					stack.Push(odataItemEx);
					break;
				}
				case ODataReaderState.FeedEnd:
				{
					ODataFeed odataFeed2 = (ODataFeed)reader.Item;
					odataItemEx = stack.Pop();
					((ODataFeedEx)odataItemEx).Feed = odataFeed2;
					if (stack2.Count > 0)
					{
						odataItemEx.NavigationLink = stack2.Peek();
					}
					if (stack.Count > 0)
					{
						stack.Peek().AddChildItem(odataItemEx);
					}
					break;
				}
				case ODataReaderState.EntryStart:
				{
					ODataEntry odataEntry = (ODataEntry)reader.Item;
					odataItemEx = new ODataEntryEx(odataEntry);
					stack.Push(odataItemEx);
					num++;
					break;
				}
				case ODataReaderState.EntryEnd:
				{
					ODataEntry odataEntry2 = (ODataEntry)reader.Item;
					odataItemEx = stack.Pop();
					num--;
					((ODataEntryEx)odataItemEx).Entry = odataEntry2;
					if (stack2.Count > 0)
					{
						odataItemEx.NavigationLink = stack2.Peek();
					}
					if (stack.Count > 0)
					{
						stack.Peek().AddChildItem(odataItemEx);
					}
					break;
				}
				case ODataReaderState.NavigationLinkStart:
					stack2.Push((ODataNavigationLink)reader.Item);
					break;
				case ODataReaderState.NavigationLinkEnd:
					stack2.Pop();
					break;
				}
			}
			return odataItemEx;
		}

		// Token: 0x0401AB9E RID: 109470
		internal const int MaxDepthForInlineExpansion = 1;
	}
}
