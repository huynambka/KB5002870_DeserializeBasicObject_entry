using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LinkConverter : PCSTypeConverter<LinkConverter>
{
	private LinkConverter()
	{
	}

	internal override BaseValue Convert(object inputValue)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected I4, but got Unknown
		LinkValue linkValue = new LinkValue();
		linkValue.data = new List<Link>();
		if (!(inputValue is IEnumerable source))
		{
			return linkValue;
		}
		IEnumerable<TaskLink> enumerable = source.OfType<TaskLink>();
		foreach (TaskLink item in enumerable)
		{
			Link link = new Link();
			link.linkGuid = PSUtility.NewSequentialUid();
			link.linkType = (int)item.Type;
			link.predGuid = item.Key;
			if (item.LagDuration != null)
			{
				link.lag = item.LagDuration.Value;
				link.lagFormat = (int)item.LagDuration.Format;
			}
			linkValue.AddLink(link);
		}
		return linkValue;
	}

	internal override bool IsValid(Property property)
	{
		if (property.WinprojPid == 188743727 || property.WinprojPid == 188743728)
		{
			return true;
		}
		return false;
	}
}
