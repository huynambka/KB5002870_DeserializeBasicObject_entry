using System;
using System.Collections.Specialized;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Query;

namespace Microsoft.Vroom.Extensions;

public static class SPListItemCollectionPositionExtensions
{
	private static readonly Guid GenerateObfuscatedSkipTokenKillSwitch = Guid.Parse("559d18a7-c3e6-4f5e-b96d-3b1b33f8f214");

	public static SkipToken CreateSkipToken(this SPListItemCollectionPosition position)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		if (!Selma.Get<IFeatureHelper>().IsKilled(GenerateObfuscatedSkipTokenKillSwitch, "20180116", "GenerateObfuscatedSkipTokenKillSwitch"))
		{
			ListDictionary pagingDict = position.PagingDict;
			if (pagingDict.Contains("p_FileDirRef"))
			{
				pagingDict.Remove("p_FileDirRef");
			}
			if (pagingDict.Contains("RootFolder"))
			{
				pagingDict.Remove("RootFolder");
			}
			return new SkipToken(position.SerializePagingInfo(), (int?)null);
		}
		return new SkipToken(position.PagingInfo, (int?)null);
	}
}
