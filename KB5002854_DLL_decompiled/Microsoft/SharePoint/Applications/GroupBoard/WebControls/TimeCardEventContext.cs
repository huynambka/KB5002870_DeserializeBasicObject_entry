using System;
using System.Web.UI.HtmlControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

internal class TimeCardEventContext
{
	private TimeCardInputContainer container;

	private string id;

	private string field;

	public TimeCardEventContext(TimeCardInputContainer container, string id, string field)
	{
		this.container = container;
		this.id = id;
		this.field = field;
	}

	public void RegisterHiddenEventHandler()
	{
		if (container == null)
		{
			return;
		}
		HtmlInputHidden control = container.GetControl<HtmlInputHidden>(id);
		if (control != null)
		{
			control.ServerChange += delegate(object o, EventArgs e)
			{
				container.OnChangeHidden(o, e, field, id);
			};
		}
	}

	public void RegisterTextEventHandler()
	{
		if (container == null)
		{
			return;
		}
		HtmlInputText control = container.GetControl<HtmlInputText>(id);
		if (control != null)
		{
			control.ServerChange += delegate(object o, EventArgs e)
			{
				container.OnChangeText(o, e, field, id);
			};
		}
	}

	public void RegisterSelectEventHandler()
	{
		if (container == null)
		{
			return;
		}
		HtmlSelect control = container.GetControl<HtmlSelect>(id);
		if (control != null)
		{
			control.ServerChange += delegate(object o, EventArgs e)
			{
				container.OnChangeSelect(o, e, field, id);
			};
		}
	}
}
