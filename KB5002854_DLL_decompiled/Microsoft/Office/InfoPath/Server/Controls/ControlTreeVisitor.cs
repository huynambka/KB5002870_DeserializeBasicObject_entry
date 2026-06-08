using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ControlTreeVisitor
{
	internal virtual void VisitControl(BaseControl control)
	{
		control.OnControlTreeVisit(this);
		if (control is LeafControl control2)
		{
			VisitLeafControl(control2);
		}
		else if (control is CollectionControl control3)
		{
			VisitCollectionControl(control3);
		}
		else if (control is ContainerControl control4)
		{
			VisitContainerControl(control4);
		}
	}

	internal virtual void VisitLeafControl(LeafControl control)
	{
	}

	internal virtual void VisitCollectionControl(CollectionControl control)
	{
		VisitControl(control.ContainerControl);
	}

	internal virtual void VisitContainerControl(ContainerControl control)
	{
		foreach (SnippetElement childSnippetElement in control.SnippetElement.ChildSnippetElements)
		{
			VisitControl(childSnippetElement.BaseControl);
		}
	}
}
