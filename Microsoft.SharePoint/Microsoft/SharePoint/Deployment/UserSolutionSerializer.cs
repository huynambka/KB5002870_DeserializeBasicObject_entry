using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018AA RID: 6314
	internal class UserSolutionSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFD3 RID: 65491 RVA: 0x0064A3DC File Offset: 0x006485DC
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			base.InitializeImport(info, importStreamingContext);
			if (importStreamingContext != null)
			{
				SPImportSettings settings = importStreamingContext.Settings;
			}
			XmlElement xmlElement = (XmlElement)info.GetValue("UserSolution", typeof(XmlElement));
			SPWeb spweb = obj as SPWeb;
			Guid? guid = new Guid?(spweb.ID);
			string attribute = xmlElement.GetAttribute("SolutionName");
			string attribute2 = xmlElement.GetAttribute("SolutionId");
			Guid guid2 = Guid.Parse(attribute2);
			string attribute3 = xmlElement.GetAttribute("SolutionHash");
			bool flag = bool.Parse(xmlElement.GetAttribute("HasAssemblies"));
			SPSolutionLevel spsolutionLevel = (SPSolutionLevel)Enum.Parse(typeof(SPSolutionLevel), xmlElement.GetAttribute("SolutionLevel"));
			SPFeatureDefinitionScope spfeatureDefinitionScope = (SPFeatureDefinitionScope)Enum.Parse(typeof(SPFeatureDefinitionScope), xmlElement.GetAttribute("FeatureDefinitionScope"));
			SPUserSolutionFlags spuserSolutionFlags = (SPUserSolutionFlags)Enum.Parse(typeof(SPUserSolutionFlags), xmlElement.GetAttribute("Flags"));
			FileInfo fileInfo = null;
			string text = null;
			if (xmlElement.HasAttribute("WSPFile"))
			{
				text = xmlElement.GetAttribute("WSPFile");
				fileInfo = FileSerializer.GetFileInfo(importStreamingContext, text);
			}
			FileInfo fileInfo2 = null;
			string text2 = null;
			if (xmlElement.HasAttribute("WebPartDataFile"))
			{
				text2 = xmlElement.GetAttribute("WebPartDataFile");
				fileInfo2 = FileSerializer.GetFileInfo(importStreamingContext, text2);
			}
			Dictionary<string, SPUserSolutionFile> dictionary = null;
			if (!spuserSolutionFlags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
			{
				dictionary = new Dictionary<string, SPUserSolutionFile>();
				UserSolutionFileSerializer userSolutionFileSerializer = new UserSolutionFileSerializer();
				string text3 = "SolutionFiles" + '/' + "SolutionFile";
				XmlNodeList xmlNodeList = xmlElement.SelectNodes(text3);
				if (xmlNodeList != null)
				{
					foreach (object obj2 in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj2;
						XmlElement xmlElement2 = (XmlElement)xmlNode;
						SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
						serializationInfo.AddValue("SolutionFile", xmlElement2);
						SolutionFileData solutionFileData = (SolutionFileData)userSolutionFileSerializer.SetObjectData(spweb, serializationInfo, context, selector);
						SPUserSolutionFile spuserSolutionFile = new SPUserSolutionFile(guid2, guid, spsolutionLevel, solutionFileData.SolutionFilePath, solutionFileData.Flags, solutionFileData.LastModifiedTime, solutionFileData.FeatureId);
						FileInfo fileInfo3 = FileSerializer.GetFileInfo(importStreamingContext, solutionFileData.ContentFileMapping);
						byte[] array;
						using (SPFileStream targetFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo3, solutionFileData.ContentFileMapping, spweb, base.LoggerObject))
						{
							array = new byte[targetFileStream.Length];
							targetFileStream.Read(array, 0, array.Length);
						}
						spuserSolutionFile.SetContent(array);
						dictionary.Add(spuserSolutionFile.SolutionFilePath, spuserSolutionFile);
					}
				}
			}
			using (SPFileStream targetFileStream2 = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, text, spweb, base.LoggerObject))
			{
				using (SPFileStream targetFileStream3 = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo2, text2, spweb, base.LoggerObject))
				{
					ISPWebScopeSolutionInstaller installer = SPWebScopeSolutionInstallerProvider.GetInstaller(spweb);
					installer.Add(attribute, targetFileStream2, targetFileStream3, attribute3, guid2, spsolutionLevel, spfeatureDefinitionScope, flag, spuserSolutionFlags, dictionary);
				}
			}
			return null;
		}

		// Token: 0x0600FFD4 RID: 65492 RVA: 0x0064A740 File Offset: 0x00648940
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.GetDataFromObjectModel(obj, info, context);
		}

		// Token: 0x0600FFD5 RID: 65493 RVA: 0x0064A770 File Offset: 0x00648970
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			SPUserSolution spuserSolution = (SPUserSolution)obj;
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			SPExportSettings settings = exportStreamingContext.Settings;
			ExportDataFileManager exportFileManager = exportStreamingContext.ExportFileManager;
			byte[] definitions = spuserSolution.Definitions;
			byte[] webPartData = spuserSolution.WebPartData;
			string name = spuserSolution.Name;
			string signature = spuserSolution.Signature;
			Guid solutionId = spuserSolution.SolutionId;
			SPSolutionLevel solutionLevel = spuserSolution.SolutionLevel;
			SPFeatureDefinitionScope featureDefinitionScope = spuserSolution.FeatureDefinitionScope;
			bool hasAssemblies = spuserSolution.HasAssemblies;
			info.AddValue("SolutionName", name);
			info.AddValue("SolutionHash", signature);
			info.AddValue("SolutionId", solutionId);
			info.AddValue("SolutionLevel", solutionLevel);
			info.AddValue("FeatureDefinitionScope", featureDefinitionScope);
			info.AddValue("HasAssemblies", hasAssemblies);
			info.AddValue("Flags", spuserSolution.Flags);
			if (definitions != null)
			{
				string text = exportFileManager.AddFile(definitions);
				info.AddValue("WSPFile", text);
			}
			if (webPartData != null)
			{
				string text2 = exportFileManager.AddFile(webPartData);
				info.AddValue("WebPartDataFile", text2);
			}
			if (!spuserSolution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
			{
				List<SolutionFileData> list = new List<SolutionFileData>();
				foreach (SPUserSolutionFile spuserSolutionFile in spuserSolution.EnumerateSolutionFiles())
				{
					string text3 = null;
					using (Stream stream = spuserSolutionFile.LoadFileContent())
					{
						text3 = exportFileManager.AddFile(stream);
					}
					SolutionFileData solutionFileData = new SolutionFileData(text3, spuserSolutionFile.SolutionFilePath, spuserSolutionFile.Flags, spuserSolutionFile.LastModifiedTime, spuserSolutionFile.FeatureId);
					list.Add(solutionFileData);
				}
				info.AddValue("SolutionFiles", list);
			}
		}
	}
}
