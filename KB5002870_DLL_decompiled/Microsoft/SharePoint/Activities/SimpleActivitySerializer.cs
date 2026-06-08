using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal class SimpleActivitySerializer : IActivitySerializer
{
	string IActivitySerializer.Serialize(ISPActivity activity, ActivityResource resource)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("\"id\":\"{0}\",", SPHttpUtility.EcmaScriptStringLiteralEncode(activity.ActivityId));
		AddActionFacets(stringBuilder, activity);
		ISPActivityUser actorUser = activity.ActorUser;
		if (actorUser != null)
		{
			stringBuilder.Append("\"actor\":{\"email\":\"");
			stringBuilder.Append(actorUser.LoginName);
			stringBuilder.Append("\"},");
		}
		if (activity.IsCoalesced)
		{
			stringBuilder.Append("\"isCoalesced\":{},");
		}
		stringBuilder.Append("\"times\":{\"recordedTime\":\"");
		stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(activity.RecordedTime));
		stringBuilder.Append('"');
		if (activity.LastRecordedTime.HasValue)
		{
			stringBuilder.Append(",\"lastRecordedTime\":\"");
			stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(activity.LastRecordedTime.Value));
			stringBuilder.Append("\"}");
		}
		else
		{
			stringBuilder.Append('}');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	private void AddActionFacets(StringBuilder sb, ISPActivity activity)
	{
		bool flag = false;
		sb.Append("\"action\":{");
		using (IEnumerator<SPActivityType> enumerator = activity.ActivityTypes.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				switch (enumerator.Current)
				{
				case SPActivityType.Add:
					if (flag)
					{
						sb.Append(',');
					}
					sb.Append("\"create\":{}");
					break;
				case SPActivityType.Edit:
					if (flag)
					{
						sb.Append(',');
					}
					sb.Append("\"edit\":{}");
					break;
				case SPActivityType.ChangeVersion:
					if (flag)
					{
						sb.Append(',');
					}
					sb.Append("\"version\":{}");
					break;
				case SPActivityType.Rename:
					if (flag)
					{
						sb.Append(',');
					}
					sb.Append("\"rename\":{}");
					break;
				case SPActivityType.AddComment:
					if (flag)
					{
						sb.Append(',');
					}
					sb.Append("\"comment\":{}");
					break;
				}
				flag = true;
			}
		}
		sb.Append("},");
	}
}
