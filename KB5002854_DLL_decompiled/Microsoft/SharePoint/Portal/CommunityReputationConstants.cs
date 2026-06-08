using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal static class CommunityReputationConstants
{
	private static Dictionary<Guid, PeopleReputationScores> handlers = new Dictionary<Guid, PeopleReputationScores>();

	private static Dictionary<Guid, bool> achievementPointSystemSwitches = new Dictionary<Guid, bool>();

	internal static bool GetAchievementPointSystemEnabled(SPList list)
	{
		bool result = true;
		if (achievementPointSystemSwitches.ContainsKey(list.ParentWeb.ID))
		{
			result = achievementPointSystemSwitches[list.ParentWeb.ID];
		}
		else
		{
			object obj = list.RootFolder.Properties[CommunitiesConstants.achievementPointsEnabled];
			if (obj != null && bool.TryParse(obj.ToString(), out result))
			{
				ULS.SendTraceTag(3551966u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetAchievementPointSystemEnabled: Cannot parse/get achievementPointSystemEnabled property value.");
			}
			achievementPointSystemSwitches.Add(list.ParentWeb.ID, result);
		}
		return result;
	}

	internal static void SetAchievementPointSystemEnabled(SPList list, bool achievementPointSystemEnabled)
	{
		if (achievementPointSystemSwitches.ContainsKey(list.ParentWeb.ID))
		{
			achievementPointSystemSwitches[list.ParentWeb.ID] = achievementPointSystemEnabled;
			return;
		}
		bool result = true;
		object obj = list.RootFolder.Properties[CommunitiesConstants.achievementPointsEnabled];
		if (obj != null && !bool.TryParse(obj.ToString(), out result))
		{
			ULS.SendTraceTag(3551967u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.SetAchievementPointSystemEnabled: Cannot parse/get achievementPointSystemEnabled property value.");
		}
		achievementPointSystemSwitches.Add(list.ParentWeb.ID, result);
	}

	internal static PeopleReputationScores GetPeopleReputationScores(SPList list)
	{
		if (handlers.ContainsKey(list.ParentWeb.ID))
		{
			return handlers[list.ParentWeb.ID];
		}
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		object obj = list.RootFolder.Properties[CommunitiesConstants.achievementPoints];
		if (obj != null)
		{
			string[] array = obj.ToString().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length == 4)
			{
				if (!int.TryParse(array[0], out result))
				{
					ULS.SendTraceTag(3551968u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetPeopleReputationScores: Invalid achievement point value: {0}", array[0]);
				}
				if (!int.TryParse(array[1], out result2))
				{
					ULS.SendTraceTag(3551969u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetPeopleReputationScores: Invalid achievement point value: {0}", array[1]);
				}
				if (!int.TryParse(array[2], out result3))
				{
					ULS.SendTraceTag(3551970u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetPeopleReputationScores: Invalid achievement point value: {0}", array[2]);
				}
				if (!int.TryParse(array[3], out result4))
				{
					ULS.SendTraceTag(3551971u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetPeopleReputationScores: Invalid achievement point value: {0}", array[3]);
				}
			}
			else
			{
				ULS.SendTraceTag(3552000u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityReputationConstants.GetPeopleReputationScores: Invalid or missing achievement points property set: {0}", (array == null) ? string.Empty : string.Join(",", array));
			}
		}
		PeopleReputationScores peopleReputationScores = new PeopleReputationScores(result, result2, result3, result4);
		handlers.Add(list.ParentWeb.ID, peopleReputationScores);
		return peopleReputationScores;
	}

	internal static void SetPeopleReputationScores(SPList list, int newPost, int reply, int votedUp, int bested)
	{
		if (handlers.ContainsKey(list.ParentWeb.ID))
		{
			PeopleReputationScores value = handlers[list.ParentWeb.ID];
			value.NewPost = newPost;
			value.Reply = reply;
			value.VotedUp = votedUp;
			value.Bested = bested;
			handlers[list.ParentWeb.ID] = value;
		}
		else
		{
			handlers.Add(list.ParentWeb.ID, new PeopleReputationScores(newPost, reply, votedUp, bested));
		}
	}
}
