using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class UserSolutionSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
		InitializeImport(info, importStreamingContext);
		_ = importStreamingContext?.Settings;
		XmlElement xmlElement = (XmlElement)info.GetValue("UserSolution", typeof(XmlElement));
		SPWeb sPWeb = obj as SPWeb;
		Guid? solutionWebId = sPWeb.ID;
		string attribute = xmlElement.GetAttribute("SolutionName");
		string attribute2 = xmlElement.GetAttribute("SolutionId");
		Guid solutionId = Guid.Parse(attribute2);
		string attribute3 = xmlElement.GetAttribute("SolutionHash");
		bool hasAssemblies = bool.Parse(xmlElement.GetAttribute("HasAssemblies"));
		SPSolutionLevel solutionLevel = (SPSolutionLevel)Enum.Parse(typeof(SPSolutionLevel), xmlElement.GetAttribute("SolutionLevel"));
		SPFeatureDefinitionScope featureDefinitionScope = (SPFeatureDefinitionScope)Enum.Parse(typeof(SPFeatureDefinitionScope), xmlElement.GetAttribute("FeatureDefinitionScope"));
		SPUserSolutionFlags sPUserSolutionFlags = (SPUserSolutionFlags)Enum.Parse(typeof(SPUserSolutionFlags), xmlElement.GetAttribute("Flags"));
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
		if (!sPUserSolutionFlags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
		{
			dictionary = new Dictionary<string, SPUserSolutionFile>();
			UserSolutionFileSerializer userSolutionFileSerializer = new UserSolutionFileSerializer();
			string xpath = "SolutionFiles" + '/' + "SolutionFile";
			XmlNodeList xmlNodeList = xmlElement.SelectNodes(xpath);
			if (xmlNodeList != null)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					XmlElement value = (XmlElement)item;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("SolutionFile", value);
					SolutionFileData solutionFileData = (SolutionFileData)userSolutionFileSerializer.SetObjectData(sPWeb, serializationInfo, context, selector);
					SPUserSolutionFile sPUserSolutionFile = new SPUserSolutionFile(solutionId, solutionWebId, solutionLevel, solutionFileData.SolutionFilePath, solutionFileData.Flags, solutionFileData.LastModifiedTime, solutionFileData.FeatureId);
					FileInfo fileInfo3 = FileSerializer.GetFileInfo(importStreamingContext, solutionFileData.ContentFileMapping);
					byte[] array;
					using (SPFileStream sPFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo3, solutionFileData.ContentFileMapping, sPWeb, base.LoggerObject))
					{
						array = new byte[sPFileStream.Length];
						sPFileStream.Read(array, 0, array.Length);
					}
					sPUserSolutionFile.SetContent(array);
					dictionary.Add(sPUserSolutionFile.SolutionFilePath, sPUserSolutionFile);
				}
			}
		}
		using (SPFileStream solutionWsp = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, text, sPWeb, base.LoggerObject))
		{
			using SPFileStream webPartDataFile = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo2, text2, sPWeb, base.LoggerObject);
			ISPWebScopeSolutionInstaller installer = SPWebScopeSolutionInstallerProvider.GetInstaller(sPWeb);
			installer.Add(attribute, solutionWsp, webPartDataFile, attribute3, solutionId, solutionLevel, featureDefinitionScope, hasAssemblies, sPUserSolutionFlags, dictionary);
		}
		return null;
	}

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
		GetDataFromObjectModel(obj, info, context);
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		SPUserSolution sPUserSolution = (SPUserSolution)obj;
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		_ = exportStreamingContext.Settings;
		ExportDataFileManager exportFileManager = exportStreamingContext.ExportFileManager;
		byte[] definitions = sPUserSolution.Definitions;
		byte[] webPartData = sPUserSolution.WebPartData;
		string name = sPUserSolution.Name;
		string signature = sPUserSolution.Signature;
		Guid solutionId = sPUserSolution.SolutionId;
		SPSolutionLevel solutionLevel = sPUserSolution.SolutionLevel;
		SPFeatureDefinitionScope featureDefinitionScope = sPUserSolution.FeatureDefinitionScope;
		bool hasAssemblies = sPUserSolution.HasAssemblies;
		info.AddValue("SolutionName", name);
		info.AddValue("SolutionHash", signature);
		info.AddValue("SolutionId", solutionId);
		info.AddValue("SolutionLevel", solutionLevel);
		info.AddValue("FeatureDefinitionScope", featureDefinitionScope);
		info.AddValue("HasAssemblies", hasAssemblies);
		info.AddValue("Flags", sPUserSolution.Flags);
		if (definitions != null)
		{
			string value = exportFileManager.AddFile(definitions);
			info.AddValue("WSPFile", value);
		}
		if (webPartData != null)
		{
			string value2 = exportFileManager.AddFile(webPartData);
			info.AddValue("WebPartDataFile", value2);
		}
		if (sPUserSolution.Flags.HasFlag(SPUserSolutionFlags.FormatMiniCab))
		{
			return;
		}
		List<SolutionFileData> list = new List<SolutionFileData>();
		foreach (SPUserSolutionFile item2 in sPUserSolution.EnumerateSolutionFiles())
		{
			string contentFileMapping = null;
			using (Stream fileStream = item2.LoadFileContent())
			{
				contentFileMapping = exportFileManager.AddFile(fileStream);
			}
			SolutionFileData item = new SolutionFileData(contentFileMapping, item2.SolutionFilePath, item2.Flags, item2.LastModifiedTime, item2.FeatureId);
			list.Add(item);
		}
		info.AddValue("SolutionFiles", list);
	}
}
