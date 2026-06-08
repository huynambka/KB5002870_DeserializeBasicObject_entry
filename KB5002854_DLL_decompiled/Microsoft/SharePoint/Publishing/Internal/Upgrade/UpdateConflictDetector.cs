using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal class UpdateConflictDetector
{
	private Dictionary<SPContentTypeId, List<SPContentType>> dict = new Dictionary<SPContentTypeId, List<SPContentType>>();

	private static UpdateConflictDetector detector = new UpdateConflictDetector();

	public static UpdateConflictDetector Detector => detector;

	public bool ReportChange(SPContentType obj)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId id = obj.Id;
		List<SPContentType> list;
		if (!dict.ContainsKey(id))
		{
			list = new List<SPContentType>();
			dict.Add(id, list);
		}
		else
		{
			list = dict[id];
		}
		bool result = false;
		checked
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (object.ReferenceEquals(list[num], obj))
				{
					if (num == list.Count - 1)
					{
						break;
					}
					result = true;
				}
			}
			list.Add(obj);
			return result;
		}
	}
}
