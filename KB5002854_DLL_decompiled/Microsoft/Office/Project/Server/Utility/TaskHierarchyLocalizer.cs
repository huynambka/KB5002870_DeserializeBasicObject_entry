using System.Data;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility;

internal class TaskHierarchyLocalizer
{
	private class RightToLeftTaskHierarchyLocalizer : TaskHierarchyLocalizer
	{
		public RightToLeftTaskHierarchyLocalizer(string delimiter)
			: base(delimiter)
		{
		}

		protected override string[] SplitHierarchyStringIntoLines(string hierarchy)
		{
			return base.SplitHierarchyStringIntoLines(hierarchy).OfType<string>().Reverse()
				.ToArray();
		}
	}

	private string HierarchyDelimiter { get; set; }

	public ValueLocalizer Localizer { get; private set; }

	public static TaskHierarchyLocalizer GetInstance(ITextConvCultureProvider context)
	{
		return GetInstance(PSResourceManager.PSI.GetString("MYTASKS_TASK_HIERARCHY_DELIMITER"), context.LocaleCulture.TextInfo.IsRightToLeft);
	}

	public static TaskHierarchyLocalizer GetInstance(string delimiter, bool rightToLeft)
	{
		if (rightToLeft)
		{
			return new RightToLeftTaskHierarchyLocalizer(delimiter);
		}
		return new TaskHierarchyLocalizer(delimiter);
	}

	protected TaskHierarchyLocalizer(string delimiter)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		HierarchyDelimiter = delimiter;
		Localizer = new ValueLocalizer(LocalizeTaskHierarchy);
	}

	private string LocalizeTaskHierarchy(DataRow ignoredRow, object toConvert)
	{
		if (toConvert != null)
		{
			string text = toConvert.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				return BuildHierarchyString(SplitHierarchyStringIntoLines(text));
			}
		}
		return string.Empty;
	}

	private string BuildHierarchyString(string[] hierarchyLines)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (hierarchyLines.Length > 0)
		{
			stringBuilder.Append(hierarchyLines[0]);
			for (int i = 1; i < hierarchyLines.Length; i++)
			{
				stringBuilder.AppendFormat("{0}{1}", HierarchyDelimiter, hierarchyLines[i]);
			}
		}
		return stringBuilder.ToString();
	}

	protected virtual string[] SplitHierarchyStringIntoLines(string hierarchy)
	{
		return hierarchy.Split('\r');
	}
}
