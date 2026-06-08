using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000740 RID: 1856
	internal class SPAppPrerequisiteCollection
	{
		// Token: 0x0600486C RID: 18540 RVA: 0x00238B10 File Offset: 0x00236D10
		internal SPAppPrerequisiteCollection(string prerequisiteXml)
			: this(prerequisiteXml, false)
		{
		}

		// Token: 0x0600486D RID: 18541 RVA: 0x00238B1C File Offset: 0x00236D1C
		internal SPAppPrerequisiteCollection(string prerequisiteXml, bool shouldLog)
		{
			this.allPrerequisites = new List<SPAppPrerequisite>();
			base..ctor();
			if (string.IsNullOrWhiteSpace(prerequisiteXml))
			{
				throw new ArgumentNullException("prerequisiteXml");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[] { "<AppPrincipal><Internal /></AppPrincipal>" + prerequisiteXml });
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(SPAppManifest.XsdContent)))
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", xmlReader);
				XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
				xmlReaderSettings.XmlResolver = xmlSecureResolver;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				using (XmlReader xmlReader2 = XmlReader.Create(new StringReader(text), xmlReaderSettings))
				{
					XDocument xdocument = XDocument.Load(xmlReader2);
					XElement xelement = xdocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisites");
					this.allPrerequisites = new List<SPAppPrerequisite>();
					foreach (XElement xelement2 in xelement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisite"))
					{
						SPAppPrerequisite spappPrerequisite = new SPAppPrerequisite(xelement2, shouldLog);
						this.allPrerequisites.Add(spappPrerequisite);
					}
				}
			}
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x00238C98 File Offset: 0x00236E98
		internal SPAppPrerequisiteCollection(IEnumerable<string> capabilityIds, AppPrerequisiteType type)
			: this(capabilityIds, type, false)
		{
		}

		// Token: 0x0600486F RID: 18543 RVA: 0x00238CA4 File Offset: 0x00236EA4
		internal SPAppPrerequisiteCollection(IEnumerable<string> capabilityIds, AppPrerequisiteType type, bool shouldLog)
		{
			this.allPrerequisites = new List<SPAppPrerequisite>();
			base..ctor();
			this.allPrerequisites = new List<SPAppPrerequisite>();
			foreach (string text in capabilityIds)
			{
				this.allPrerequisites.Add(new SPAppPrerequisite(text, null, type, shouldLog));
			}
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x00238D18 File Offset: 0x00236F18
		internal SPAppPrerequisiteCollection()
		{
			this.allPrerequisites = new List<SPAppPrerequisite>();
			base..ctor();
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00238D2C File Offset: 0x00236F2C
		internal List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
		{
			List<SPCapability> list = new List<SPCapability>();
			if (this.allPrerequisites != null)
			{
				foreach (SPAppPrerequisite spappPrerequisite in this.allPrerequisites)
				{
					List<SPCapability> list2 = spappPrerequisite.CheckMissingCapabilities(prerequisitesCheckingContext);
					if (list2 != null)
					{
						list.AddRange(list2);
					}
				}
			}
			return list;
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x00238D9C File Offset: 0x00236F9C
		internal bool Exists(Predicate<SPAppPrerequisite> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			return this.allPrerequisites.Exists(match);
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00238DB8 File Offset: 0x00236FB8
		internal void Add(SPAppPrerequisite appPrerequisite)
		{
			this.allPrerequisites.Add(appPrerequisite);
		}

		// Token: 0x04002D52 RID: 11602
		private List<SPAppPrerequisite> allPrerequisites;
	}
}
