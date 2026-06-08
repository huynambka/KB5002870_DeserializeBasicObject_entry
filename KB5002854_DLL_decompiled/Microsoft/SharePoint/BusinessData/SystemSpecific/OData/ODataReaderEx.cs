using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataReaderEx
{
	internal const int MaxDepthForInlineExpansion = 1;

	internal static ODataItemEx GetODataItemEx(ODataReader reader)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected I4, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		ODataItemEx oDataItemEx = null;
		Stack<ODataItemEx> stack = new Stack<ODataItemEx>();
		Stack<ODataNavigationLink> stack2 = new Stack<ODataNavigationLink>();
		int num = 0;
		while (reader.Read())
		{
			if (num > 2)
			{
				throw new RuntimeException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ODataSystemUtility_ResponseUnsupportedDepth"), new object[1] { 2 }));
			}
			ODataReaderState state = reader.State;
			switch (state - 1)
			{
			case 0:
			{
				ODataFeed feed2 = (ODataFeed)reader.Item;
				oDataItemEx = new ODataFeedEx(feed2);
				stack.Push(oDataItemEx);
				break;
			}
			case 1:
			{
				ODataFeed feed = (ODataFeed)reader.Item;
				oDataItemEx = stack.Pop();
				((ODataFeedEx)oDataItemEx).Feed = feed;
				if (stack2.Count > 0)
				{
					oDataItemEx.NavigationLink = stack2.Peek();
				}
				if (stack.Count > 0)
				{
					stack.Peek().AddChildItem(oDataItemEx);
				}
				break;
			}
			case 2:
			{
				ODataEntry entry2 = (ODataEntry)reader.Item;
				oDataItemEx = new ODataEntryEx(entry2);
				stack.Push(oDataItemEx);
				num++;
				break;
			}
			case 3:
			{
				ODataEntry entry = (ODataEntry)reader.Item;
				oDataItemEx = stack.Pop();
				num--;
				((ODataEntryEx)oDataItemEx).Entry = entry;
				if (stack2.Count > 0)
				{
					oDataItemEx.NavigationLink = stack2.Peek();
				}
				if (stack.Count > 0)
				{
					stack.Peek().AddChildItem(oDataItemEx);
				}
				break;
			}
			case 4:
				stack2.Push((ODataNavigationLink)reader.Item);
				break;
			case 5:
				stack2.Pop();
				break;
			}
		}
		return oDataItemEx;
	}
}
