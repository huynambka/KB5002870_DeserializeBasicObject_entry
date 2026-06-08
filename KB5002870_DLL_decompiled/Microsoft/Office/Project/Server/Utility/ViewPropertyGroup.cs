using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Utility;

internal class ViewPropertyGroup : IViewPropertyGroup, IPropertyGroup
{
	[PWAProperty(PersistenceType.IfChanged)]
	public int ZoomLevel { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public int DividerPosition { get; set; }

	public string[] GroupBy
	{
		get
		{
			IEnumerable<string> source = new string[3] { GroupBy0, GroupBy1, GroupBy2 }.Where((string str) => !string.IsNullOrEmpty(str));
			if (!source.Any())
			{
				return null;
			}
			return source.ToArray();
		}
	}

	[PWAProperty(PersistenceType.IfChanged)]
	public string GroupBy0 { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string GroupBy1 { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string GroupBy2 { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string SortBy { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public int SortByOrder { get; set; }

	[PWAProperty(PersistenceType.Always)]
	public Guid TimeStampUID { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public IEnumerable<PWAViewReportField> Fields { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string FilterXml { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid GroupSchemeUID { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid GanttSchemeUID { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public int ViewOutlineLevel { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string FilterBy { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string SelectedFilterId { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool FilterByRBS { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public string JsGridFields { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string ViewName { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid ViewUID { get; set; }

	public ViewPropertyGroup()
	{
		JsGridFields = string.Empty;
		ZoomLevel = 3;
	}
}
