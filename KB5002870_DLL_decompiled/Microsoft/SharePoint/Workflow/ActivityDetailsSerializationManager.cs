using System;
using System.Collections.Generic;
using System.Text;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow;

internal class ActivityDetailsSerializationManager
{
	private Dictionary<string, string> _detailsByName;

	private ActivityDetailsSerializationProvider _serializationProvider;

	internal static string ACTIVITY_DETAILS_DELIMITER = "\n";

	internal static string VISIO_SHAPEGUID = "ShapeGuid";

	internal Dictionary<string, string> DetailsByName => _detailsByName;

	internal ActivityDetailsSerializationProvider SerializationProvider => _serializationProvider;

	internal ActivityDetailsSerializationManager()
		: this(new ActivityDetailsCSVProvider())
	{
	}

	internal ActivityDetailsSerializationManager(ActivityDetailsSerializationProvider provider)
	{
		_detailsByName = new Dictionary<string, string>();
		_serializationProvider = provider;
	}

	internal string GetActivityDetails(Activity activity)
	{
		if (activity == null)
		{
			return null;
		}
		string empty = string.Empty;
		try
		{
			empty = GetActivityDetailsForActivity(activity);
			if (!(activity is CompositeActivity compositeActivity))
			{
				return empty;
			}
			StringBuilder stringBuilder = new StringBuilder(empty);
			foreach (Activity activity2 in compositeActivity.Activities)
			{
				stringBuilder.Append(ACTIVITY_DETAILS_DELIMITER).Append(GetActivityDetails(activity2));
			}
			return stringBuilder.ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	internal string GetActivityDetailsForActivity(Activity activity)
	{
		string text = SerializationProvider.SerializeActivityDetails(activity);
		DetailsByName[activity.Name] = text;
		return text;
	}
}
