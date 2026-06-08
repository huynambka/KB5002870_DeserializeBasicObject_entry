using System;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02002405 RID: 9221
	internal class WebPartAdderExtensionElement : SPElementDefinition
	{
		// Token: 0x17006CA1 RID: 27809
		// (get) Token: 0x06016AA8 RID: 92840 RVA: 0x008A8B38 File Offset: 0x008A6D38
		public static string RootTag
		{
			get
			{
				return "WebPartAdderExtension";
			}
		}

		// Token: 0x17006CA2 RID: 27810
		// (get) Token: 0x06016AA9 RID: 92841 RVA: 0x008A8B40 File Offset: 0x008A6D40
		public Type Type
		{
			get
			{
				if (this.type == null)
				{
					string text = base.GetRootAttrVal("Class");
					string rootAttrVal = base.GetRootAttrVal("Assembly");
					if (!string.IsNullOrEmpty(text))
					{
						if (!string.IsNullOrEmpty(rootAttrVal))
						{
							text = text + ", " + rootAttrVal;
						}
						this.type = Type.GetType(text);
					}
				}
				return this.type;
			}
		}

		// Token: 0x06016AAA RID: 92842 RVA: 0x008A8BA4 File Offset: 0x008A6DA4
		public WebPartGallerySource Instantiate(Page page)
		{
			if (this.Type == null || !typeof(WebPartGallerySource).IsAssignableFrom(this.Type))
			{
				return null;
			}
			try
			{
				ConstructorInfo constructorInfo = this.Type.GetConstructor(new Type[] { typeof(Page) });
				if (constructorInfo != null)
				{
					return (WebPartGallerySource)constructorInfo.Invoke(new object[] { page });
				}
				constructorInfo = this.Type.GetConstructor(Type.EmptyTypes);
				if (constructorInfo != null)
				{
					return (WebPartGallerySource)constructorInfo.Invoke(null);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06016AAB RID: 92843 RVA: 0x008A8C60 File Offset: 0x008A6E60
		internal override void Validate()
		{
			base.Validate();
			if (this.Type != null && !typeof(WebPartGallerySource).IsAssignableFrom(this.Type))
			{
				throw new WebPartPageUserException(SPResource.GetString("WebPartAdder_BadType", new object[]
				{
					base.FeatureDefinition.GetTitle(CultureInfo.CurrentCulture),
					base.FeatureDefinition.FeatureId.ToString(),
					base.GetRootAttrVal("Class")
				}));
			}
		}

		// Token: 0x0400E800 RID: 59392
		private Type type;
	}
}
