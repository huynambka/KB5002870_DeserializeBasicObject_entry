using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342B RID: 13355
	internal abstract class XmlBuilderBase<T> : IXmlBuilder<T>
	{
		// Token: 0x0601F291 RID: 127633 RVA: 0x00AB71D0 File Offset: 0x00AB53D0
		public Stream BuildXmlStream(T inputData)
		{
			XmlDocument xmlDocument = this.BuildXml(inputData);
			Stream stream;
			if (XmlBuilderBase<T>.DisableOfficeMain3410015Fix)
			{
				stream = new MemoryStream();
			}
			else
			{
				stream = new SPChunkedStream();
			}
			xmlDocument.Save(stream);
			stream.Seek(0L, SeekOrigin.Begin);
			return stream;
		}

		// Token: 0x0601F292 RID: 127634 RVA: 0x00AB720E File Offset: 0x00AB540E
		public XmlDocument BuildXmlDocument(T inputData)
		{
			return this.BuildXml(inputData);
		}

		// Token: 0x0601F293 RID: 127635
		protected abstract XmlDocument BuildXml(T inputData);

		// Token: 0x1700A097 RID: 41111
		// (get) Token: 0x0601F294 RID: 127636 RVA: 0x00AB7217 File Offset: 0x00AB5417
		private static bool DisableOfficeMain3410015Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(XmlBuilderBase<T>.s_DisableOfficeMain3410015Fix, "02/09/2018", "DisableOfficeMain3410015Fix");
			}
		}

		// Token: 0x04019A28 RID: 105000
		private static Guid s_DisableOfficeMain3410015Fix = new Guid("C00B4924-B5AB-4772-9D14-7AFDAA5BAC0B");
	}
}
