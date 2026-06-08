using System;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class WebPartAdderExtensionElement : SPElementDefinition
{
	private Type type;

	public static string RootTag => "WebPartAdderExtension";

	public Type Type
	{
		get
		{
			if (type == null)
			{
				string text = GetRootAttrVal("Class");
				string rootAttrVal = GetRootAttrVal("Assembly");
				if (!string.IsNullOrEmpty(text))
				{
					if (!string.IsNullOrEmpty(rootAttrVal))
					{
						text = text + ", " + rootAttrVal;
					}
					type = Type.GetType(text);
				}
			}
			return type;
		}
	}

	public WebPartGallerySource Instantiate(Page page)
	{
		if (Type == null || !typeof(WebPartGallerySource).IsAssignableFrom(Type))
		{
			return null;
		}
		try
		{
			ConstructorInfo constructor = Type.GetConstructor(new Type[1] { typeof(Page) });
			if (constructor != null)
			{
				return (WebPartGallerySource)constructor.Invoke(new object[1] { page });
			}
			constructor = Type.GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				return (WebPartGallerySource)constructor.Invoke(null);
			}
		}
		catch
		{
		}
		return null;
	}

	internal override void Validate()
	{
		base.Validate();
		if (Type != null && !typeof(WebPartGallerySource).IsAssignableFrom(Type))
		{
			throw new WebPartPageUserException(SPResource.GetString("WebPartAdder_BadType", base.FeatureDefinition.GetTitle(CultureInfo.CurrentCulture), base.FeatureDefinition.FeatureId.ToString(), GetRootAttrVal("Class")));
		}
	}
}
