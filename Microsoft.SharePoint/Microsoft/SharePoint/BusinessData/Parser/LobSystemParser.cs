using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036B2 RID: 14002
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class LobSystemParser
	{
		// Token: 0x0602071F RID: 132895 RVA: 0x00B3C8C4 File Offset: 0x00B3AAC4
		internal static TLobSystem ReadXml<TLobSystem, TLobSystemInstance, TEntity>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, LobSystemParser.CreateLobSystem<TLobSystem> creationDelegate, LobSystemParser.ReadLobSystemResources<TLobSystem> postCreationDelegate, FindMetadataObject<TLobSystem> findOldDuplicateLobSystem, ReadChildData<TLobSystem, TLobSystemInstance> readLobSystemInstancesDelegate, ReadChildData<TLobSystem, TEntity> readEntitiesDelegate, LobSystemParser.GetApplicationServerLobSystemStructDelegate<TLobSystem> getAppServerLob, bool sliced, out bool duplicateLobDetected)
		{
			TLobSystem tlobSystem = default(TLobSystem);
			duplicateLobDetected = false;
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("LobSystem") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"LobSystem",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			SystemType systemType = (SystemType)0;
			try
			{
				systemType = (SystemType)Enum.Parse(typeof(SystemType), attribute);
			}
			catch (ArgumentException)
			{
				MetadataObjectParser.ResolveInvalidAttribute("Type", attribute, xmlReader, context);
			}
			if (systemType == (SystemType)0)
			{
				throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelParser_ModelInsteadOfResource"), context);
			}
			bool flag2 = SPFarm.Local.ServerDebugFlags.Contains(57007);
			bool flag3 = SPFarm.Local.ServerDebugFlags.Contains(57008);
			if (systemType == SystemType.DotNetAssembly && !flag2)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_DotNetAssemblyTypeNotSupported"));
			}
			if (systemType == SystemType.WebService && !flag3)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_WebServiceTypeNotSupported"));
			}
			tlobSystem = creationDelegate(text, text2, flag, systemType);
			xmlReader.Read();
			if (!postCreationDelegate(tlobSystem, text))
			{
				tlobSystem = findOldDuplicateLobSystem(text);
				if (tlobSystem != null)
				{
					duplicateLobDetected = true;
					ILobSystemStruct lobSystemStruct = getAppServerLob(tlobSystem);
					ProxyAssemblyCache.Value.RemoveAssembly(lobSystemStruct);
				}
				if (xmlReader.Name.Equals("Proxy"))
				{
					xmlReader.Skip();
				}
				if (xmlReader.Name.Equals("LobSystemInstances"))
				{
					xmlReader.Skip();
				}
			}
			if ((packageContents & (PackageContents.Model | PackageContents.InlineProxies)) == (PackageContents.Model | PackageContents.InlineProxies))
			{
				if (xmlReader.Name.Equals("Proxy"))
				{
					if (!sliced)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxies"), "packageContents");
					}
					if (!xmlReader.IsEmptyElement)
					{
						if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, false))
						{
							throw new AccessDeniedException(ExceptionHelper.Instance.GetLocalizedMessage(StandardExceptionMessageTags.AccessDeniedException));
						}
						byte[] array = Convert.FromBase64String(xmlReader.ReadElementString());
						MemoryStream memoryStream = new MemoryStream(array);
						int num = memoryStream.ReadByte() + memoryStream.ReadByte() * 256;
						byte[] array2 = new byte[num];
						memoryStream.Read(array2, 0, num);
						byte[] array3 = new byte[array.Length - 2 - num];
						memoryStream.Read(array3, 0, array3.Length);
						memoryStream.Close();
						ProxyGenerationResult proxyGenerationResult = new ProxyGenerationResult();
						proxyGenerationResult.CompiledBytes = array3;
						proxyGenerationResult.Fingerprint = array2;
						ILobSystemStruct lobSystemStruct2 = getAppServerLob(tlobSystem);
						if (!ProxyAssemblyCache.Value.SetProxyAssembly(lobSystemStruct2, proxyGenerationResult))
						{
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_IgnoringProxy"), new object[] { text }));
						}
					}
					else
					{
						xmlReader.ReadElementString();
					}
				}
			}
			else if (xmlReader.Name.Equals("Proxy"))
			{
				xmlReader.Skip();
			}
			while (!xmlReader.Name.Equals("LobSystemInstances") && !xmlReader.Name.Equals("Entities") && xmlReader.Name.Equals("LobSystem") && xmlReader.NodeType == XmlNodeType.EndElement && !xmlReader.EOF)
			{
				xmlReader.Read();
			}
			LobSystemParser.ReadChildren<TLobSystem, TLobSystemInstance, TEntity>(xmlReader, tlobSystem, context, packageContents, readLobSystemInstancesDelegate, readEntitiesDelegate);
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return tlobSystem;
		}

		// Token: 0x06020720 RID: 132896 RVA: 0x00B3CCE4 File Offset: 0x00B3AEE4
		private static void ReadChildren<TLobSystem, TLobSystemInstance, TEntity>(XmlReader xmlReader, TLobSystem lobSystem, ParseContext context, PackageContents packageContents, ReadChildData<TLobSystem, TLobSystemInstance> readLobSystemInstancesDelegate, ReadChildData<TLobSystem, TEntity> readEntitiesDelegate)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("LobSystemInstances"))
			{
				xmlReader.Read();
				do
				{
					readLobSystemInstancesDelegate(lobSystem);
				}
				while (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("LobSystemInstances") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name.Equals("Entities"))
			{
				xmlReader.Read();
				do
				{
					readEntitiesDelegate(lobSystem);
				}
				while (xmlReader.Name.Equals("Entity") && xmlReader.NodeType == XmlNodeType.Element);
				if (xmlReader.Name.Equals("Entities") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
					xmlReader.Read();
				}
			}
		}

		// Token: 0x06020721 RID: 132897 RVA: 0x00B3CDFC File Offset: 0x00B3AFFC
		internal static TLobSystem MergeXml<TLobSystem, TLobSystemInstance, TEntity>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TLobSystem> findLobSystemDelegate, ReadResources<TLobSystem> postMergeDelegate, ReadChildData<TLobSystem, TLobSystemInstance> readLobSystemInstancesDelegate, ReadChildData<TLobSystem, TEntity> readEntitiesDelegate) where TLobSystem : IParseContextLobSystem
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			TLobSystem tlobSystem = default(TLobSystem);
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name == null || !xmlReader.Name.Equals("LobSystem") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageRootInvalid"), new object[]
				{
					"LobSystem",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					xmlReader.Name,
					xmlReader.NamespaceURI
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			tlobSystem = findLobSystemDelegate(text);
			if (tlobSystem == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TLobSystem).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(tlobSystem);
			LobSystemParser.ReadChildren<TLobSystem, TLobSystemInstance, TEntity>(xmlReader, tlobSystem, context, packageContents, readLobSystemInstancesDelegate, readEntitiesDelegate);
			return tlobSystem;
		}

		// Token: 0x020036B3 RID: 14003
		// (Invoke) Token: 0x06020723 RID: 132899
		internal delegate TLobSystem CreateLobSystem<TLobSystem>(string name, string displayName, bool isCached, SystemType type);

		// Token: 0x020036B4 RID: 14004
		// (Invoke) Token: 0x06020727 RID: 132903
		internal delegate bool ReadLobSystemResources<TLobSystem>(TLobSystem lobSystem, string originalLobSystemName);

		// Token: 0x020036B5 RID: 14005
		// (Invoke) Token: 0x0602072B RID: 132907
		internal delegate ILobSystemStruct GetApplicationServerLobSystemStructDelegate<TLobSystem>(TLobSystem lobSystem);
	}
}
