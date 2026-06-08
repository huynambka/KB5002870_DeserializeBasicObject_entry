using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class GroupingUtilities
{
	private static readonly string[] _groupSettingsColorMap = new string[16]
	{
		"#FFF6C1", "#D2EEFF", "#D3F5CC", "#E1E3FA", "#FFE6DA", "#7FD2EC", "#B2E9FE", "#F2B3FF", "#A3B0BF", "#FAE032",
		"#FD9F08", "#4E97D5", "#AF6EF2", "#62CE33", "#72808F", "#000000"
	};

	internal static IEnumerable<object> GetGroupingGridRowStyleIds(Guid groupSchemeUid)
	{
		if (groupSchemeUid.Equals(Guid.Empty))
		{
			return new object[0];
		}
		return Enumerable.Range(0, 4).Select((Func<int, object>)((int idx) => "Grp" + idx)).ToArray();
	}

	internal static void RegisterGroupingGridRowStyles(GroupSettingsDataSet dataSet, Guid groupSchemeUid, GridSerializer gs)
	{
		if (!groupSchemeUid.Equals(Guid.Empty))
		{
			(from dr in dataSet.GroupSettings.Rows.OfType<GroupSettingsDataSet.GroupSettingsRow>()
				where dr.WGROUP_SCHEME_UID.Equals(groupSchemeUid)
				orderby dr.WGROUP_STYLE_ID
				select dr).Apply(delegate(GroupSettingsDataSet.GroupSettingsRow dr, int idx)
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Expected O, but got Unknown
				IDictionary<string, CellStyle> cellStyles = gs.CellStyles;
				string key = "Grp" + idx;
				CellStyle val = new CellStyle();
				val.BackgroundColor = _groupSettingsColorMap[dr.WGROUP_ROW_COLOR];
				val.TextColor = _groupSettingsColorMap[dr.WGROUP_TEXT_COLOR];
				val.FontWeight = ((dr.WGROUP_FONT_STYLE == 1 || dr.WGROUP_FONT_STYLE == 4) ? "bold" : null);
				val.FontStyle = ((dr.WGROUP_FONT_STYLE == 2 || dr.WGROUP_FONT_STYLE == 4) ? "italic" : null);
				cellStyles[key] = val;
			});
		}
	}
}
