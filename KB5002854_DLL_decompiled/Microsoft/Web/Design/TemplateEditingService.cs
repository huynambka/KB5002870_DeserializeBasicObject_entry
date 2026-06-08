using System;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;

namespace Microsoft.Web.Design;

internal sealed class TemplateEditingService : ITemplateEditingService, IDisposable
{
	private IServiceProvider _serviceProvider;

	bool ITemplateEditingService.SupportsNestedTemplateEditing => true;

	internal TemplateEditingService(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public void Dispose()
	{
		_serviceProvider = null;
	}

	ITemplateEditingFrame ITemplateEditingService.CreateFrame(TemplatedControlDesigner designer, string frameName, string[] templateNames)
	{
		return ((ITemplateEditingService)this).CreateFrame(designer, frameName, templateNames, (Style)null, (Style[])null);
	}

	ITemplateEditingFrame ITemplateEditingService.CreateFrame(TemplatedControlDesigner designer, string frameName, string[] templateNames, Style controlStyle, Style[] templateStyles)
	{
		if (designer == null)
		{
			throw new ArgumentNullException("designer");
		}
		if (frameName == null || frameName.Length == 0)
		{
			throw new ArgumentNullException("frameName");
		}
		if (templateNames == null || templateNames.Length == 0)
		{
			throw new ArgumentNullException("templateNames");
		}
		return new TemplateEditingFrame(frameName, templateNames, controlStyle, templateStyles);
	}

	string ITemplateEditingService.GetContainingTemplateName(Control control)
	{
		return null;
	}
}
