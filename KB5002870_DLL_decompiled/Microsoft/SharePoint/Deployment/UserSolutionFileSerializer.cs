using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UserSolutionFileSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369618u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369619u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		XmlElement xmlElement = (XmlElement)info.GetValue("SolutionFile", typeof(XmlElement));
		string attribute = xmlElement.GetAttribute("ContentDataMappingName");
		string attribute2 = xmlElement.GetAttribute("SolutionFilePath");
		SPUserSolutionFileFlags flags = (SPUserSolutionFileFlags)Enum.Parse(typeof(SPUserSolutionFileFlags), xmlElement.GetAttribute("Flags"));
		string attribute3 = xmlElement.GetAttribute("LastModifiedTime");
		DateTime lastModifiedTime = DateTime.Parse(attribute3, CultureInfo.InvariantCulture);
		string attribute4 = xmlElement.GetAttribute("FeatureId");
		Guid? featureId = null;
		if (!string.IsNullOrEmpty(attribute4))
		{
			featureId = Guid.Parse(attribute4);
		}
		return new SolutionFileData(attribute, attribute2, flags, lastModifiedTime, featureId);
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369620u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369621u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		GetDataFromObjectModel(obj, info, context);
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		SolutionFileData solutionFileData = obj as SolutionFileData;
		if (solutionFileData == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369622u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2369623u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		info.AddValue("ContentDataMappingName", solutionFileData.ContentFileMapping);
		info.AddValue("SolutionFilePath", solutionFileData.SolutionFilePath);
		info.AddValue("Flags", solutionFileData.Flags);
		string value = solutionFileData.LastModifiedTime.ToString("o", CultureInfo.InvariantCulture);
		info.AddValue("LastModifiedTime", value);
		if (solutionFileData.FeatureId.HasValue)
		{
			info.AddValue("FeatureId", solutionFileData.FeatureId);
		}
	}
}
