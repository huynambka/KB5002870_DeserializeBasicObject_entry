using System;
using System.Collections;
using System.Reflection;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationRuntime;

public sealed class SPPageControlBuilderInterceptor : ControlBuilderInterceptor
{
	public override void PreControlBuilderInit(ControlBuilder controlBuilder, TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string id, IDictionary attributes, IDictionary additionalState)
	{
		if (type != null)
		{
			try
			{
				FieldInfo field = parser.GetType().GetField("_pageParserFilter", BindingFlags.Instance | BindingFlags.NonPublic);
				if (field == null)
				{
					return;
				}
				PageParserFilter pageParserFilter = (PageParserFilter)field.GetValue(parser);
				if (pageParserFilter == null)
				{
					return;
				}
				if (!pageParserFilter.AllowControl(type, controlBuilder))
				{
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", type.FullName));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(592064536u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Control should be blocked. Type: {0} TagName: {1}, Exception: {2}", type.FullName, tagName, ex.ToString());
				throw;
			}
		}
		base.PreControlBuilderInit(controlBuilder, parser, parentBuilder, type, tagName, id, attributes, additionalState);
	}
}
