using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000266 RID: 614
	internal class SimpleActivitySerializer : IActivitySerializer
	{
		// Token: 0x06001F5A RID: 8026 RVA: 0x001D360C File Offset: 0x001D180C
		string IActivitySerializer.Serialize(ISPActivity activity, ActivityResource resource)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("\"id\":\"{0}\",", SPHttpUtility.EcmaScriptStringLiteralEncode(activity.ActivityId));
			this.AddActionFacets(stringBuilder, activity);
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
			if (activity.LastRecordedTime != null)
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

		// Token: 0x06001F5B RID: 8027 RVA: 0x001D3704 File Offset: 0x001D1904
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
					case SPActivityType.Rename:
						if (flag)
						{
							sb.Append(',');
						}
						sb.Append("\"rename\":{}");
						break;
					case SPActivityType.ChangeVersion:
						if (flag)
						{
							sb.Append(',');
						}
						sb.Append("\"version\":{}");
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
}
